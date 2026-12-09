# hasbati-hijri-date-visualstudio

A Visual Studio extension, written in C# with the out-of-process VisualStudio.Extensibility SDK, that inserts and converts Umm al-Qura Hijri dates in the editor.

<div dir="rtl">

إضافة حاسبتي للتاريخ الهجري لبرنامج Visual Studio، مكتوبة بلغة C#. الكود مفتوح المصدر برخصة MIT، ويسعدنا استقبال الملاحظات والتحسينات من خلال Issues أو Pull Requests.

</div>

## Why a lookup table instead of `UmAlQuraCalendar`?

.NET ships `System.Globalization.UmAlQuraCalendar`, but it only covers 1318 to 1500 AH. This extension stores the month lengths for 1300 to 1600 AH in a 903-character hex string, three hex digits per year with one bit per month (set means 30 days). The data was generated from ICU, so results match the Hasbati extensions for VS Code, JetBrains and Obsidian on every day.

Converting is a binary search over the cumulative month starts in one direction, and an array lookup in the other.

## Layout

```
src/HasbatiHijri/
  HijriCalendar.cs            date engine, formats and parsing (no VS dependency)
  HasbatiHijriExtension.cs    extension entry point and Marketplace metadata
  HijriMenu.cs                Extensions menu group
  InsertHijriDateCommand.cs   prompt with five formats, inserted at every caret
  ConvertDateCommand.cs       converts selected dates or the date under each caret
  OpenConverterCommand.cs     opens the online converter
tests/CoreTests/              console test runner for HijriCalendar.cs
overview.md                   Marketplace description
```

## Building

You need Windows, the .NET 8 SDK and Visual Studio 2022 17.14 or later.

```bash
dotnet run --project tests/CoreTests/CoreTests.csproj
msbuild src/HasbatiHijri/HasbatiHijri.csproj -restore -p:Configuration=Release
```

The `.vsix` file is written under `src/HasbatiHijri/bin/Release`. Every push is built on GitHub Actions, and the package is attached to the run as an artifact.

The test runner also compares the table with `UmAlQuraCalendar` across the range .NET supports and prints how many days differ.

## License

[MIT](LICENSE), Hasbati.com
