using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml;

namespace RentHouseMVC.Helpers
{
    /// <summary>
    /// Tạo file Excel (.xlsx) đơn giản gồm 1 trang tính, dòng đầu là tiêu đề (in đậm, cố định khi cuộn).
    /// Tự viết bằng ZipArchive + XmlWriter có sẵn trong .NET Framework, không cần cài thêm thư viện.
    /// Dùng .xlsx thay cho .csv để Excel mở đúng tiếng Việt và đúng cột trên mọi cài đặt vùng (dấu phẩy / chấm phẩy).
    /// </summary>
    public static class ExcelExporter
    {
        public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        private const string MainNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private const string RelNs = "http://schemas.openxmlformats.org/package/2006/relationships";
        private const string DocRelNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        /// <param name="sheetName">Tên trang tính (tối đa 31 ký tự)</param>
        /// <param name="headers">Tiêu đề các cột</param>
        /// <param name="widths">Độ rộng từng cột (đơn vị ký tự)</param>
        /// <param name="rows">Dữ liệu: string, số (int, decimal, double) hoặc null</param>
        public static byte[] Build(string sheetName, IList<string> headers, IList<double> widths, IEnumerable<object[]> rows)
        {
            using (var stream = new MemoryStream())
            {
                using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, true))
                {
                    AddEntry(zip, "[Content_Types].xml",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                        "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                        "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                        "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                        "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                        "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
                        "</Types>");

                    AddEntry(zip, "_rels/.rels",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<Relationships xmlns=\"" + RelNs + "\">" +
                        "<Relationship Id=\"rId1\" Type=\"" + DocRelNs + "/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                        "</Relationships>");

                    AddEntry(zip, "xl/_rels/workbook.xml.rels",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<Relationships xmlns=\"" + RelNs + "\">" +
                        "<Relationship Id=\"rId1\" Type=\"" + DocRelNs + "/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                        "<Relationship Id=\"rId2\" Type=\"" + DocRelNs + "/styles\" Target=\"styles.xml\"/>" +
                        "</Relationships>");

                    // Kiểu: 0 = thường, 1 = chữ đậm (dòng tiêu đề)
                    AddEntry(zip, "xl/styles.xml",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<styleSheet xmlns=\"" + MainNs + "\">" +
                        "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>" +
                        "<fills count=\"2\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill></fills>" +
                        "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>" +
                        "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                        "<cellXfs count=\"2\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
                        "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/></cellXfs>" +
                        "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>" +
                        "</styleSheet>");

                    AddEntry(zip, "xl/workbook.xml", WriteXml(w =>
                    {
                        w.WriteStartElement("workbook", MainNs);
                        w.WriteAttributeString("xmlns", "r", null, DocRelNs);
                        w.WriteStartElement("sheets", MainNs);
                        w.WriteStartElement("sheet", MainNs);
                        w.WriteAttributeString("name", SafeSheetName(sheetName));
                        w.WriteAttributeString("sheetId", "1");
                        w.WriteAttributeString("id", DocRelNs, "rId1");
                        w.WriteEndElement();
                        w.WriteEndElement();
                        w.WriteEndElement();
                    }));

                    AddEntry(zip, "xl/worksheets/sheet1.xml", WriteXml(w => WriteSheet(w, headers, widths, rows)));
                }
                return stream.ToArray();
            }
        }

        private static void WriteSheet(XmlWriter w, IList<string> headers, IList<double> widths, IEnumerable<object[]> rows)
        {
            w.WriteStartElement("worksheet", MainNs);

            // Cố định dòng tiêu đề khi cuộn
            w.WriteStartElement("sheetViews", MainNs);
            w.WriteStartElement("sheetView", MainNs);
            w.WriteAttributeString("workbookViewId", "0");
            w.WriteStartElement("pane", MainNs);
            w.WriteAttributeString("ySplit", "1");
            w.WriteAttributeString("topLeftCell", "A2");
            w.WriteAttributeString("activePane", "bottomLeft");
            w.WriteAttributeString("state", "frozen");
            w.WriteEndElement();
            w.WriteEndElement();
            w.WriteEndElement();

            if (widths != null && widths.Count > 0)
            {
                w.WriteStartElement("cols", MainNs);
                for (int i = 0; i < widths.Count; i++)
                {
                    w.WriteStartElement("col", MainNs);
                    w.WriteAttributeString("min", (i + 1).ToString(CultureInfo.InvariantCulture));
                    w.WriteAttributeString("max", (i + 1).ToString(CultureInfo.InvariantCulture));
                    w.WriteAttributeString("width", widths[i].ToString(CultureInfo.InvariantCulture));
                    w.WriteAttributeString("customWidth", "1");
                    w.WriteEndElement();
                }
                w.WriteEndElement();
            }

            w.WriteStartElement("sheetData", MainNs);
            int rowNumber = 1;
            WriteRow(w, rowNumber, new List<object>(headers).ToArray(), true);
            foreach (object[] row in rows)
            {
                rowNumber++;
                WriteRow(w, rowNumber, row, false);
            }
            w.WriteEndElement(); // sheetData

            w.WriteEndElement(); // worksheet
        }

        private static void WriteRow(XmlWriter w, int rowNumber, object[] values, bool header)
        {
            string r = rowNumber.ToString(CultureInfo.InvariantCulture);
            w.WriteStartElement("row", MainNs);
            w.WriteAttributeString("r", r);
            for (int i = 0; i < values.Length; i++)
            {
                object value = values[i];
                if (value == null)
                {
                    continue;
                }

                w.WriteStartElement("c", MainNs);
                w.WriteAttributeString("r", ColumnName(i) + r);
                if (header)
                {
                    w.WriteAttributeString("s", "1");
                }

                if (value is int || value is long || value is decimal || value is double || value is float)
                {
                    w.WriteElementString("v", MainNs, Convert.ToString(value, CultureInfo.InvariantCulture));
                }
                else
                {
                    // Chuỗi ghi trực tiếp (inlineStr): Excel không coi là công thức nên an toàn với dữ liệu khách nhập
                    w.WriteAttributeString("t", "inlineStr");
                    w.WriteStartElement("is", MainNs);
                    w.WriteStartElement("t", MainNs);
                    w.WriteAttributeString("xml", "space", null, "preserve");
                    w.WriteString(CleanText(Convert.ToString(value, CultureInfo.InvariantCulture)));
                    w.WriteEndElement();
                    w.WriteEndElement();
                }
                w.WriteEndElement(); // c
            }
            w.WriteEndElement(); // row
        }

        // 0 => A, 25 => Z, 26 => AA
        private static string ColumnName(int index)
        {
            string name = string.Empty;
            index++;
            while (index > 0)
            {
                int remainder = (index - 1) % 26;
                name = (char)('A' + remainder) + name;
                index = (index - 1) / 26;
            }
            return name;
        }

        // Bỏ ký tự điều khiển không hợp lệ trong XML (giữ lại tab và xuống dòng)
        private static string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            var sb = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                if (c == '\t' || c == '\n' || c == '\r' || c >= ' ')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private static string SafeSheetName(string name)
        {
            string result = string.IsNullOrWhiteSpace(name) ? "Sheet1" : name;
            foreach (char c in new[] { ':', '\\', '/', '?', '*', '[', ']' })
            {
                result = result.Replace(c, ' ');
            }
            return result.Length > 31 ? result.Substring(0, 31) : result;
        }

        private static string WriteXml(Action<XmlWriter> write)
        {
            var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(false), OmitXmlDeclaration = false };
            using (var stream = new MemoryStream())
            {
                using (XmlWriter writer = XmlWriter.Create(stream, settings))
                {
                    writer.WriteStartDocument(true);
                    write(writer);
                    writer.WriteEndDocument();
                }
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        private static void AddEntry(ZipArchive zip, string path, string content)
        {
            ZipArchiveEntry entry = zip.CreateEntry(path, CompressionLevel.Optimal);
            using (var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false)))
            {
                writer.Write(content);
            }
        }
    }
}
