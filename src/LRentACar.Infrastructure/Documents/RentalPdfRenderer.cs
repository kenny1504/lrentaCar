using System.Globalization;
using System.Text;
using LRentACar.Core;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace LRentACar.Infrastructure;

internal static class RentalPdfRenderer
{
    private static readonly Color Ink = Color.FromRgb(21, 21, 21);
    private static readonly Color Brand = Color.FromRgb(244, 229, 0);
    private static readonly Color Muted = Color.FromRgb(79, 89, 99);
    private static readonly Color Line = Color.FromRgb(221, 226, 229);
    private const double ContentWidthMm = 178;

    public static byte[] Render(RentalDocumentPresentation model, CultureInfo culture, string webRoot)
    {
        RentalDocumentFontResolver.EnsureConfigured(webRoot);
        var document = CreateDocument(model);
        var section = document.AddSection();
        ConfigurePage(section, model, culture);
        AddBrandHeader(section, model, webRoot);
        AddMetadata(section, model, culture);
        AddFields(section, Text(culture, "Customer"), model.CustomerFields);
        AddFields(section, Text(culture, "Vehicle"), model.VehicleFields);
        AddFields(section, Text(culture, "Trip"), model.TripFields);
        AddFields(section, Text(culture, "Handover"), model.HandoverFields);
        AddAmounts(section, model, culture);

        var renderer = new PdfDocumentRenderer { Document = document };
        renderer.RenderDocument();
        using var stream = new MemoryStream();
        using var pdf = renderer.PdfDocument;
        pdf.Save(stream, false);
        return stream.ToArray();
    }

    private static Document CreateDocument(RentalDocumentPresentation model)
    {
        var document = new Document();
        document.Info.Title = $"{model.Title} - {model.Number}";
        document.Info.Author = model.BusinessName;
        document.Info.Subject = model.Title;
        var normal = document.Styles[StyleNames.Normal]!;
        normal.Font.Name = "Barlow";
        normal.Font.Size = 10;
        normal.Font.Color = Ink;
        normal.ParagraphFormat.SpaceAfter = Unit.FromMillimeter(2);
        normal.ParagraphFormat.LineSpacingRule = LineSpacingRule.Multiple;
        normal.ParagraphFormat.LineSpacing = 1.12;
        normal.ParagraphFormat.WidowControl = true;
        var heading = document.Styles[StyleNames.Heading2]!;
        heading.Font.Name = "Barlow Condensed";
        heading.Font.Size = 15;
        heading.Font.Bold = true;
        heading.Font.Color = Ink;
        heading.ParagraphFormat.SpaceBefore = Unit.FromMillimeter(5);
        heading.ParagraphFormat.SpaceAfter = Unit.FromMillimeter(2);
        heading.ParagraphFormat.KeepWithNext = true;
        return document;
    }

    private static void ConfigurePage(Section section, RentalDocumentPresentation model, CultureInfo culture)
    {
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.TopMargin = Unit.FromMillimeter(19);
        section.PageSetup.BottomMargin = Unit.FromMillimeter(20);
        section.PageSetup.LeftMargin = Unit.FromMillimeter(16);
        section.PageSetup.RightMargin = Unit.FromMillimeter(16);
        section.PageSetup.HeaderDistance = Unit.FromMillimeter(8);
        section.PageSetup.FooterDistance = Unit.FromMillimeter(9);
        var header = section.Headers.Primary.AddParagraph();
        header.Format.Font.Size = 8;
        header.Format.Font.Color = Muted;
        header.Format.TabStops.AddTabStop(Unit.FromMillimeter(ContentWidthMm), TabAlignment.Right);
        header.AddText(Clean(model.BusinessName));
        header.AddTab();
        header.AddText(Clean(model.Number));

        var footer = section.Footers.Primary.AddParagraph();
        footer.Format.Borders.Top.Color = Line;
        footer.Format.Borders.Top.Width = Unit.FromPoint(.5);
        footer.Format.SpaceBefore = Unit.FromMillimeter(2);
        footer.Format.Font.Size = 8;
        footer.Format.Font.Color = Muted;
        footer.Format.TabStops.AddTabStop(Unit.FromMillimeter(ContentWidthMm), TabAlignment.Right);
        footer.AddText(Clean(model.Number));
        footer.AddTab();
        footer.AddText(Text(culture, "Page") + " ");
        footer.AddPageField();
        footer.AddText(" " + Text(culture, "Of") + " ");
        footer.AddNumPagesField();
    }

    private static void AddBrandHeader(Section section, RentalDocumentPresentation model, string webRoot)
    {
        var table = NewTable(section, 64, 114);
        table.TopPadding = Unit.FromMillimeter(4);
        table.BottomPadding = Unit.FromMillimeter(4);
        table.LeftPadding = Unit.FromMillimeter(5);
        table.RightPadding = Unit.FromMillimeter(5);
        var row = table.AddRow();
        row.Cells[0].Shading.Color = Ink;
        row.VerticalAlignment = VerticalAlignment.Center;
        var logo = row.Cells[0].AddParagraph().AddImage("base64:" + Convert.ToBase64String(File.ReadAllBytes(Path.Combine(webRoot, "images", "logo.png"))));
        logo.Width = Unit.FromMillimeter(45);
        logo.LockAspectRatio = true;
        var title = row.Cells[1].AddParagraph(Clean(model.Title));
        title.Format.Font.Name = "Barlow Condensed";
        title.Format.Font.Size = 22;
        title.Format.Font.Bold = true;
        title.Format.Font.Color = Ink;
        title.Format.Alignment = ParagraphAlignment.Right;
        title.Format.SpaceAfter = Unit.FromMillimeter(2);
        var number = row.Cells[1].AddParagraph(Clean(model.Number));
        number.Format.Font.Size = 14;
        number.Format.Font.Bold = true;
        number.Format.Font.Color = Ink;
        number.Format.Alignment = ParagraphAlignment.Right;
        var status = row.Cells[1].AddParagraph(Clean(model.Status));
        status.Format.Font.Size = 10;
        status.Format.Font.Color = Muted;
        status.Format.Alignment = ParagraphAlignment.Right;
        status.Format.SpaceAfter = 0;
        table.Borders.Bottom.Color = Brand;
        table.Borders.Bottom.Width = Unit.FromPoint(3);
    }

    private static void AddMetadata(Section section, RentalDocumentPresentation model, CultureInfo culture)
    {
        var intro = section.AddParagraph(Text(culture, "RecordHelp"));
        intro.Format.Font.Color = Muted;
        intro.Format.Font.Size = 9;
        intro.Format.SpaceBefore = Unit.FromMillimeter(3);
        intro.Format.SpaceAfter = Unit.FromMillimeter(2);
        AddFieldGrid(section,
        [
            new(Text(culture, "CreatedAt"), model.CreatedAt), new(Text(culture, "UpdatedAt"), model.UpdatedAt),
            new(Text(culture, "Source"), model.Source), new(Text(culture, "BusinessContactCurrent"),
                string.IsNullOrWhiteSpace(model.BusinessContact) ? Text(culture, "NotRecorded") : model.BusinessContact)
        ]);
        var zone = section.AddParagraph(Text(culture, "TimeZone"));
        zone.Format.Font.Size = 8;
        zone.Format.Font.Color = Muted;
        zone.Format.SpaceBefore = Unit.FromMillimeter(1);
    }

    private static void AddFields(Section section, string title, IReadOnlyList<RentalDocumentField> fields)
    {
        AddSectionTitle(section, title);
        AddFieldGrid(section, fields);
    }

    private static void AddSectionTitle(Section section, string title)
    {
        var paragraph = section.AddParagraph(Clean(title), StyleNames.Heading2);
        paragraph.Format.Borders.Bottom.Color = Brand;
        paragraph.Format.Borders.Bottom.Width = Unit.FromPoint(1.5);
        paragraph.Format.Borders.DistanceFromBottom = Unit.FromMillimeter(1);
    }

    private static void AddFieldGrid(Section section, IReadOnlyList<RentalDocumentField> fields)
    {
        var table = NewTable(section, ContentWidthMm / 2, ContentWidthMm / 2);
        table.LeftPadding = Unit.FromMillimeter(2);
        table.RightPadding = Unit.FromMillimeter(4);
        table.TopPadding = Unit.FromMillimeter(2);
        table.BottomPadding = Unit.FromMillimeter(2);
        for (var index = 0; index < fields.Count; index += 2)
        {
            var left = CellParts(fields[index].Value);
            var right = index + 1 < fields.Count ? CellParts(fields[index + 1].Value) : [];
            for (var part = 0; part < Math.Max(left.Count, right.Count); part++)
            {
                var row = table.AddRow();
                row.Borders.Bottom.Color = Line;
                row.Borders.Bottom.Width = Unit.FromPoint(.35);
                if (part < left.Count) AddFieldCell(row.Cells[0], fields[index] with { Value = left[part] });
                if (part < right.Count) AddFieldCell(row.Cells[1], fields[index + 1] with { Value = right[part] });
            }
        }
        if (table.Rows.Count is > 0 and <= 3) table.Rows[0].KeepWith = table.Rows.Count - 1;
    }

    private static void AddFieldCell(Cell cell, RentalDocumentField field)
    {
        var label = cell.AddParagraph(Clean(field.Label));
        label.Format.Font.Size = 8;
        label.Format.Font.Color = Muted;
        label.Format.SpaceAfter = Unit.FromMillimeter(.6);
        var value = cell.AddParagraph(Clean(field.Value));
        value.Format.Font.Size = 10;
        value.Format.SpaceAfter = 0;
    }

    private static void AddAmounts(Section section, RentalDocumentPresentation model, CultureInfo culture)
    {
        AddSectionTitle(section, Text(culture, "AdditionalCharges"));
        if (model.Charges.Count == 0) AddMutedParagraph(section, Text(culture, "NoAdditionalCharges"));
        else AddKeyValues(section, model.Charges);
        AddSectionTitle(section, Text(culture, "FinancialSummary"));
        var summary = AddKeyValues(section, model.SummaryFields);
        var row = summary.AddRow();
        row.Shading.Color = Brand;
        row.TopPadding = row.BottomPadding = Unit.FromMillimeter(3);
        row.VerticalAlignment = VerticalAlignment.Center;
        var label = row.Cells[0].AddParagraph(Clean(model.TotalLabel));
        label.Format.Font.Bold = true;
        label.Format.SpaceAfter = 0;
        var value = row.Cells[1].AddParagraph(Clean(model.TotalDue));
        value.Format.Font.Bold = true;
        value.Format.Font.Size = 14;
        value.Format.Alignment = ParagraphAlignment.Right;
        value.Format.SpaceAfter = 0;
        summary.Rows[0].KeepWith = summary.Rows.Count - 1;
    }

    private static Table AddKeyValues(Section section, IReadOnlyList<RentalDocumentField> fields)
    {
        var table = NewTable(section, 113, 65);
        table.LeftPadding = table.RightPadding = Unit.FromMillimeter(3);
        table.TopPadding = table.BottomPadding = Unit.FromMillimeter(1.8);
        foreach (var field in fields)
        {
            var labels = CellParts(field.Label);
            var values = CellParts(field.Value);
            for (var part = 0; part < Math.Max(labels.Count, values.Count); part++)
            {
                var row = table.AddRow();
                row.Borders.Bottom.Color = Line;
                row.Borders.Bottom.Width = Unit.FromPoint(.35);
                var label = row.Cells[0].AddParagraph(part < labels.Count ? Clean(labels[part]) : string.Empty);
                label.Format.SpaceAfter = 0;
                var value = row.Cells[1].AddParagraph(part < values.Count ? Clean(values[part]) : string.Empty);
                value.Format.Alignment = ParagraphAlignment.Right;
                value.Format.Font.Bold = true;
                value.Format.SpaceAfter = 0;
            }
        }
        return table;
    }

    private static void AddMutedParagraph(Section section, string text)
    {
        var paragraph = section.AddParagraph(Clean(text));
        paragraph.Format.Font.Color = Muted;
        paragraph.Format.Font.Size = 9;
    }

    private static Table NewTable(Section section, params double[] widths)
    {
        var table = section.AddTable();
        table.Rows.LeftIndent = 0;
        foreach (var width in widths) table.AddColumn(Unit.FromMillimeter(width));
        return table;
    }

    private static string Text(CultureInfo culture, string key) => RentalDocumentText.GetFor(culture, key);

    private static IReadOnlyList<string> CellParts(string value)
    {
        // MigraDoc does not split table rows across pages. Bound each fragment while retaining every character.
        var parts = new List<string>();
        var part = new StringBuilder();
        var lines = 1;
        foreach (var rune in value.EnumerateRunes())
        {
            part.Append(rune);
            if (rune.Value == '\n') lines++;
            if (lines < 18 && part.Length < 600) continue;
            parts.Add(part.ToString());
            part.Clear();
            lines = 1;
        }
        if (part.Length > 0 || parts.Count == 0) parts.Add(part.ToString());
        return parts;
    }

    private static string Clean(string value)
    {
        // Preserve line breaks and readable text; prevent unbroken identifiers from extending beyond a PDF cell.
        var result = new StringBuilder(value.Length);
        var runLength = 0;
        foreach (var character in value.Replace("\r\n", "\n", StringComparison.Ordinal).EnumerateRunes())
        {
            if (Rune.IsControl(character) && character.Value is not ('\n' or '\t')) continue;
            if (Rune.IsWhiteSpace(character)) runLength = 0;
            else if (++runLength > 24) { result.Append('\u200B'); runLength = 1; }
            result.Append(character);
        }
        return result.ToString();
    }
}
