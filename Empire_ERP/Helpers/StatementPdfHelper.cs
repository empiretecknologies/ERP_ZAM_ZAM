using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;

namespace Empire_ERP.Helpers
{
    public class StatementPdfDocument
    {
        public string CompanyName { get; set; }
        public string PeriodText { get; set; }
        public string Title { get; set; }
        public List<StatementPdfMeta> Meta { get; set; } = new List<StatementPdfMeta>();
        public List<StatementPdfCard> Cards { get; set; } = new List<StatementPdfCard>();
        public string AmountHeading { get; set; } = "AMOUNT (PKR)";
        public List<StatementPdfRow> Rows { get; set; } = new List<StatementPdfRow>();
    }

    public class StatementPdfMeta
    {
        public string Label { get; set; }
        public string Value { get; set; }
    }

    public class StatementPdfCard
    {
        public string Label { get; set; }
        public string LabelTrail { get; set; }
        public bool LabelTrailInRed { get; set; }
        public string Value { get; set; }
        public bool ValueInRed { get; set; }
        public bool Highlight { get; set; }
    }

    public class StatementPdfRow
    {
        public string Text { get; set; }
        public string Amount { get; set; }
        public bool AmountInRed { get; set; }
        public bool Indent { get; set; }
        public bool Bold { get; set; }
        public bool Muted { get; set; }
        public bool Shade { get; set; }
        public bool Highlight { get; set; }
        public bool TopBorder { get; set; }
        public bool Spacer { get; set; }
        public bool HideAmount { get; set; }
    }

    public class ProfitLossLine
    {
        public string Type { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
    }

    public static class StatementPdfHelper
    {
        static readonly BaseColor ReportName = new BaseColor(5, 90, 135);
        static readonly BaseColor NegativeRed = new BaseColor(255, 0, 0);
        static readonly BaseColor ThemeBlue = new BaseColor(5, 90, 135);
        static readonly BaseColor LightBlue = new BaseColor(214, 232, 242);
        static readonly BaseColor BlueBorder = new BaseColor(143, 184, 208);
        static readonly BaseColor Muted = new BaseColor(107, 114, 128);
        static readonly BaseColor HeaderBg = new BaseColor(214, 232, 242);
        static readonly BaseColor Shade = new BaseColor(248, 250, 252);
        static readonly BaseColor CardBorder = new BaseColor(226, 232, 240);
        static readonly BaseColor Line = new BaseColor(17, 24, 39);

        public static byte[] Build(StatementPdfDocument model)
        {
            using (var stream = new MemoryStream())
            {
                var document = new Document(PageSize.A4, 36f, 36f, 36f, 36f);
                var writer = PdfWriter.GetInstance(document, stream);
                writer.CloseStream = false;
                document.Open();

                var regular = LoadFont("times.ttf", BaseFont.TIMES_ROMAN);
                var bold = LoadFont("timesbd.ttf", BaseFont.TIMES_BOLD);

                document.Add(BuildHeader(model, regular, bold));
                document.Add(new Paragraph(model.Title ?? "", MakeFont(bold, 12, ReportName)) { SpacingBefore = 14f, SpacingAfter = 1f });
                if (!string.IsNullOrWhiteSpace(model.PeriodText))
                {
                    document.Add(new Paragraph(model.PeriodText, MakeFont(regular, 10, BaseColor.BLACK)) { SpacingAfter = 4f });
                }
                document.Add(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(1.2f, 100f, Line, Element.ALIGN_CENTER, -1f)));

                if (model.Cards != null && model.Cards.Count > 0)
                {
                    document.Add(BuildCards(model.Cards, bold));
                }

                document.Add(BuildRows(model, regular, bold));
                document.Close();
                return stream.ToArray();
            }
        }

        public static byte[] BuildProfitAndLoss(string companyName, DateTime? fromDate, DateTime? toDate, IEnumerable<ProfitLossLine> lines)
        {
            var source = lines?.ToList() ?? new List<ProfitLossLine>();
            decimal AmountOf(string type)
            {
                var row = source.FirstOrDefault(x => string.Equals(x.Type, type, StringComparison.OrdinalIgnoreCase));
                return row == null ? 0 : row.Amount;
            }

            var sales = AmountOf("SALES");
            var purchase = AmountOf("PURCHASE");
            var gross = AmountOf("GP");
            var totalExpense = AmountOf("TE");
            var profit = AmountOf("PROFIT");
            var profitPer = AmountOf("PRO_PER");
            var expenses = source.Where(x => string.Equals(x.Type, "EXPENSE", StringComparison.OrdinalIgnoreCase)).ToList();

            var document = new StatementPdfDocument
            {
                CompanyName = companyName ?? "",
                PeriodText = FormatSelectedDates(fromDate, toDate),
                Title = "PROFIT & LOSS SUMMARY",
                AmountHeading = "AMOUNT (PKR)",
                Meta = new List<StatementPdfMeta>
                {
                    new StatementPdfMeta { Label = "Print Date:", Value = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) },
                    new StatementPdfMeta { Label = "Print Time:", Value = DateTime.Now.ToString("hh:mm tt", CultureInfo.InvariantCulture) }
                },
                Cards = new List<StatementPdfCard>
                {
                    new StatementPdfCard { Label = "TOTAL REVENUE", Value = FormatAmount(sales, false), ValueInRed = sales < 0 },
                    new StatementPdfCard { Label = "GROSS MARGIN", Value = FormatAmount(gross, false), ValueInRed = gross < 0 },
                    new StatementPdfCard
                    {
                        Label = "NET PROFIT ",
                        LabelTrail = profitPer < 0 ? FormatPercent(profitPer) : "(" + FormatPercent(profitPer) + ")",
                        LabelTrailInRed = profitPer < 0,
                        Value = FormatAmount(profit, false),
                        ValueInRed = profit < 0,
                        Highlight = true
                    }
                },
                Rows = new List<StatementPdfRow>
                {
                    new StatementPdfRow { Text = "Total Sales", Amount = FormatAmount(sales, false), AmountInRed = sales < 0 },
                    new StatementPdfRow { Text = "Less: Total Purchase", Amount = FormatAmount(purchase, true), AmountInRed = true, Indent = true, Muted = true },
                    new StatementPdfRow { Text = "GROSS PROFIT", Amount = FormatAmount(gross, false), AmountInRed = gross < 0, Bold = true, Shade = true },
                    new StatementPdfRow { Spacer = true },
                    new StatementPdfRow { Text = "Operating Expenses", Bold = true, Shade = true, HideAmount = true }
                }
            };

            foreach (var expense in expenses)
            {
                document.Rows.Add(new StatementPdfRow
                {
                    Text = FormatExpenseLabel(expense.Description),
                    Amount = FormatAmount(expense.Amount, true),
                    AmountInRed = true,
                    Indent = true,
                    Muted = true
                });
            }

            document.Rows.Add(new StatementPdfRow { Text = "Total Expenses", Amount = FormatAmount(totalExpense, true), AmountInRed = true, Bold = true, Shade = true });
            document.Rows.Add(new StatementPdfRow { Spacer = true });
            document.Rows.Add(new StatementPdfRow { Text = "NET PROFIT", Amount = FormatAmount(profit, false), AmountInRed = profit < 0, Bold = true, Highlight = true, TopBorder = true });
            document.Rows.Add(new StatementPdfRow { Text = "NET PROFIT %", Amount = FormatPercent(profitPer), AmountInRed = profitPer < 0, Bold = true, Highlight = true });

            return Build(document);
        }

        public static string FormatAmount(decimal value, bool brackets)
        {
            var formatted = Math.Abs(value).ToString("#,##0.00", CultureInfo.InvariantCulture);
            return brackets || value < 0 ? "(" + formatted + ")" : formatted;
        }

        public static string FormatPercent(decimal value)
        {
            var formatted = Math.Abs(value).ToString("0.00", CultureInfo.InvariantCulture) + "%";
            return value < 0 ? "(" + formatted + ")" : formatted;
        }

        static string FormatSelectedDates(DateTime? fromDate, DateTime? toDate)
        {
            string text(DateTime? date)
            {
                return date.HasValue ? date.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : "";
            }

            var from = text(fromDate);
            var to = text(toDate);
            if (from == "" && to == "")
            {
                return "";
            }
            if (from == "")
            {
                return to;
            }
            if (to == "")
            {
                return from;
            }

            return from + " - " + to;
        }

        static string FormatExpenseLabel(string description)
        {
            var key = (description ?? "").Trim().ToUpperInvariant();
            if (key == "MAZDURI")
            {
                return "Less: Mazduri / Labour";
            }
            if (key == "SHOP EXPENSE" || key == "SHOP EXPENSES")
            {
                return "Less: Shop Expenses";
            }
            if (string.IsNullOrWhiteSpace(description))
            {
                return "Less:";
            }

            var text = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(description.Trim().ToLowerInvariant());
            return "Less: " + text;
        }

        static PdfPTable BuildHeader(StatementPdfDocument model, BaseFont regular, BaseFont bold)
        {
            var table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 62f, 38f });

            var name = new Paragraph();
            name.Add(new Chunk(model.CompanyName ?? "", MakeFont(bold, 16, BaseColor.BLACK)));
            table.AddCell(new PdfPCell(name)
            {
                Border = Rectangle.NO_BORDER,
                VerticalAlignment = Element.ALIGN_TOP,
                Padding = 0
            });

            var meta = new PdfPTable(1);
            meta.WidthPercentage = 100;
            if (model.Meta != null)
            {
                foreach (var item in model.Meta)
                {
                    var line = new Phrase();
                    line.Add(new Chunk((item.Label ?? "") + " ", MakeFont(bold, 9, BaseColor.BLACK)));
                    line.Add(new Chunk(item.Value ?? "", MakeFont(regular, 9, BaseColor.BLACK)));
                    meta.AddCell(new PdfPCell(line)
                    {
                        Border = Rectangle.NO_BORDER,
                        HorizontalAlignment = Element.ALIGN_RIGHT,
                        Padding = 1f
                    });
                }
            }

            table.AddCell(new PdfPCell(meta) { Border = Rectangle.NO_BORDER, Padding = 0 });
            return table;
        }

        static PdfPTable BuildCards(List<StatementPdfCard> cards, BaseFont bold)
        {
            var widths = new List<float>();
            for (int i = 0; i < cards.Count; i++)
            {
                if (i > 0)
                {
                    widths.Add(2.2f);
                }
                widths.Add(31f);
            }

            var table = new PdfPTable(widths.Count);
            table.WidthPercentage = 100;
            table.SetWidths(widths.ToArray());
            table.SpacingBefore = 16f;
            table.SpacingAfter = 16f;

            for (int i = 0; i < cards.Count; i++)
            {
                if (i > 0)
                {
                    table.AddCell(new PdfPCell(new Phrase("")) { Border = Rectangle.NO_BORDER });
                }

                var card = cards[i];
                var inner = new PdfPTable(1);
                inner.WidthPercentage = 100;
                var labelColor = card.Highlight ? ThemeBlue : Muted;
                var label = new Phrase();
                label.Add(new Chunk(card.Label ?? "", MakeFont(bold, 7.5f, labelColor)));
                if (!string.IsNullOrEmpty(card.LabelTrail))
                {
                    label.Add(new Chunk(card.LabelTrail, MakeFont(bold, 7.5f, card.LabelTrailInRed ? NegativeRed : labelColor)));
                }
                inner.AddCell(new PdfPCell(label)
                {
                    Border = Rectangle.NO_BORDER,
                    PaddingBottom = 6f
                });
                var valueColor = card.ValueInRed ? NegativeRed : (card.Highlight ? ThemeBlue : BaseColor.BLACK);
                inner.AddCell(new PdfPCell(new Phrase(card.Value ?? "", MakeFont(bold, 13, valueColor)))
                {
                    Border = Rectangle.NO_BORDER
                });

                table.AddCell(new PdfPCell(inner)
                {
                    Border = Rectangle.NO_BORDER,
                    PaddingTop = 10f,
                    PaddingBottom = 10f,
                    PaddingLeft = 10f,
                    PaddingRight = 8f,
                    MinimumHeight = 58f,
                    CellEvent = new RoundedBorderEvent(card.Highlight ? BlueBorder : CardBorder, card.Highlight ? LightBlue : BaseColor.WHITE, 6f)
                });
            }

            return table;
        }

        static PdfPTable BuildRows(StatementPdfDocument model, BaseFont regular, BaseFont bold)
        {
            var table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 72f, 28f });
            table.HeaderRows = 1;
            table.SplitLate = false;

            table.AddCell(HeaderCell("DESCRIPTION", bold, Element.ALIGN_LEFT));
            table.AddCell(HeaderCell(model.AmountHeading ?? "AMOUNT", bold, Element.ALIGN_RIGHT));

            if (model.Rows == null)
            {
                return table;
            }

            foreach (var row in model.Rows)
            {
                if (row.Spacer)
                {
                    var gap = new PdfPCell(new Phrase(" ")) { Border = Rectangle.NO_BORDER, Colspan = 2, FixedHeight = 12f };
                    table.AddCell(gap);
                    continue;
                }

                var color = row.Highlight ? ThemeBlue : (row.Muted ? Muted : BaseColor.BLACK);
                var font = MakeFont(row.Bold ? bold : regular, 9, color);
                var background = row.Highlight ? LightBlue : (row.Shade ? Shade : BaseColor.WHITE);

                var text = new PdfPCell(new Phrase(row.Text ?? "", font))
                {
                    Border = Rectangle.NO_BORDER,
                    BackgroundColor = background,
                    PaddingTop = 7f,
                    PaddingBottom = 7f,
                    PaddingLeft = row.Indent ? 18f : 8f,
                    VerticalAlignment = Element.ALIGN_MIDDLE
                };
                var amountFont = row.AmountInRed ? MakeFont(row.Bold ? bold : regular, 9, NegativeRed) : font;
                var amount = new PdfPCell(new Phrase(row.HideAmount ? "" : (row.Amount ?? ""), amountFont))
                {
                    Border = Rectangle.NO_BORDER,
                    BackgroundColor = background,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    PaddingTop = 7f,
                    PaddingBottom = 7f,
                    PaddingRight = 8f,
                    VerticalAlignment = Element.ALIGN_MIDDLE
                };

                if (row.TopBorder)
                {
                    text.Border = Rectangle.TOP_BORDER;
                    amount.Border = Rectangle.TOP_BORDER;
                    text.BorderColorTop = Line;
                    amount.BorderColorTop = Line;
                    text.BorderWidthTop = 1.2f;
                    amount.BorderWidthTop = 1.2f;
                }

                table.AddCell(text);
                table.AddCell(amount);
            }

            return table;
        }

        static PdfPCell HeaderCell(string text, BaseFont bold, int align)
        {
            return new PdfPCell(new Phrase(text, MakeFont(bold, 8, new BaseColor(71, 85, 105))))
            {
                BackgroundColor = HeaderBg,
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = align,
                PaddingTop = 8f,
                PaddingBottom = 8f,
                PaddingLeft = 8f,
                PaddingRight = 8f
            };
        }

        static Font MakeFont(BaseFont baseFont, float size, BaseColor color)
        {
            return new Font(baseFont, size, Font.NORMAL, color);
        }

        static BaseFont LoadFont(string fileName, string fallback)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), fileName);
            if (File.Exists(path))
            {
                return BaseFont.CreateFont(path, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            }

            return BaseFont.CreateFont(fallback, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        }

        class RoundedBorderEvent : IPdfPCellEvent
        {
            readonly BaseColor _border;
            readonly BaseColor _fill;
            readonly float _radius;

            public RoundedBorderEvent(BaseColor border, BaseColor fill, float radius)
            {
                _border = border;
                _fill = fill;
                _radius = radius;
            }

            public void CellLayout(PdfPCell cell, Rectangle rect, PdfContentByte[] canvases)
            {
                var canvas = canvases[PdfPTable.BACKGROUNDCANVAS];
                canvas.SaveState();
                canvas.SetColorFill(_fill);
                canvas.SetColorStroke(_border);
                canvas.SetLineWidth(0.8f);
                canvas.RoundRectangle(rect.Left + 1f, rect.Bottom + 1f, rect.Width - 2f, rect.Height - 2f, _radius);
                canvas.FillStroke();
                canvas.RestoreState();
            }
        }
    }
}
