# frozen_string_literal: true

require "digest"
require "fileutils"
require "net/http"
require "uri"

module B4n1Regex
  # Locates the engine: explicit path, then verified release asset cached.
  module Resolver
    VERSION = "0.1.0"
    CRATE = "b4n1-regex"
    ASSET = "b4n1regex"
    PUBLISHED = %w[linux-amd64 linux-arm64 linux-ia32 macos-x64 macos-arm64
                   windows-amd64 windows-ia32].freeze
    DEFAULT_BASE = "https://github.com/B4N1-com/b4n1-regex/releases/download"

    module_function

    def platform_key
      host = RUBY_PLATFORM
      arch = if host.match?(/x86_64|amd64/)
               "amd64"
             elsif host.match?(/aarch64|arm64/)
               "arm64"
             elsif host.match?(/i[3-6]86/)
               "ia32"
             end
      return nil unless arch

      key = if host.include?("linux")
              "linux-#{arch}"
            elsif host.include?("darwin")
              "macos-#{arch}"
            elsif host.match?(/mingw|mswin/)
              "windows-#{arch}"
            end
      key && PUBLISHED.include?(key) ? key : nil
    end

    def asset_name(plat)
      "#{ASSET}-#{plat}#{plat.start_with?('windows-') ? '.exe' : ''}"
    end

    def cache_dir
      override = ENV.fetch("B4N1_REGEX_CACHE_DIR", "").strip
      return override unless override.empty?

      base = ENV["XDG_CACHE_HOME"]
      base = File.join(Dir.home, ".cache") if base.nil? || base.empty?
      File.join(base, "b4n1", CRATE, VERSION)
    end

    def sha256(path)
      Digest::SHA256.hexdigest(File.binread(path))
    end

    def expected(sums_text, asset)
      sums_text.each_line do |line|
        parts = line.strip.split(/\s+/)
        return parts[0].downcase if parts.length == 2 && parts[1].sub(/\A\*/, "") == asset
      end
      nil
    end

    def download(url, target, limit = 5)
      raise "too many redirects" if limit.zero?

      uri = URI.parse(url)
      Net::HTTP.start(uri.host, uri.port, use_ssl: uri.scheme == "https") do |http|
        response = http.get(uri.request_uri)
        case response
        when Net::HTTPSuccess
          File.binwrite(target, response.body)
        when Net::HTTPRedirection
          download(URI.join(url, response["location"]).to_s, target, limit - 1)
        else
          raise "HTTP #{response.code} for #{url}"
        end
      end
    end

    def resolve
      %w[B4N1_REGEX_BIN B4N1REGEX_BIN_PATH].each do |name|
        explicit = ENV.fetch(name, "").strip
        unless explicit.empty?
          raise "#{name}=#{explicit} does not exist" unless File.file?(explicit) && File.executable?(explicit)

          return explicit
        end
      end
      plat = platform_key
      raise "platform #{RUBY_PLATFORM} is outside #{PUBLISHED.join(' ')}" unless plat

      asset = asset_name(plat)
      dir = File.join(cache_dir, plat)
      binary = File.join(dir, asset)
      sums = File.join(dir, "SHA256SUMS")
      base = ENV.fetch("B4N1_REGEX_RELEASE_BASE_URL", DEFAULT_BASE).sub(%r{/+\z}, "")
      if File.file?(binary) && File.file?(sums)
        want = expected(File.read(sums), asset)
        return binary if want && want == sha256(binary)
      end
      FileUtils.mkdir_p(dir)
      tag = "#{base}/v#{VERSION}"
      begin
        download("#{tag}/#{asset}", binary)
        download("#{tag}/SHA256SUMS", sums)
      rescue StandardError => e
        raise "could not fetch #{asset} from #{tag}: #{e.message}; set B4N1_REGEX_BIN"
      end
      want = expected(File.read(sums), asset)
      got = sha256(binary)
      unless want && want == got
        File.delete(binary) if File.exist?(binary)
        raise "checksum mismatch for #{asset}: expected #{want.inspect}, got #{got}"
      end
      File.chmod(0o755, binary)
      binary
    end
  end
end
