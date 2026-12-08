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

        Console.WriteLine($"Cost: {result.Total}");
        return 0;
    }
}
