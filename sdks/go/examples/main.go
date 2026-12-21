package main

import (
	"fmt"
	"strings"

	b4n1regex "github.com/B4N1-com/b4n1-regex/sdks/go"
)

func main() {
	client, err := b4n1regex.New()
	if err != nil {
		panic(err)
	}
	version, err := client.Version()
	if err != nil {
		panic(err)
	}
	fmt.Println(version)
	ok, err := client.IsMatch("[0-9]+", "abc123", b4n1regex.Options{})
	if err != nil {
		panic(err)
	}
	fmt.Println("match:", ok)
	hit, err := client.Find("[0-9]+", "abc123def45", b4n1regex.Options{})
	if err != nil || hit == nil {
		panic(err)
	}
	fmt.Printf("find: %d-%d\n", hit.Start, hit.End)
	demo, err := client.Demo()
	if err != nil {
		panic(err)
	}
	fmt.Println(strings.Split(demo, "\n")[0])
	fmt.Println("go example ok")
}
