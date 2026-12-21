# frozen_string_literal: true

require "open3"
require_relative "resolver"

module B4n1Regex
  VERSION = Resolver::VERSION
  SDK_VERSION = VERSION

  class Error < StandardError; end

  # Thin client over the b4n1-regex engine binary.
  class Client
    def initialize(binary = nil)
      @binary = binary || Resolver.resolve
    end

    attr_reader :binary

    def version = text("--version")
    def help = text("--help")
    def licenses = text("licenses")
    def demo = text("demo")

    def docs(section: nil, list: false)
      return text("docs", "--list") if list
      return text("docs", "--section", section.to_s) if section

      text("docs")
    end

    def is_match(pattern, text, multiline: false, steps: nil)
      run_match(pattern, text, multiline, steps).last == 0
    end

    def find(pattern, text, multiline: false, steps: nil)
      out, status = run_match(pattern, text, multiline, steps, "--find")
      return nil if status == 1

      out.split("-", 2).map(&:to_i)
    end

    def find_all(pattern, text, multiline: false, steps: nil)
      out, status = run_match(pattern, text, multiline, steps, "--all")
      return [] if status == 1

      out.lines.map { |line| line.strip.split("-", 2).map(&:to_i) }
    end

    private

    def text(*args)
      out, err, status = run(args)
      (out.strip.empty? ? err.strip : out.strip)
    end

    def run_match(pattern, text, multiline, steps, extra = nil)
      args = [pattern.to_s, "--text", text.to_s]
      args << "--multiline" if multiline
      args << "--steps" << steps.to_i.to_s unless steps.nil?
      args << extra if extra
      out, err, status = run(args)
      raise Error, (err.strip.empty? ? out.strip : err.strip) if status == 2

      [out.strip, status]
    end

    def run(args)
      out, err, status = Open3.capture3(@binary, *args)
      [out, err, status.exitstatus]
    end
  end
end
