namespace HasbatiHijri;

using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;

internal static class HijriMenu
{
    [VisualStudioContribution]
    public static MenuConfiguration Menu => new("Hasbati Hijri Date")
    {
        Placements =
        [
            CommandPlacement.KnownPlacements.ExtensionsMenu,
        ],
        Children =
        [
            MenuChild.Command<InsertHijriDateCommand>(),
            MenuChild.Command<ConvertDateCommand>(),
            MenuChild.Separator,
            MenuChild.Command<OpenConverterCommand>(),
        ],
    };
}
