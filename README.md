# AsciiLands Spell Cost

A Windows console app that adds up the worth of each character in a spell.

This is a fan tool. It is not made or approved by the people who run [Asciilands](https://asciilands.io).

## Open it

Double-click `AsciiLandsSpellCost.exe` in this folder.

Type a spell and press Enter. The window lists each character and its worth, then a `Cost:` total. A blank line quits.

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

## Build from source

You need the .NET 8 SDK. From this folder:

```
dotnet publish src\AsciiLandsSpellCost\AsciiLandsSpellCost.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

Copy `publish\AsciiLandsSpellCost.exe` to this folder if you want the double-click file updated.
