namespace CourseCli;

/// <summary>Tiny bilingual string table. Language: `course lang es|en` (stored in .course/progress.json) or COURSE_LANG.</summary>
public static class T
{
    public static string Lang { get; set; } = "en";
    public static bool Es => Lang == "es";
    public static string S(string en, string es) => Es ? es : en;

    public static void Ok(string msg) => Line(ConsoleColor.Green, "✔ " + msg);
    public static void Bad(string msg) => Line(ConsoleColor.Red, "✘ " + msg);
    public static void Warn(string msg) => Line(ConsoleColor.Yellow, "! " + msg);
    public static void Info(string msg) => Console.WriteLine(msg);
    public static void Head(string msg) => Line(ConsoleColor.Cyan, "\n" + msg);

    private static void Line(ConsoleColor c, string msg)
    {
        var old = Console.ForegroundColor;
        if (!Console.IsOutputRedirected) Console.ForegroundColor = c;
        Console.WriteLine(msg);
        if (!Console.IsOutputRedirected) Console.ForegroundColor = old;
    }
}
