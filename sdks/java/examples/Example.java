import com.b4n1.regex.RegexClient;

/** Example: version, match and character offsets from Java. */
public final class Example {
    public static void main(String[] args) {
        RegexClient client = new RegexClient();
        System.out.println(client.version());
        System.out.println("match: " + client.isMatch("[0-9]+", "abc123"));
        int[] hit = client.find("[0-9]+", "abc123def45", false, null);
        System.out.println("find: " + (hit == null ? "none" : hit[0] + "-" + hit[1]));
        String demo = client.demo();
        System.out.println(demo.split("\\r?\\n")[0]);
        System.out.println("java example ok");
    }
}
