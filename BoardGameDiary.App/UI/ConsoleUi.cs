using System.Text;

namespace BoardGameDiary.UI;

internal static class ConsoleUi
{
    private static bool Interactive =>
        !Console.IsInputRedirected && !Console.IsOutputRedirected;

    public static int Width
    {
        get
        {
            if (!Interactive) return 90;

            try
            {
                return Math.Min(Console.WindowWidth - 2, 100);
            }
            catch
            {
                return 90;
            }
        }
    }

    public static void Write(string text, ConsoleColor color)
    {
        if (Console.IsOutputRedirected)
        {
            Console.Write(text);
            return;
        }

        ConsoleColor previous = Console.ForegroundColor;

        try
        {
            Console.ForegroundColor = color;
            Console.Write(text);
        }
        finally
        {
            Console.ForegroundColor = previous;
        }
    }

    public static void Line(
        string text, ConsoleColor color = ConsoleColor.Gray)
    {
        Write(text, color);
        Console.WriteLine();
    }

    public static void Screen(string title, string? subtitle = null)
    {
        if (Interactive) Console.Clear();

        Console.WriteLine();

        Line("  BOARD GAME DIARY", ConsoleColor.Cyan);

        Line("  " + new string('─',
            Math.Max(12, Math.Min(Width - 2, 72))),
            ConsoleColor.DarkCyan);

        Line("  " + title, ConsoleColor.White);

        if (!string.IsNullOrWhiteSpace(subtitle))
            Line("  " + subtitle, ConsoleColor.Gray);

        Console.WriteLine();
    }

    public static void Section(string title)
    {
        Console.WriteLine();

        Line("  " + title.ToUpperInvariant(), ConsoleColor.Cyan);
    }

    public static void Option(string number, string label)
    {
        Write($"  {number,2}  ", ConsoleColor.Cyan);

        Line(label, ConsoleColor.White);
    }

    public static void Result(bool success, string message)
    {
        Console.WriteLine();

        Line(
            "  " + (success ? "✓ " : "✕ ") + message,
            success ? ConsoleColor.Green : ConsoleColor.Red);
    }

    public static string? Prompt(string label)
    {
        Write("  " + label + " ", ConsoleColor.Yellow);

        return Console.ReadLine()?.Trim();
    }

    public static string Password(string label)
    {
        Write("  " + label + " ", ConsoleColor.Yellow);

        if (!Interactive)
            return Console.ReadLine() ?? "";

        var password = new StringBuilder();

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
                break;

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write('*');
            }
        }

        Console.WriteLine();

        return password.ToString();
    }

    public static void Pause()
    {
        if (!Interactive) return;

        Console.WriteLine();

        Prompt("Press Enter to return to the dashboard.");
    }

    public static void Table(
        string[] headers,
        int[] widths,
        IEnumerable<string[]> rows)
    {
        void Border(char left, char middle, char right)
        {
            Line(left + string.Join(
                middle.ToString(),
                widths.Select(w => new string('─', w + 2))) + right,
                ConsoleColor.DarkCyan);
        }

        void Row(string[] cells, ConsoleColor color)
        {
            var wrapped = cells.Select((cell, index) =>
                Wrap(cell, widths[index])).ToArray();

            int height = wrapped.Max(lines => lines.Count);

            for (int line = 0; line < height; line++)
            {
                Write("│", ConsoleColor.DarkCyan);

                for (int column = 0; column < widths.Length; column++)
                {
                    string value = line < wrapped[column].Count
                        ? wrapped[column][line]
                        : "";

                    Write(" " + value.PadRight(widths[column]) + " ",
                        color);

                    Write("│", ConsoleColor.DarkCyan);
                }

                Console.WriteLine();
            }
        }

        Border('╭', '┬', '╮');

        Row(headers, ConsoleColor.Cyan);

        Border('├', '┼', '┤');

        bool first = true;

        foreach (var row in rows)
        {
            if (!first)
                Border('├', '┼', '┤');

            Row(row, ConsoleColor.White);

            first = false;
        }

        Border('╰', '┴', '╯');
    }

    private static List<string> Wrap(string text, int width)
    {
        var lines = new List<string>();

        text = new string(text.Select(
            c => char.IsControl(c) ? ' ' : c).ToArray()).Trim();

        while (text.Length > width)
        {
            int split = text.LastIndexOf(' ', width);

            if (split <= 0)
                split = width;

            lines.Add(text[..split].TrimEnd());

            text = text[split..].TrimStart();
        }

        lines.Add(text);

        return lines;
    }
}