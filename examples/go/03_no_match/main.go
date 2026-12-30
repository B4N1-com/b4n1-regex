package main
import ("fmt";"os";"os/exec")
func main(){
  bin:="/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
  _,err:=exec.Command(bin,"xyz","--text","abc").CombinedOutput()
  if err==nil{fmt.Fprintln(os.Stderr,"expected no match");os.Exit(1)}
  fmt.Println("exit (expect !=0):", err)
  fmt.Println("OK")
}
