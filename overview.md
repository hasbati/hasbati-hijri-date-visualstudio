# Hasbati Hijri Date for Visual Studio

Building software for Saudi Arabia or the Gulf usually means two calendars: payroll cut-offs, government service dates, contract terms and Ramadan schedules are often written in Hijri. This extension puts the Umm al-Qura calendar inside Visual Studio, so you can stop checking a website every time a date shows up in a spec, a test fixture or a bug report.

## Insert today's Hijri date

Open **Extensions → Hasbati Hijri Date → Insert Hijri Date...**, or right-click in the editor. A small dialog shows today's date in five ready-made forms. Pick one and it is typed at every caret:

| Choice | Result |
|---|---|
| Arabic, with weekday | الثلاثاء، 28 جمادى الآخرة 1448 هـ |
| ISO-style | 1448-06-28 |
| Both calendars | 28 جمادى الآخرة 1448 هـ (8 ديسمبر 2026 م) |
| English | 28 Jumada II 1448 AH |
| C# expression | `new DateTime(1448, 6, 28, new UmAlQuraCalendar())` |

The C# choice writes a ready-to-compile `DateTime` built from `System.Globalization.UmAlQuraCalendar`, which is handy for unit tests and seed data.

## Convert dates in place

Select a date, or just leave the caret on one, and run **Convert Date (Gregorian / Hijri)**. `2026-12-08` becomes `1448-06-28 (الثلاثاء، 28 جمادى الآخرة 1448 هـ)`, and the reverse works too. With multiple carets, every date is converted in a single edit.

Dates can be written as `yyyy-MM-dd` or `dd/MM/yyyy` with `-`, `/` or `.`, and in Western, Arabic-Indic or Persian digits. Invalid days, such as 30 February or a 30th day in a 29-day Hijri month, are reported and left unchanged.

## Accuracy you can check

Month lengths come from the Umm al-Qura tables for 1300 to 1600 AH (1882 to 2174), the same data that browsers and Java use. A test run in the public repository checks every one of the 106,665 days in both directions.

## Requirements

Visual Studio 2022 version 17.14 or later, including Visual Studio 2026. The extension runs outside the IDE process and installs without a restart.

## Source and other editors

The code is open source on [GitHub](https://github.com/hasbati/hasbati-hijri-date-visualstudio). The same calendar is also available for VS Code, JetBrains IDEs and Obsidian. For quick conversions outside the IDE, use the [Hasbati date converter](https://hasbati.com/date-converter/?utm_source=visualstudio&utm_medium=marketplace&utm_campaign=hijri_date).
