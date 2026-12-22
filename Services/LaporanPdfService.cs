using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using AplikasiPenjualan.Models;

namespace AplikasiPenjualan.Services
{
    public sealed class LaporanPdfService
    {
        private static readonly CultureInfo IdCulture = CultureInfo.GetCultureInfo("id-ID");

        public void Export(List<Penjualan> transaksi, DateTime tanggalAwal,
            DateTime tanggalAkhir, string metodePembayaran, string status, string filePath)
        {
            ArgumentNullException.ThrowIfNull(transaksi);
            if (tanggalAkhir.Date < tanggalAwal.Date)
                throw new ArgumentException("Tanggal akhir tidak boleh lebih awal dari tanggal awal.");

            using PdfDocument document = new();
            document.Info.Title = "Laporan Penjualan PT Sayap Mas Utama";
            document.Info.Author = "Aplikasi Penjualan";

            const double left = 32, right = 32, top = 30, bottom = 30;
            const double rowHeight = 22;
            double[] widths = { 28, 76, 88, 95, 57, 55, 80, 90 };
            string[] headers = { "No", "Tanggal", "No. Transaksi", "Pelanggan", "Metode", "Status", "Subtotal", "Total" };
            double tableWidth = widths.Sum();
            XFont titleFont = new("Arial", 15, XFontStyleEx.Bold);
            XFont subFont = new("Arial", 8, XFontStyleEx.Regular);
            XFont headerFont = new("Arial", 8, XFontStyleEx.Bold);
            XFont bodyFont = new("Arial", 7.5, XFontStyleEx.Regular);
            XFont boldFont = new("Arial", 8, XFontStyleEx.Bold);

            int pageNumber = 0;
            XGraphics? gfx = null;
            PdfPage? page = null;
            double y = 0;
            double pageWidth = 0;

            void StartPage()
            {
                page = document.AddPage();
                page.Orientation = PdfSharp.PageOrientation.Landscape;
                page.Size = PdfSharp.PageSize.A4;
                pageNumber++;
                pageWidth = page.Width.Point;
                gfx = XGraphics.FromPdfPage(page);
                y = top;
                gfx.DrawString("PT SAYAP MAS UTAMA", titleFont, XBrushes.Navy,
                    new XRect(left, y, pageWidth - left - right, 22), XStringFormats.TopLeft);
                y += 23;
                gfx.DrawString("LAPORAN PENJUALAN", new XFont("Arial", 11, XFontStyleEx.Bold), XBrushes.Black,
                    new XRect(left, y, pageWidth - left - right, 17), XStringFormats.TopLeft);
                y += 18;
                string periode = $"Periode: {tanggalAwal:dd/MM/yyyy} s/d {tanggalAkhir:dd/MM/yyyy}    |    Metode: {metodePembayaran}    |    Status: {status}";
                gfx.DrawString(periode, subFont, XBrushes.DimGray,
                    new XRect(left, y, pageWidth - left - right, 14), XStringFormats.TopLeft);
                y += 22;
                DrawTableHeader();
            }

            void DrawTableHeader()
            {
                if (gfx is null) return;
                double x = left;
                gfx.DrawRectangle(XBrushes.LightSteelBlue, left, y, tableWidth, rowHeight);
                for (int i = 0; i < headers.Length; i++)
                {
                    gfx.DrawString(headers[i], headerFont, XBrushes.Navy,
                        new XRect(x + 3, y + 5, widths[i] - 6, rowHeight - 5), XStringFormats.TopLeft);
                    x += widths[i];
                }
                y += rowHeight;
            }

            StartPage();
            int nomor = 0;
            foreach (Penjualan item in transaksi.OrderBy(x => x.Tanggal).ThenBy(x => x.Id))
            {
                if (gfx is null || page is null) break;
                if (y + rowHeight > page.Height.Point - bottom - 28)
                {
                    gfx.DrawString($"Halaman {pageNumber}", subFont, XBrushes.Gray,
                        new XRect(left, page.Height.Point - bottom, tableWidth, 12), XStringFormats.TopLeft);
                    gfx.Dispose();
                    StartPage();
                }

                nomor++;
                string[] values =
                {
                    nomor.ToString(), item.Tanggal.ToString("dd/MM/yyyy"),
                    item.NoTransaksi, item.NamaPelanggan,
                    item.MetodePembayaran, item.Status,
                    item.Subtotal.ToString("C0", IdCulture),
                    item.GrandTotal.ToString("C0", IdCulture)
                };
                double x = left;
                if (nomor % 2 == 0)
                    gfx.DrawRectangle(XBrushes.AliceBlue, left, y, tableWidth, rowHeight);
                for (int i = 0; i < values.Length; i++)
                {
                    string value = FitText(values[i], i == 3 ? 18 : 22);
                    XStringFormat format = i >= 6 ? XStringFormats.TopRight : XStringFormats.TopLeft;
                    gfx.DrawString(value, bodyFont, XBrushes.Black,
                        new XRect(x + 3, y + 5, widths[i] - 6, rowHeight - 5), format);
                    x += widths[i];
                }
                gfx.DrawLine(XPens.Gainsboro, left, y + rowHeight, left + tableWidth, y + rowHeight);
                y += rowHeight;
            }

            if (gfx is not null && page is not null)
            {
                y += 12;
                if (y + 55 > page.Height.Point - bottom)
                {
                    gfx.DrawString($"Halaman {pageNumber}", subFont, XBrushes.Gray,
                        new XRect(left, page.Height.Point - bottom, tableWidth, 12), XStringFormats.TopLeft);
                    gfx.Dispose();
                    StartPage();
                }
                decimal total = transaksi.Sum(x => x.GrandTotal);
                decimal subtotal = transaksi.Sum(x => x.Subtotal);
                gfx.DrawLine(XPens.Navy, left, y, left + tableWidth, y);
                y += 8;
                gfx.DrawString($"Jumlah transaksi: {transaksi.Count:N0}", boldFont, XBrushes.Navy,
                    new XRect(left, y, 220, 15), XStringFormats.TopLeft);
                gfx.DrawString($"Total subtotal: {subtotal.ToString("C0", IdCulture)}", boldFont, XBrushes.Black,
                    new XRect(left + 240, y, 220, 15), XStringFormats.TopLeft);
                gfx.DrawString($"TOTAL PENJUALAN: {total.ToString("C0", IdCulture)}", new XFont("Arial", 10, XFontStyleEx.Bold), XBrushes.DarkBlue,
                    new XRect(left + 500, y - 2, 270, 18), XStringFormats.TopLeft);
                gfx.DrawString("Dokumen laporan internal - bukan Faktur Pajak DJP.", subFont, XBrushes.Gray,
                    new XRect(left, page.Height.Point - bottom, tableWidth, 12), XStringFormats.TopLeft);
                gfx.Dispose();
            }
            document.Save(filePath);
        }

        private static string FitText(string value, int maxLength)
        {
            string clean = (value ?? string.Empty).Replace("\r", " ").Replace("\n", " ");
            return clean.Length <= maxLength ? clean : clean[..(maxLength - 1)] + "…";
        }
    }
}
