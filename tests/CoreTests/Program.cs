using System;
using HasbatiHijri;

int passed = 0;
int failed = 0;

void Check(string name, bool ok, string detail = "")
{
    if (ok)
    {
        passed++;
    }
    else
    {
        failed++;
        Console.WriteLine($"FAIL {name} {detail}");
    }
}

void Equal(string name, object? expected, object? actual) =>
    Check(name, Equals(expected, actual), $"expected [{expected}] got [{actual}]");

var day = new DateTime(2026, 12, 8);
Equal("today", new HijriDate(1448, 6, 28), HijriCalendar.ToHijri(day));
Equal("epoch", new HijriDate(1300, 1, 1), HijriCalendar.ToHijri(new DateTime(1882, 11, 12)));
Equal("last day", new DateTime(2174, 11, 25), HijriCalendar.LastDay);
Equal("before range", null, HijriCalendar.ToHijri(new DateTime(1882, 11, 11)));
Equal("after range", null, HijriCalendar.ToHijri(new DateTime(2174, 11, 26)));
Equal("ramadan 1448", new DateTime(2027, 2, 8), HijriCalendar.ToGregorian(1448, 9, 1));

int days = 0;
int broken = 0;
for (DateTime d = HijriCalendar.FirstDay; d <= HijriCalendar.LastDay; d = d.AddDays(1))
{
    HijriDate h = HijriCalendar.ToHijri(d)!.Value;
    if (HijriCalendar.ToGregorian(h.Year, h.Month, h.Day) != d)
    {
        broken++;
    }

    days++;
}

Check("round trip", broken == 0 && days == 106665, $"days={days} broken={broken}");

for (int y = HijriCalendar.MinYear; y <= HijriCalendar.MaxYear; y++)
{
    for (int m = 1; m <= 12; m++)
    {
        int length = HijriCalendar.MonthLength(y, m);
        Check($"length {y}-{m}", length == 29 || length == 30);
        Check($"day 30 {y}-{m}", (HijriCalendar.ToGregorian(y, m, 30) is not null) == (length == 30));
    }
}

Equal("arabic full", "الثلاثاء، 28 جمادى الآخرة 1448 هـ", HijriCalendar.Format(HijriFormat.ArabicFull, day));
Equal("iso", "1448-06-28", HijriCalendar.Format(HijriFormat.Iso, day));
Equal("with gregorian", "28 جمادى الآخرة 1448 هـ (8 ديسمبر 2026 م)", HijriCalendar.Format(HijriFormat.WithGregorian, day));
Equal("english", "28 Jumada II 1448 AH", HijriCalendar.Format(HijriFormat.English, day));
Equal("csharp", "new DateTime(1448, 6, 28, new UmAlQuraCalendar())", HijriCalendar.Format(HijriFormat.CSharp, day));

Equal("parse iso", day, HijriCalendar.Parse("2026-12-08")?.Date);
Equal("parse dmy", day, HijriCalendar.Parse("08/12/2026")?.Date);
Equal("parse arabic digits", day, HijriCalendar.Parse("١٤٤٨-٠٦-٢٨ هـ")?.Date);
Equal("parse persian digits", day, HijriCalendar.Parse("۱۴۴۸/۰۶/۲۸")?.Date);
Equal("parse hijri dmy", DateCalendar.Hijri, HijriCalendar.Parse("28/6/1448")?.Calendar);
Equal("invalid gregorian", "invalidGregorian", HijriCalendar.Parse("2026-02-30")?.Error);
Equal("invalid hijri", "invalidHijri", HijriCalendar.Parse("1448-13-01")?.Error);
Equal("hijri range", "range", HijriCalendar.Parse("1650-01-01")?.Error);
Equal("gregorian range", "range", HijriCalendar.Parse("1750-01-01")?.Error);
Equal("not a date", null, HijriCalendar.Parse("1.2.3"));

Equal("convert to hijri", "1448-06-28 (الثلاثاء، 28 جمادى الآخرة 1448 هـ)", HijriCalendar.ConversionText(HijriCalendar.Parse("2026-12-08")!));
Equal("convert to gregorian", "2026-12-08 (الثلاثاء، 8 ديسمبر 2026 م)", HijriCalendar.ConversionText(HijriCalendar.Parse("1448-06-28")!));
Equal("find date", (5, 10), HijriCalendar.FindDateAt("due: 2026-12-08 ok", 8));
Equal("no date", null, HijriCalendar.FindDateAt("nothing here", 3));

Equal("1 Ramadan 1445", new DateTime(2024, 3, 11), HijriCalendar.ToGregorian(1445, 9, 1));
Equal("1 Shawwal 1446", new DateTime(2025, 3, 30), HijriCalendar.ToGregorian(1446, 10, 1));
Equal("1 Ramadan 1447", new DateTime(2026, 2, 18), HijriCalendar.ToGregorian(1447, 9, 1));

var dotnet = new System.Globalization.UmAlQuraCalendar();
var periods = new (int From, int To)[] { (1900, 1949), (1950, 1999), (2000, 2029), (2030, 2077) };
foreach ((int from, int to) in periods)
{
    int compared = 0;
    int differ = 0;
    string examples = string.Empty;
    DateTime start = from == 1900 ? new DateTime(1900, 4, 30) : new DateTime(from, 1, 1);
    DateTime end = to == 2077 ? new DateTime(2077, 11, 16) : new DateTime(to, 12, 31);
    for (DateTime d = start; d <= end; d = d.AddDays(1))
    {
        HijriDate h = HijriCalendar.ToHijri(d)!.Value;
        int y = dotnet.GetYear(d);
        int m = dotnet.GetMonth(d);
        int dd = dotnet.GetDayOfMonth(d);
        if (h.Year != y || h.Month != m || h.Day != dd)
        {
            differ++;
            if (differ <= 3)
            {
                examples += $" {d:yyyy-MM-dd}: table {HijriCalendar.Iso(h)} vs .NET {y:D4}-{m:D2}-{dd:D2};";
            }
        }

        compared++;
    }

    Console.WriteLine($"Cross-check {from}-{to}: {compared} days, {differ} differ from UmAlQuraCalendar.{examples}");
}
Console.WriteLine($"{passed} checks passed, {failed} failed.");
return failed == 0 ? 0 : 1;
