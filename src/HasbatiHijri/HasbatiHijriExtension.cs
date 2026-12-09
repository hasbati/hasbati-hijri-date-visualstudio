namespace HasbatiHijri;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.Extensibility;

[VisualStudioContribution]
public class HasbatiHijriExtension : Extension
{
    public override ExtensionConfiguration ExtensionConfiguration => new()
    {
        Metadata = new(
            id: "HasbatiHijriDate.4d8c2f61-7a3e-4b19-9c5d-2e6f0a8b1c37",
            version: this.ExtensionAssemblyVersion,
            publisherName: "Hasbati - حاسبتي",
            displayName: "Hasbati Hijri Date",
            description: "Write today's Umm al-Qura Hijri date into code, comments and test data, or turn a Gregorian date in the editor into its Hijri equivalent.")
        {
            MoreInfo = "https://hasbati.com/date-converter/?utm_source=visualstudio&utm_medium=extension&utm_campaign=hijri_date&utm_content=more_info",
            License = "LICENSE.txt",
            Icon = "icon.png",
            PreviewImage = "preview.png",
            Preview = false,
        },
    };

    protected override void InitializeServices(IServiceCollection serviceCollection)
    {
        base.InitializeServices(serviceCollection);
    }
}
