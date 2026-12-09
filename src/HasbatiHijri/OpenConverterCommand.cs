namespace HasbatiHijri;

using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;

[VisualStudioContribution]
internal class OpenConverterCommand : Command
{
    public override CommandConfiguration CommandConfiguration => new("Open Hasbati Date Converter")
    {
        TooltipText = "Open the Hijri and Gregorian date converter on Hasbati.com in your browser",
    };

    public override Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        string url = HijriCalendar.SiteUrl("/date-converter/", "menu");
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        return Task.CompletedTask;
    }
}
