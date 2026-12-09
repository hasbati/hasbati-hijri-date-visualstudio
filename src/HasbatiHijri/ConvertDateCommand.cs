namespace HasbatiHijri;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;

[VisualStudioContribution]
internal class ConvertDateCommand : Command
{
    public override CommandConfiguration CommandConfiguration => new("Convert Date (Gregorian / Hijri)")
    {
        TooltipText = "Rewrite the selected date, or the date at the caret, in the other calendar",
        Icon = new(ImageMoniker.KnownValues.ConvertPartition, IconSettings.IconAndText),
        Placements =
        [
            CommandPlacement.VsctParent(new Guid("{d309f791-903f-11d0-9efc-00a0c911004f}"), id: 0x01C0, priority: 0x0201),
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

        var edits = new List<(TextRange Range, string Text)>();
        var seen = new HashSet<int>();
        int skipped = 0;
        string lastError = "noDate";

        foreach (Selection selection in textView.Selections)
        {
            TextRange range;
            if (selection.IsEmpty)
            {
                ITextDocumentSnapshotLine line = selection.InsertionPosition.GetContainingLine();
                int lineStart = line.Text.Start.Offset;
                (int Start, int Length)? found = HijriCalendar.FindDateAt(line.Text.CopyToString(), selection.InsertionPosition.Offset - lineStart);
                if (found is null)
                {
                    skipped++;
                    lastError = "noDate";
                    continue;
                }

                range = new TextRange(textView.Document, lineStart + found.Value.Start, found.Value.Length);
            }
            else
            {
                range = selection.Extent;
            }

            if (!seen.Add(range.Start.Offset))
            {
                continue;
            }

            ParseOutcome? outcome = HijriCalendar.Parse(range.CopyToString());
            if (outcome is null || !outcome.IsDate)
            {
                skipped++;
                lastError = outcome?.Error ?? "noDate";
                continue;
            }

            edits.Add((range, HijriCalendar.ConversionText(outcome)));
        }

        if (edits.Count > 0)
        {
            await this.Extensibility.Editor().EditAsync(
                batch =>
                {
                    ITextDocumentEditor editor = textView.Document.AsEditable(batch);
                    foreach ((TextRange range, string text) in edits)
                    {
                        editor.Replace(range, text);
                    }
                },
                cancellationToken);
        }

        if (edits.Count == 0)
        {
            await this.Extensibility.Shell().ShowPromptAsync(Messages.ForError(lastError), PromptOptions.OK, cancellationToken);
        }
        else if (skipped > 0)
        {
            string message = string.Format(CultureInfo.InvariantCulture, Messages.Partial, edits.Count, skipped);
            await this.Extensibility.Shell().ShowPromptAsync(message, PromptOptions.OK, cancellationToken);
        }
    }
}
