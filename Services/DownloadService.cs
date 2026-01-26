using OnePiece.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Text.RegularExpressions;

namespace OnePiece.Services;

public class DownloadService : IDocument
{
    private readonly JournalModel _journal;

    public DownloadService(JournalModel journal)
    {
        _journal = journal;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(2, Unit.Centimetre);
            page.DefaultTextStyle(x => x.FontSize(12));

            page.Content().Column(col =>
            {
                // Title
                col.Item().Text(_journal.Title).FontSize(20).Bold();

                // Date
                col.Item().Text(_journal.CreatedAt.ToString("MMMM dd, yyyy")).FontSize(10).Italic();

                col.Item().PaddingVertical(10);

                // Tag
                col.Item().Text($"Tag: {_journal.Tag}");

                // Primary Mood
                col.Item().Text($"Primary Mood: {_journal.PrimaryMood}");

                // Secondary Moods
                if (_journal.SecondaryMood?.Any() == true)
                    col.Item().Text("Secondary Moods: " + string.Join(", ", _journal.SecondaryMood));

                col.Item().PaddingVertical(5);

                // Convert rich text / HTML to lines
                var lines = HtmlToPlainTextWithMarkers(_journal.Content).Split('\n');

                foreach (var line in lines)
                {
                    var trimmed = line.Trim();
                    if (string.IsNullOrWhiteSpace(trimmed)) continue;

                    if (trimmed.StartsWith("H1:"))
                        col.Item().Text(trimmed.Substring(3).Trim()).FontSize(24).Bold();
                    else if (trimmed.StartsWith("H2:"))
                        col.Item().Text(trimmed.Substring(3).Trim()).FontSize(18).Bold();
                    else if (trimmed.StartsWith("OL:"))
                        col.Item().PaddingLeft(20).Text(trimmed.Substring(3).Trim()).FontSize(12);
                    else if (trimmed.StartsWith("UL:"))
                        col.Item().PaddingLeft(20).Text(trimmed.Substring(3).Trim()).FontSize(12);
                    else
                        col.Item().Text(trimmed).FontSize(12);
                }
            });
        });
    }

    private string HtmlToPlainTextWithMarkers(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        html = System.Net.WebUtility.HtmlDecode(html);

        // Headings
        html = Regex.Replace(html, @"<h1.*?>(.*?)</h1>", m => "\nH1:" + m.Groups[1].Value + "\n", RegexOptions.IgnoreCase);
        html = Regex.Replace(html, @"<h2.*?>(.*?)</h2>", m => "\nH2:" + m.Groups[1].Value + "\n", RegexOptions.IgnoreCase);

        // Paragraphs
        html = Regex.Replace(html, @"</p>", "\n", RegexOptions.IgnoreCase);
        html = Regex.Replace(html, @"<p.*?>", "", RegexOptions.IgnoreCase);

        // Line breaks
        html = Regex.Replace(html, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);

        // Ordered lists
        int olIndex = 1;
        html = Regex.Replace(html, @"<li.*?>(.*?)</li>", m =>
        {
            string item = m.Groups[1].Value.Trim();
            string prefix = olIndex + ". ";
            olIndex++;
            return "OL:" + prefix + item + "\n"; 
        }, RegexOptions.IgnoreCase);

        // Unordered lists
        html = Regex.Replace(html, @"<li.*?>(.*?)</li>", m =>
        {
            string item = m.Groups[1].Value.Trim();
            return "UL:• " + item + "\n"; 
        }, RegexOptions.IgnoreCase);


        // Remove remaining tags
        html = Regex.Replace(html, @"<.*?>", string.Empty);

        // Normalize multiple line breaks
        html = Regex.Replace(html, @"\n\s*\n", "\n\n");

        return html.Trim();
    }

    public byte[] GetPdfBytes()
    {
        using var ms = new MemoryStream();
        this.GeneratePdf(ms);
        return ms.ToArray();
    }
}
