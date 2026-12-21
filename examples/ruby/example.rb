# frozen_string_literal: true

require "b4n1regex"

client = B4n1Regex::Client.new
puts client.version
puts "match: #{client.is_match('[0-9]+', 'abc123')}"
p client.find("[0-9]+", "abc123def45")
puts client.demo.lines.first
puts "ruby example ok"
