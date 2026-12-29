using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;

namespace NewsstandApp
{
    public static class ReportExporter
    {
        // An .xlsx file is a zip file with XML files inside. This method writes those XML files.
        public static void SaveExcel(DataTable dt, string fileName)
        {
            using (FileStream file = new FileStream(fileName, FileMode.Create))
            using (ZipArchive zip = new ZipArchive(file, ZipArchiveMode.Create))
            {
                AddFile(zip, "[Content_Types].xml",
                    "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                    "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                    "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                    "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                    "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                    "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
                    "</Types>");

                AddFile(zip, "_rels/.rels",
                    "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                    "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                    "</Relationships>");

                AddFile(zip, "xl/workbook.xml",
                    "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" " +
                    "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
                    "<sheets><sheet name=\"Report\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");

                AddFile(zip, "xl/_rels/workbook.xml.rels",
                    "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                    "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                    "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
                    "</Relationships>");

                // Cell styles: 0 = normal, 1 = header, 2 = text or whole number, 3 = price
                AddFile(zip, "xl/styles.xml",
                    "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                    "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font>" +
                    "<font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>" +
                    "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill>" +
                    "<fill><patternFill patternType=\"gray125\"/></fill>" +
                    "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFD9D9D9\"/></patternFill></fill></fills>" +
                    "<borders count=\"2\"><border><left/><right/><top/><bottom/><diagonal/></border>" +
                    "<border><left style=\"thin\"/><right style=\"thin\"/><top style=\"thin\"/><bottom style=\"thin\"/><diagonal/></border></borders>" +
                    "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                    "<cellXfs count=\"4\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
                    "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/>" +
                    "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyBorder=\"1\"/>" +
                    "<xf numFmtId=\"4\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\"/></cellXfs>" +
                    "</styleSheet>");

                AddFile(zip, "xl/worksheets/sheet1.xml", SheetXml(dt));
            }
        }

        private static string SheetXml(DataTable dt)
        {
            StringBuilder xml = new StringBuilder("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><cols>");

            // Every column is as wide as its longest text.
            for (int c = 0; c < dt.Columns.Count; c++)
            {
                int longest = dt.Columns[c].ColumnName.Length;
                foreach (DataRow row in dt.Rows)
                {
                    longest = Math.Max(longest, CellText(row[c]).Length);
                }
                xml.Append("<col min=\"" + (c + 1) + "\" max=\"" + (c + 1) + "\" width=\"" + Math.Min(longest + 4, 60) + "\" customWidth=\"1\"/>");
            }

            xml.Append("</cols><sheetData><row>");
            foreach (DataColumn col in dt.Columns)
            {
                xml.Append(TextCell(col.ColumnName, 1));
            }
            xml.Append("</row>");

            foreach (DataRow row in dt.Rows)
            {
                xml.Append("<row>");
                foreach (object value in row.ItemArray)
                {
                    // Numbers are saved as numbers, so Excel can add them up.
                    if (value is int)
                        xml.Append("<c s=\"2\"><v>" + value + "</v></c>");
                    else if (value is decimal)
                        xml.Append("<c s=\"3\"><v>" + ((decimal)value).ToString(CultureInfo.InvariantCulture) + "</v></c>");
                    else
                        xml.Append(TextCell(CellText(value), 2));
                }
                xml.Append("</row>");
            }

            xml.Append("</sheetData></worksheet>");
            return xml.ToString();
        }

        private static string TextCell(string text, int style)
        {
            return "<c s=\"" + style + "\" t=\"inlineStr\"><is><t xml:space=\"preserve\">" + SecurityElement.Escape(text) + "</t></is></c>";
        }

        private static void AddFile(ZipArchive zip, string name, string xml)
        {
            using (StreamWriter writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false)))
            {
                writer.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" + xml);
            }
        }

        private static string CellText(object value)
        {
            if (value is decimal)
                return ((decimal)value).ToString("N2");
            return value.ToString();
        }

        // The PDF is drawn like a printed page and sent to the PDF printer of Windows.
        public static void SavePdf(DataTable dt, string title, string fileName)
        {
            PrintDocument doc = new PrintDocument();
            doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            if (!doc.PrinterSettings.IsValid)
                throw new Exception("The \"Microsoft Print to PDF\" printer is not installed. Turn it on in Windows Features.");

            File.Delete(fileName);
            doc.DocumentName = title;
            doc.PrinterSettings.PrintToFile = true;
            doc.PrinterSettings.PrintFileName = fileName;
            doc.PrintController = new StandardPrintController();
            doc.DefaultPageSettings.Landscape = true;
            doc.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
            foreach (PaperSize size in doc.PrinterSettings.PaperSizes)
            {
                if (size.Kind == PaperKind.A4)
                    doc.DefaultPageSettings.PaperSize = size;
            }

            int nextRow = 0;
            int page = 0;

            using (Font titleFont = new Font("Arial", 16, FontStyle.Bold))
            using (Font headerFont = new Font("Arial", 10, FontStyle.Bold))
            using (Font font = new Font("Arial", 10))
            {
                // This event runs once for every page.
                doc.PrintPage += (sender, e) =>
                {
                    Rectangle area = e.MarginBounds;
                    float[] widths = ColumnWidths(e.Graphics, dt, headerFont, font, area.Width);
                    float y = area.Top;
                    page++;

                    if (page == 1)
                    {
                        e.Graphics.DrawString(title, titleFont, Brushes.Black, area.Left, y);
                        e.Graphics.DrawString("Date: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), font, Brushes.Black, area.Left, y + 30);
                        y += 60;
                    }

                    string[] header = new string[dt.Columns.Count];
                    for (int c = 0; c < header.Length; c++)
                    {
                        header[c] = dt.Columns[c].ColumnName;
                    }
                    y += DrawRow(e.Graphics, header, headerFont, Brushes.LightGray, widths, area.Left, y);

                    int firstRow = nextRow;
                    while (nextRow < dt.Rows.Count)
                    {
                        string[] cells = Array.ConvertAll(dt.Rows[nextRow].ItemArray, CellText);
                        float height = RowHeight(e.Graphics, cells, font, widths);

                        // If the row does not fit, it goes to the next page.
                        if (y + height > area.Bottom - 25 && nextRow > firstRow)
                            break;

                        DrawRow(e.Graphics, cells, font, Brushes.White, widths, area.Left, y);
                        y += height;
                        nextRow++;
                    }

                    e.Graphics.DrawString("Page " + page, font, Brushes.Black, area.Left, area.Bottom - 15);
                    e.HasMorePages = nextRow < dt.Rows.Count;
                };

                doc.Print();
            }
        }

        // Finds the width each column needs, then makes the table exactly as wide as the page.
        private static float[] ColumnWidths(Graphics g, DataTable dt, Font headerFont, Font font, float pageWidth)
        {
            float[] widths = new float[dt.Columns.Count];
            float total = 0;
            for (int c = 0; c < widths.Length; c++)
            {
                widths[c] = g.MeasureString(dt.Columns[c].ColumnName, headerFont).Width;
                foreach (DataRow row in dt.Rows)
                {
                    widths[c] = Math.Max(widths[c], g.MeasureString(CellText(row[c]), font).Width);
                }
                widths[c] += 10;
                total += widths[c];
            }

            // If the table is too wide, only the widest columns get narrower. Their text wraps.
            while (total > pageWidth)
            {
                int widest = 0;
                for (int c = 1; c < widths.Length; c++)
                {
                    if (widths[c] > widths[widest])
                        widest = c;
                }
                widths[widest] -= 5;
                total -= 5;
            }

            for (int c = 0; c < widths.Length; c++)
            {
                widths[c] = widths[c] * pageWidth / total;
            }
            return widths;
        }

        private static float RowHeight(Graphics g, string[] cells, Font font, float[] widths)
        {
            float height = font.GetHeight(g);
            for (int c = 0; c < cells.Length; c++)
            {
                height = Math.Max(height, g.MeasureString(cells[c], font, new SizeF(widths[c] - 6, 1000)).Height);
            }
            return height + 8;
        }

        private static float DrawRow(Graphics g, string[] cells, Font font, Brush back, float[] widths, float x, float y)
        {
            float height = RowHeight(g, cells, font, widths);
            for (int c = 0; c < cells.Length; c++)
            {
                g.FillRectangle(back, x, y, widths[c], height);
                g.DrawRectangle(Pens.Black, x, y, widths[c], height);
                g.DrawString(cells[c], font, Brushes.Black, new RectangleF(x + 3, y + 4, widths[c] - 6, height - 4));
                x += widths[c];
            }
            return height;
        }
    }
}
