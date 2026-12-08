using System.Globalization;

namespace AsciiLandsSpellCost;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length > 0)
            return Print(SpellCost.Evaluate(string.Concat(args)));

        Console.WriteLine("AsciiLands spell cost");
        Console.WriteLine("Type a spell and press Enter. A blank line quits.");
        Console.WriteLine();

        while (true)
        {
            Console.Write("> ");
            var line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                return 0;

            Print(SpellCost.Evaluate(line));
            Console.WriteLine();
        }
    }

    private static int Print(SpellResult result)
    {
        if (result.Unknown.Count > 0)
        {
            Console.WriteLine(
                "These characters are not in the spell set: " + string.Join(" ", result.Unknown));
            return 1;
        }

        if (result.Glyphs.Count == 0)
        {
            Console.WriteLine("No spell characters.");
            return 1;
        }

        foreach (var glyph in result.Glyphs)
            Console.WriteLine($"{glyph.Glyph} {glyph.Worth}");

        if (result.LengthMultiplier is not decimal multiplier || result.Total is not decimal total)
        {
            Console.WriteLine(
                $"A spell of {result.Length} characters is outside the length table (1 to 10).");
            return 1;
        }

        Console.WriteLine($"Length: {result.Length} x {Format(multiplier)}");
        Console.WriteLine($"Cost: {Format(total)}");
        return 0;
    }

    private static string Format(decimal value) =>
        value.ToString("0.##", CultureInfo.InvariantCulture);
}
