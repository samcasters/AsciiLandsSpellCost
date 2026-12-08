namespace AsciiLandsSpellCost;

// Flat worths for this tool. Checked against the wiki on 8 December 2026
// (patch notes through game 0.5.11). The wiki prices a spell from base mana
// plus mark percentages. This table adds the worth of each character.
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

    public int Total => Glyphs.Sum(glyph => glyph.Worth);
}
