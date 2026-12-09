namespace HasbatiHijri;

internal static class Messages
{
    public const string NoEditor = "Open a code file or text file first, then run this command again.";

    public const string PickFormat = "Today is {0}. Choose how to write it:";

    public const string NoDate = "Put the caret on a date such as 2026-12-09 or 1448-06-29, or select one, and run the command again.";

    public const string InvalidGregorian = "That day is not on the Gregorian calendar, so the text was left as it was.";

    public const string InvalidHijri = "Umm al-Qura has no such day in that Hijri month, so the text was left as it was.";

    public const string Range = "Dates between 1300 and 1600 AH are supported, which is 12 November 1882 to 25 November 2174.";

    public const string Partial = "{0} date(s) converted. {1} selection(s) did not hold a valid date and were not changed.";

    public static string ForError(string error) => error switch
    {
        "invalidGregorian" => InvalidGregorian,
        "invalidHijri" => InvalidHijri,
        "range" => Range,
        _ => NoDate,
    };
}
