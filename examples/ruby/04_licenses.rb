# frozen_string_literal: true
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
out = `#{BIN} licenses 2>&1`.strip
puts "licenses lines: #{out.lines.size}"
puts "OK"
