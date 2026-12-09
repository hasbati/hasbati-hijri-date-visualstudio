namespace HasbatiHijri;

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;

[VisualStudioContribution]
internal class InsertHijriDateCommand : Command
{
    public override CommandConfiguration CommandConfiguration => new("Insert Hijri Date...")
    {
        TooltipText = "Pick how today's Umm al-Qura date is written and insert it at the caret",
        Icon = new(ImageMoniker.KnownValues.Calendar, IconSettings.IconAndText),
        Placements =
        [
            CommandPlacement.VsctParent(new Guid("{d309f791-903f-11d0-9efc-00a0c911004f}"), id: 0x01C0, priority: 0x0200),
        ],
        VisibleWhen = ActivationConstraint.ClientContext(ClientContextKey.Shell.ActiveEditorContentType, ".+"),
    };

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        using ITextViewSnapshot? textView = await context.GetActiveTextViewAsync(cancellationToken);
        if (textView is null)
        {
            await this.Extensibility.Shell().ShowPromptAsync(Messages.NoEditor, PromptOptions.OK, cancellationToken);
            return;
        }

        DateTime today = DateTime.Today;
        var options = new PromptOptions<int>
        {
            DismissedReturns = -1,
            DefaultChoiceIndex = 0,
        };
        for (int i = 0; i < HijriCalendar.AllFormats.Length; i++)
        {
            options.Choices.Add(HijriCalendar.Format(HijriCalendar.AllFormats[i], today), i);
        }

        int choice = await this.Extensibility.Shell().ShowPromptAsync(
            string.Format(System.Globalization.CultureInfo.InvariantCulture, Messages.PickFormat, HijriCalendar.ArabicText(today, true)),
            options,
            cancellationToken);
        if (choice < 0)
        {
            return;
        }

        string text = HijriCalendar.Format(HijriCalendar.AllFormats[choice], today);
        await this.Extensibility.Editor().EditAsync(
            batch =>
            {
                ITextDocumentEditor editor = textView.Document.AsEditable(batch);
                foreach (Selection selection in textView.Selections)
                {
                    editor.Replace(selection.Extent, text);
                }
            },
            cancellationToken);
    }
}
