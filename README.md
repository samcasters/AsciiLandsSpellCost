# AsciiLands Spell Cost

A Windows console app that adds up the worth of each character in a spell, then multiplies by the spell's length.

This is a fan tool. It is not made or approved by the people who run [Asciilands](https://asciilands.io).

## Open it

Double-click `AsciiLandsSpellCost.exe` in this folder.

Type a spell and press Enter. The window lists each character and its worth, then the length multiplier and a `Cost:` total. A blank line quits.

Spaces are skipped. A character that is not in the table below is named, and that line has no total. `N` is the capital N.

You can also start it with the spell already typed:

```
AsciiLandsSpellCost.exe "<*N%"
```

That prints the lines and the total, then closes.

## Worth

Every copy of a character adds its worth.

| Worth | Characters |
| --- | --- |
| 10 | `-` `.` `!` `=` |
| 15 | `*` `N` `#` `+` |
| 20 | `o` `:` |
| 30 | `>` `,` `)` `^` |
| 40 | `<` `@` `|` |
| 100 | `%` |

`<*N%` is 40 + 15 + 15 + 100 = 170.

## Length

Count the characters that have a worth. Spaces do not count. Multiply that sum by the length.

| Length | Times |
| --- | --- |
| 1 to 4 | 1 |
| 5 to 6 | 1.5 |
| 7 to 8 | 2 |
| 9 to 10 | 2.5 |

`<*N%` is 4 characters, so 170 × 1 = 170. Five `*` is 75 × 1.5 = 112.5. Eight `%` is 800 × 2 = 1600. Ten `-` is 100 × 2.5 = 250.

A total can end in .5. A spell longer than 10 characters is outside this table. The window says so and does not print a cost.

## Build from source

You need the .NET 8 SDK. From this folder:

```
dotnet publish src\AsciiLandsSpellCost\AsciiLandsSpellCost.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

Copy `publish\AsciiLandsSpellCost.exe` to this folder if you want the double-click file updated.
