import com.b4n1.regex.RegexClient;

/** Consumer probe for the real-install smoke: compiled against the built jar. */
public final class Smoke {
    public static void main(String[] args) {
        RegexClient client = new RegexClient();
        String version = client.version();
        if (version == null || version.isEmpty()) {
            throw new IllegalStateException("the installed engine answered an empty version");
        }
        String docs = client.docs("quickstart");
        if (docs == null || docs.isEmpty()) {
            throw new IllegalStateException("the manual is not embedded in the engine");
        }
        System.out.println("ok");
    }
}
