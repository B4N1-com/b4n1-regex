package main

import (
	"fmt"

	n "github.com/B4N1-com/b4n1-regex/sdks/go"
)

func main() {
	c, err := n.New()
	if err != nil {
		panic(err)
	}
	v, err := c.Version()
	if err != nil || v == "" {
		panic("the installed engine answered an empty version")
	}
	if _, err := c.Docs("quickstart"); err != nil {
		panic(err)
	}
	fmt.Println("ok")
}
