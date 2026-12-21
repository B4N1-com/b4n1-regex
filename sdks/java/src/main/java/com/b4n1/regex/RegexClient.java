package com.b4n1.regex;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/** b4n1-regex SDK — thin Java client over the b4n1-regex binary. */
public final class RegexClient {
    private final String binary;

    public RegexClient() {
        this(Resolver.resolve());
    }

    public RegexClient(String binaryPath) {
        if (binaryPath == null || binaryPath.isEmpty()) {
            throw new IllegalStateException("regex-binary-not-found: set B4N1_REGEX_BIN");
        }
        this.binary = binaryPath;
    }

    public static String resolveBinary() {
        return Resolver.resolve();
    }

    public String version() { return text("--version"); }
    public String help() { return text("--help"); }
    public String licenses() { return text("licenses"); }
    public String demo() { return text("demo"); }

    public String docs(String section) {
        return section == null ? text("docs") : text("docs", "--section", section);
    }

    public String docsList() {
        return text("docs", "--list");
    }

    public boolean isMatch(String pattern, String text) {
        return isMatch(pattern, text, false, null);
    }

    public boolean isMatch(String pattern, String text, boolean multiline, Integer steps) {
        return match(pattern, text, multiline, steps, null).status == 0;
    }

    /** Returns [start, end] in character offsets, or null when there is no match. */
    public int[] find(String pattern, String text, boolean multiline, Integer steps) {
        Outcome outcome = match(pattern, text, multiline, steps, "--find");
        if (outcome.status == 1) return null;
        return pair(outcome.text);
    }

    /** Returns every non-overlapping match as [start, end]. */
    public List<int[]> findAll(String pattern, String text, boolean multiline, Integer steps) {
        Outcome outcome = match(pattern, text, multiline, steps, "--all");
        List<int[]> found = new ArrayList<>();
        if (outcome.status == 1) return found;
        for (String line : outcome.text.split("\\r?\\n")) {
            if (line.trim().isEmpty()) continue;
            int[] item = pair(line);
            if (item != null) found.add(item);
        }
        return found;
    }

    private static int[] pair(String text) {
        String[] parts = text.trim().split("-", 2);
        if (parts.length != 2) return null;
        try {
            return new int[]{Integer.parseInt(parts[0].trim()), Integer.parseInt(parts[1].trim())};
        } catch (NumberFormatException error) {
            return null;
        }
    }

    private String text(String... args) {
        Outcome outcome = exec(Arrays.asList(args));
        if (outcome.status != 0) {
            throw new IllegalStateException(outcome.text.isEmpty()
                    ? "b4n1-regex refused the request" : outcome.text);
        }
        return outcome.text;
    }

    private Outcome match(String pattern, String text, boolean multiline, Integer steps, String extra) {
        List<String> args = new ArrayList<>();
        args.add(pattern);
        args.add("--text");
        args.add(text);
        if (multiline) args.add("--multiline");
        if (steps != null) {
            args.add("--steps");
            args.add(String.valueOf(steps));
        }
        if (extra != null) args.add(extra);
        Outcome outcome = exec(args);
        if (outcome.status == 2) {
            throw new IllegalStateException(outcome.text.isEmpty()
                    ? "urn:b4n1:error:regex-usage" : outcome.text);
        }
        return outcome;
    }

    private Outcome exec(List<String> args) {
        List<String> command = new ArrayList<>();
        command.add(binary);
        command.addAll(args);
        ProcessBuilder builder = new ProcessBuilder(command).redirectErrorStream(true);
        try {
            Process process = builder.start();
            String output = new String(process.getInputStream().readAllBytes(),
                    StandardCharsets.UTF_8).trim();
            int status = process.waitFor();
            return new Outcome(output, status);
        } catch (IOException | InterruptedException error) {
            if (error instanceof InterruptedException) Thread.currentThread().interrupt();
            throw new IllegalStateException("regex-exec-failed: " + error.getMessage(), error);
        }
    }

    private static final class Outcome {
        final String text;
        final int status;

        Outcome(String text, int status) {
            this.text = text;
            this.status = status;
        }
    }
}
