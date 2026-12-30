# frozen_string_literal: true
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
out = `#{BIN} --version 2>&1`.strip
out = `#{BIN} --help 2>&1`.strip if out.empty?
puts "version: #{out.lines.first}"
puts "OK"
