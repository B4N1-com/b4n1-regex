package b4n1regex

import (
	"strings"
	"testing"
)

func TestSDK(t *testing.T) {
	client, err := New()
	if err != nil {
		t.Fatalf("New: %v", err)
	}
	version, err := client.Version()
	if err != nil || !strings.Contains(version, Version) {
		t.Fatalf("Version = %q, %v", version, err)
	}
	docs, err := client.Docs("quickstart")
	if err != nil || docs == "" {
		t.Fatalf("Docs = %q, %v", docs, err)
	}
	full, err := client.Docs("")
	if err != nil || !strings.Contains(strings.ToLower(full), "quickstart") {
		t.Fatalf("Docs(full) = %q, %v", full, err)
	}
	if ok, err := client.IsMatch("[0-9]+", "abc123", Options{}); err != nil || !ok {
		t.Fatalf("IsMatch = %v, %v", ok, err)
	}
	if ok, err := client.IsMatch("[0-9]+", "abc", Options{}); err != nil || ok {
		t.Fatalf("IsMatch(no) = %v, %v", ok, err)
	}
	hit, err := client.Find("[0-9]+", "abc123def45", Options{})
	if err != nil || hit == nil || hit.Start != 3 || hit.End != 6 {
		t.Fatalf("Find = %+v, %v", hit, err)
	}
	if miss, err := client.Find("[0-9]+", "abc", Options{}); err != nil || miss != nil {
		t.Fatalf("Find(no) = %+v, %v", miss, err)
	}
	all, err := client.FindAll("[0-9]+", "abc123def45", Options{})
	if err != nil || len(all) != 2 || all[0].Start != 3 || all[1].Start != 9 || all[1].End != 11 {
		t.Fatalf("FindAll = %+v, %v", all, err)
	}
	uni, err := client.Find("a.o", "x año y", Options{})
	if err != nil || uni == nil || uni.Start != 2 || uni.End != 5 {
		t.Fatalf("Find unicode = %+v, %v", uni, err)
	}
	if ok, err := client.IsMatch("^b$", "a\nb", Options{Multiline: true}); err != nil || !ok {
		t.Fatalf("multiline = %v, %v", ok, err)
	}
	if _, err := client.Find("[0-9]+", "123456", Options{Steps: 2}); err == nil {
		t.Fatalf("step budget was not reported")
	}
	if _, err := client.IsMatch("(", "x", Options{}); err == nil || !strings.Contains(err.Error(), "regex-unbalanced-group") {
		t.Fatalf("invalid pattern error = %v", err)
	}
	if demo, err := client.Demo(); err != nil || !strings.Contains(demo, "demo ok") {
		t.Fatalf("Demo = %q, %v", demo, err)
	}
	if licenses, err := client.Licenses(); err != nil || licenses == "" {
		t.Fatalf("Licenses = %q, %v", licenses, err)
	}
}
