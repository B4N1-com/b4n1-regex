# frozen_string_literal: true

require_relative "lib/b4n1regex"

Gem::Specification.new do |spec|
  spec.name          = "b4n1-regex"
  spec.version       = B4n1Regex::SDK_VERSION
  spec.authors       = ["Bani Montoya"]
  spec.summary       = "A regular-expression engine that cannot hang: thin Ruby wrapper around the b4n1-regex binary."
  spec.homepage      = "https://b4n1.com"
  spec.license       = "BUSL-1.1"
  spec.required_ruby_version = ">= 3.0"

  spec.files = Dir["lib/**/*.rb", "README.md", "LICENSE", "EULA.txt"]
  spec.require_paths = ["lib"]

  spec.metadata = {
    "source_code_uri" => "https://github.com/B4N1-com/b4n1-regex",
    "eula" => "EULA.txt"
  }
end
