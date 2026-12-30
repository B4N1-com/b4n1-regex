# frozen_string_literal: true

require "digest"
require "fileutils"
require "net/http"
require "uri"

module B4n1Regex
  # Locates the engine: explicit path, then verified release asset cached.
  module Resolver
    VERSION = "0.1.3"
    CRATE = "b4n1-regex"
    ASSET = "b4n1regex"
    PUBLISHED = %w[linux-amd64 linux-arm64 linux-ia32 macos-x64 macos-arm64
                   windows-amd64 windows-ia32].freeze

    EMBEDDED_SHA256 = {
      "0.1.3" => {
        "linux-amd64" => "4c570d46b065b9e06def2d3a6840ca57d6f6b4a8ef5faf09dae7d1c8ec3192ba",
        "linux-arm64" => "6fe1cab7e19538bebd18f69eb9bbaf73168137cf69049b09024d172c9a81ad07",
        "linux-ia32" => "d2356f480dd199e110110144d660c0019ebb85ce6fe54ead541ea493dcef25fd",
        "macos-x64" => "58143cc48060f600e23aa9deb18152429d51fceeaa97590cf6137eb134287e34",
        "macos-arm64" => "5c2b1a7ab3535627564a24942b0c5a55d31f9f76598cbf1475d68b2a6e24a9a1",
        "windows-amd64" => "96c83b5eb5a64eee37405efecaddc1068ffe85b83efd2f5f58b5dc300b9e32d9",
        "windows-ia32" => "1e7fef5975b1ce54e93e662154ce88bbffd4ff194409570d3eff9092f1b21990",
      },
    }.freeze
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
      base = ENV.fetch("B4N1_REGEX_RELEASE_BASE_URL", DEFAULT_BASE).sub(%r{/+\z}, "")
      want = EMBEDDED_SHA256.dig(VERSION, plat)
      unless want
        raise "regex-checksum-missing: no embedded SHA-256 for #{asset} (v#{VERSION}, #{plat})"
      end
      if File.file?(binary) && sha256(binary) == want
        File.chmod(0o755, binary)
        return binary
      end
      FileUtils.mkdir_p(dir)
      tag = "#{base}/v#{VERSION}"
      begin
        download("#{tag}/#{asset}", binary)
      rescue StandardError => e
        raise "regex-download-failed: could not fetch #{asset} from #{tag}: #{e.message}; set B4N1_REGEX_BIN"
      end
      got = sha256(binary)
      unless want == got
        File.delete(binary) if File.exist?(binary)
        raise "regex-checksum-mismatch: #{asset} expected #{want}, got #{got}"
      end
      File.chmod(0o755, binary)
      binary
    end
  end
end

# Standard top-level resolver name shared by the other SDKs.
module B4n1RegexResolver
  def self.binary_path
    B4n1Regex::Resolver.resolve
  end
end
