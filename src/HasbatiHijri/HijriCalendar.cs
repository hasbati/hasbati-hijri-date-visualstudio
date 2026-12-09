namespace HasbatiHijri;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

internal readonly record struct HijriDate(int Year, int Month, int Day);

internal enum DateCalendar
{
    Gregorian,
    Hijri,
}

internal enum HijriFormat
{
    ArabicFull,
    Iso,
    WithGregorian,
    English,
    CSharp,
}

internal sealed record ParseOutcome(DateCalendar Calendar, DateTime Date, string? Error)
{
    public bool IsDate => this.Error is null;
}

internal static class HijriCalendar
{
    public const int MinYear = 1300;
    public const int MaxYear = 1600;

    public static readonly HijriFormat[] AllFormats =
    [
        HijriFormat.ArabicFull,
        HijriFormat.Iso,
        HijriFormat.WithGregorian,
        HijriFormat.English,
        HijriFormat.CSharp,
    ];

    private const string MonthBits =
        "5552ab9372b657636cb55aaa95649e95d2ba5b53aab4ba9652e2ad56db5a752f25e8ad16" +
        "a56ab56b4da9b92b2564ba9b35a6d95d4da5d4aa955369752f46e96d46a953525d4bd9ba" +
        "3b4b69b2aa554ada5d2da6d9eaae94d2ac564aea6d56ad55d4aa9352ba5b53a6b5ea9d52" +
        "d29a554ad56daea6e4ed1da2aaa95a2da5b9bb27646c95552ab4dbaba5b4da9d52aa592d" +
        "26d8ed2daad5aa5a4b4979372b6975d69d52c9592b25b4db9d55d2da5d4aa9554daad3aa" +
        "bd2bc4b89a9552d5adb6a6d4dc9d92aa69562ae56d36ab55aaa94d49d95d2ba5b55aad55" +
        "a9a92e26e55dada6d46a5b27a4d4ad56db5a754f49e92d26a563566b5baab92b2568ba9b" +
        "55aada5b4da9b52a9a536276575af26d46a95552ad4bd9ba574b69b52a9552da5d4daad9" +
        "6b2e95e2ac9692eaad56ad65d4ad1562bc5b53a6b5db2d64d29a554ad96daea6e8ed1da4" +
        "d4aa6a2da5b9b72b686d16554ab95b2ba5b5da9d52ca694e46e95d4daad5aaaa4d49b937" +
        "4b6975d6ad52aa594b2ab55bad95d2dc5d92b25555ab55b4ba97a2745593aab4d69d65d2" +
        "ba5b4aa954ad15d2dd9da5b45a952d25b8b717656db6aacaa9652b15b2bb5b6daab94d46" +
        "a8d52da9d55a755749f13e4aa965566b5baab94";

    private static readonly DateTime Epoch = new(1882, 11, 12);

    private static readonly int[] MonthStarts = BuildMonthStarts();

    private static readonly string[] HijriMonthsArabic =
    [
        "محرم", "صفر", "ربيع الأول", "ربيع الآخر", "جمادى الأولى", "جمادى الآخرة",
        "رجب", "شعبان", "رمضان", "شوال", "ذو القعدة", "ذو الحجة",
    ];

    private static readonly string[] HijriMonthsEnglish =
    [
        "Muharram", "Safar", "Rabiʻ I", "Rabiʻ II", "Jumada I", "Jumada II",
        "Rajab", "Shaʻban", "Ramadan", "Shawwal", "Dhuʻl-Qiʻdah", "Dhuʻl-Hijjah",
    ];

    private static readonly string[] GregorianMonthsArabic =
    [
        "يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو",
        "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر",
    ];

    private static readonly string[] WeekdaysArabic =
    [
        "الأحد", "الاثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة", "السبت",
    ];

    private static readonly Regex DateInText = new(
        "[0-9\\u0660-\\u0669\\u06F0-\\u06F9]{1,4}[-/.][0-9\\u0660-\\u0669\\u06F0-\\u06F9]{1,2}[-/.][0-9\\u0660-\\u0669\\u06F0-\\u06F9]{1,4}",
        RegexOptions.CultureInvariant);

    private static readonly Regex YearFirst = new("^([0-9]{4})[-/.]([0-9]{1,2})[-/.]([0-9]{1,2})$", RegexOptions.CultureInvariant);

    private static readonly Regex YearLast = new("^([0-9]{1,2})[-/.]([0-9]{1,2})[-/.]([0-9]{4})$", RegexOptions.CultureInvariant);

    private static readonly Regex Brackets = new("^[(\\[]|[)\\]]$", RegexOptions.CultureInvariant);

    private static readonly Regex Suffix = new("\\s*(هـ|ه|م|AH|A\\.H\\.|CE|AD)\\.?$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    public static DateTime FirstDay => Epoch;

    public static DateTime LastDay => Epoch.AddDays(MonthStarts[MonthStarts.Length - 1] - 1);

    public static HijriDate? ToHijri(DateTime date)
    {
        int days = (int)(date.Date - Epoch).TotalDays;
        if (days < 0 || days >= MonthStarts[MonthStarts.Length - 1])
        {
            return null;
        }

        int index = Array.BinarySearch(MonthStarts, days);
        if (index < 0)
        {
            index = ~index - 1;
        }

        return new HijriDate(MinYear + (index / 12), (index % 12) + 1, days - MonthStarts[index] + 1);
    }

    public static DateTime? ToGregorian(int year, int month, int day)
    {
        if (year < MinYear || year > MaxYear || month < 1 || month > 12 || day < 1)
        {
            return null;
        }

        int index = ((year - MinYear) * 12) + month - 1;
        if (day > MonthStarts[index + 1] - MonthStarts[index])
        {
            return null;
        }

        return Epoch.AddDays(MonthStarts[index] + day - 1);
    }

    public static int MonthLength(int year, int month)
    {
        int index = ((year - MinYear) * 12) + month - 1;
        return MonthStarts[index + 1] - MonthStarts[index];
    }

    public static string Iso(HijriDate h) => FormattableString.Invariant($"{h.Year:D4}-{h.Month:D2}-{h.Day:D2}");

    public static string ArabicText(DateTime date, bool withWeekday)
    {
        HijriDate h = ToHijri(date) ?? throw new ArgumentOutOfRangeException(nameof(date));
        string text = FormattableString.Invariant($"{h.Day} {HijriMonthsArabic[h.Month - 1]} {h.Year} هـ");
        return withWeekday ? WeekdaysArabic[(int)date.DayOfWeek] + "، " + text : text;
    }

    public static string GregorianArabicText(DateTime date, bool withWeekday)
    {
        string text = FormattableString.Invariant($"{date.Day} {GregorianMonthsArabic[date.Month - 1]} {date.Year} م");
        return withWeekday ? WeekdaysArabic[(int)date.DayOfWeek] + "، " + text : text;
    }

    public static string Format(HijriFormat format, DateTime date)
    {
        HijriDate h = ToHijri(date) ?? throw new ArgumentOutOfRangeException(nameof(date));
        return format switch
        {
            HijriFormat.Iso => Iso(h),
            HijriFormat.WithGregorian => ArabicText(date, false) + " (" + GregorianArabicText(date, false) + ")",
            HijriFormat.English => FormattableString.Invariant($"{h.Day} {HijriMonthsEnglish[h.Month - 1]} {h.Year} AH"),
            HijriFormat.CSharp => FormattableString.Invariant($"new DateTime({h.Year}, {h.Month}, {h.Day}, new UmAlQuraCalendar())"),
            _ => ArabicText(date, true),
        };
    }

    public static string NormalizeDigits(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (char c in text)
        {
            if (c >= '\u0660' && c <= '\u0669')
            {
                builder.Append((char)('0' + (c - '\u0660')));
            }
            else if (c >= '\u06F0' && c <= '\u06F9')
            {
                builder.Append((char)('0' + (c - '\u06F0')));
            }
            else
            {
                builder.Append(c);
            }
        }

        return builder.ToString();
    }

    public static ParseOutcome? Parse(string raw)
    {
        string s = NormalizeDigits(raw.Trim());
        s = Brackets.Replace(s, string.Empty);
        s = Suffix.Replace(s, string.Empty).Trim();

        int year;
        int month;
        int day;
        Match match = YearFirst.Match(s);
        if (match.Success)
        {
            year = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            month = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
            day = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
        }
        else
        {
            match = YearLast.Match(s);
            if (!match.Success)
            {
                return null;
            }

            day = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            month = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
            year = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
        }

        if (year >= 1700)
        {
            if (month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            {
                return new ParseOutcome(DateCalendar.Gregorian, default, "invalidGregorian");
            }

            var date = new DateTime(year, month, day);
            return ToHijri(date) is null
                ? new ParseOutcome(DateCalendar.Gregorian, default, "range")
                : new ParseOutcome(DateCalendar.Gregorian, date, null);
        }

        if (year >= MinYear && year <= MaxYear)
        {
            DateTime? date = ToGregorian(year, month, day);
            return date is null
                ? new ParseOutcome(DateCalendar.Hijri, default, "invalidHijri")
                : new ParseOutcome(DateCalendar.Hijri, date.Value, null);
        }

        return new ParseOutcome(DateCalendar.Hijri, default, "range");
    }

    public static (int Start, int Length)? FindDateAt(string line, int column)
    {
        foreach (Match match in DateInText.Matches(line))
        {
            if (column >= match.Index && column <= match.Index + match.Length)
            {
                return (match.Index, match.Length);
            }

            if (match.Index > column)
            {
                break;
            }
        }

        return null;
    }

    public static string ConversionText(ParseOutcome outcome)
    {
        if (outcome.Calendar == DateCalendar.Gregorian)
        {
            HijriDate h = ToHijri(outcome.Date) ?? throw new ArgumentOutOfRangeException(nameof(outcome));
            return Iso(h) + " (" + ArabicText(outcome.Date, true) + ")";
        }

        return outcome.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " (" + GregorianArabicText(outcome.Date, true) + ")";
    }

    public static string SiteUrl(string path, string content) =>
        "https://hasbati.com" + path + "?utm_source=visualstudio&utm_medium=extension&utm_campaign=hijri_date&utm_content=" + Uri.EscapeDataString(content);

    private static int[] BuildMonthStarts()
    {
        var starts = new int[((MaxYear - MinYear + 1) * 12) + 1];
        int index = 0;
        for (int y = 0; y <= MaxYear - MinYear; y++)
        {
            int bits = Convert.ToInt32(MonthBits.Substring(y * 3, 3), 16);
            for (int m = 0; m < 12; m++)
            {
                starts[index + 1] = starts[index] + (((bits >> m) & 1) == 1 ? 30 : 29);
                index++;
            }
        }

        return starts;
    }
}
