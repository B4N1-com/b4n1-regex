# frozen_string_literal: true

require "b4n1regex"

def check(label, condition)
  raise "FAIL: #{label}" unless condition
end

client = B4n1Regex::Client.new
check("version", client.version.include?(B4n1Regex::SDK_VERSION))
check("manual", client.docs.downcase.include?("quickstart"))
check("manual section", !client.docs(section: "quickstart").empty?)
check("manual list", client.docs(list: true).include?("quickstart"))
check("match", client.is_match("[0-9]+", "abc123") == true)
check("no match", client.is_match("[0-9]+", "abc") == false)
check("find", client.find("[0-9]+", "abc123def45") == [3, 6])
check("find none", client.find("[0-9]+", "abc").nil?)
check("find all", client.find_all("[0-9]+", "abc123def45") == [[3, 6], [9, 11]])
check("unicode", client.find("a.o", "x año y") == [2, 5])
check("multiline", client.is_match("^b$", "a\nb", multiline: true) == true)
begin
  client.is_match("(", "x")
  raise "FAIL: invalid pattern accepted"
rescue B4n1Regex::Error => e
  check("typed error", e.message.include?("regex-unbalanced-group"))
end
check("demo", client.demo.include?("demo ok"))
check("licenses", !client.licenses.empty?)

puts "ruby SDK: all checks passed"
