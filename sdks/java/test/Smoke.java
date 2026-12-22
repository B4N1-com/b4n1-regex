import com.b4n1.regex.RegexClient;
import java.util.List;

/** Native smoke suite for the Java SDK. */
public final class Smoke {
    private static void check(String label, boolean condition) {
        if (!condition) throw new AssertionError("FAIL: " + label);
    }

    public static void main(String[] args) {
        RegexClient client = new RegexClient();
        check("version", client.version().contains("0.1.1"));
        check("manual", client.docs(null).toLowerCase().contains("quickstart"));
        check("manual section", !client.docs("quickstart").isEmpty());
        check("manual list", client.docsList().contains("quickstart"));
        check("match", client.isMatch("[0-9]+", "abc123"));
        check("no match", !client.isMatch("[0-9]+", "abc"));
        int[] hit = client.find("[0-9]+", "abc123def45", false, null);
        check("find", hit != null && hit[0] == 3 && hit[1] == 6);
        check("find none", client.find("[0-9]+", "abc", false, null) == null);
        List<int[]> all = client.findAll("[0-9]+", "abc123def45", false, null);
        check("find all", all.size() == 2 && all.get(0)[0] == 3 && all.get(1)[0] == 9
                && all.get(1)[1] == 11);
        int[] uni = client.find("a.o", "x año y", false, null);
        check("unicode", uni != null && uni[0] == 2 && uni[1] == 5);
        check("multiline", client.isMatch("^b$", "a\nb", true, null));
        boolean typed = false;
        try {
            client.find("[0-9]+", "123456", false, 2);
        } catch (IllegalStateException error) {
            typed = error.getMessage().contains("regex-step-budget");
        }
        check("step budget", typed);
        boolean invalid = false;
        try {
            client.isMatch("(", "x");
        } catch (IllegalStateException error) {
            invalid = error.getMessage().contains("regex-unbalanced-group");
        }
        check("typed error", invalid);
        check("demo", client.demo().contains("demo ok"));
        check("licenses", !client.licenses().isEmpty());
        System.out.println("java SDK: all checks passed");
    }
}
