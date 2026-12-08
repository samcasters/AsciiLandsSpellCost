namespace AsciiLandsSpellCost;

// Flat worths for this tool, then a length multiplier:
// 1–4 × 1, 5–6 × 1.5, 7–8 × 2, 9–10 × 2.5.
// Spaces do not count toward the length.
// Checked against the wiki on 8 December 2026 (game 0.5.11, patch notes
// through 0.5.11). The wiki prices a spell from base mana plus mark
// percentages. This table adds the worth of each character. The length
// bands are not on that page.
public static class SpellCost
{
    private static readonly Dictionary<char, int> Worth = new()
    {
        ['-'] = 10,
        ['.'] = 10,
        ['!'] = 10,
        ['='] = 10,
        ['*'] = 15,
        ['N'] = 15,
        ['#'] = 15,
        ['+'] = 15,
        ['o'] = 20,
        [':'] = 20,
        ['>'] = 30,
        [','] = 30,
        [')'] = 30,
        ['^'] = 30,
        ['<'] = 40,
        ['@'] = 40,
        ['|'] = 40,
        ['%'] = 100,
    };

    public static SpellResult Evaluate(string spell)
    {
        var glyphs = new List<SpellGlyph>();
        var unknown = new List<char>();
        var seen = new HashSet<char>();

        foreach (var ch in spell)
        {
            if (ch is ' ' or '\t')
                continue;

            if (Worth.TryGetValue(ch, out var worth))
                glyphs.Add(new SpellGlyph(ch, worth));
            else if (seen.Add(ch))
                unknown.Add(ch);
        }

        return new SpellResult(glyphs, unknown);
    }

    public static bool TryGetLengthMultiplier(int length, out decimal multiplier)
    {
        switch (length)
        {
            case >= 1 and <= 4:
                multiplier = 1m;
                return true;
            case >= 5 and <= 6:
                multiplier = 1.5m;
                return true;
            case >= 7 and <= 8:
                multiplier = 2m;
                return true;
            case >= 9 and <= 10:
                multiplier = 2.5m;
                return true;
            default:
                multiplier = 0m;
                return false;
        }
    }
}

public readonly record struct SpellGlyph(char Glyph, int Worth);

public sealed class SpellResult
{
    public SpellResult(IReadOnlyList<SpellGlyph> glyphs, IReadOnlyList<char> unknown)
    {
        Glyphs = glyphs;
        Unknown = unknown;
    }

    public IReadOnlyList<SpellGlyph> Glyphs { get; }

    public IReadOnlyList<char> Unknown { get; }

    public int Length => Glyphs.Count;

    public int Sum => Glyphs.Sum(glyph => glyph.Worth);

    public decimal? LengthMultiplier =>
        SpellCost.TryGetLengthMultiplier(Length, out var multiplier) ? multiplier : null;

    public decimal? Total =>
        LengthMultiplier is decimal multiplier ? Sum * multiplier : null;
}
