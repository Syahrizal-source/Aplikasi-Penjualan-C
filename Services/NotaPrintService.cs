using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using AplikasiPenjualan.Models;

namespace AplikasiPenjualan.Services
{
    public enum FormatNota
    {
        A4,
        Thermal80mm,
        Thermal58mm
    }

    public sealed class NotaPrintService
    {
        private static readonly Font JudulFont =
            new Font("Arial", 15F, FontStyle.Bold);

        private static readonly Font SubjudulFont =
            new Font("Arial", 10F, FontStyle.Bold);

        private static readonly Font NormalFont =
            new Font("Arial", 9F);

        private static readonly Font TebalFont =
            new Font("Arial", 9F, FontStyle.Bold);

        private static readonly Font KecilFont =
            new Font("Arial", 8F);

        // ==========================================
        // VALIDASI
        // ==========================================

        private static void Validasi(
            Penjualan transaksi,
            ProfilPerusahaan profil)
        {
            ArgumentNullException.ThrowIfNull(transaksi);
            ArgumentNullException.ThrowIfNull(profil);

            if (string.IsNullOrWhiteSpace(
                transaksi.NoTransaksi))
            {
                throw new InvalidOperationException(
                    "Nomor transaksi tidak valid.");
            }

            if (string.IsNullOrWhiteSpace(
                profil.NamaPerusahaan))
            {
                throw new InvalidOperationException(
                    "Nama perusahaan belum diisi.");
            }

            if (transaksi.Detail == null ||
                transaksi.Detail.Count == 0)
            {
                throw new InvalidOperationException(
                    "Transaksi tidak memiliki rincian barang.");
            }
        }

        // ==========================================
        // MEMBUAT DOKUMEN
        // ==========================================

        private PrintDocument BuatDokumen(
            Penjualan transaksi,
            ProfilPerusahaan profil,
            FormatNota format,
            bool landscape)
        {
            PrintDocument document = new PrintDocument();

            document.DocumentName =
                "Nota " + transaksi.NoTransaksi;

            document.OriginAtMargins = true;

            if (format == FormatNota.A4)
            {
                document.DefaultPageSettings.PaperSize =
                    new PaperSize("A4", 827, 1169);

                document.DefaultPageSettings.Landscape =
                    landscape;

                document.DefaultPageSettings.Margins =
                    new Margins(40, 40, 40, 40);
            }
            else
            {
                int lebar =
                    format == FormatNota.Thermal80mm
                    ? 315
                    : 228;

                int tinggi =
                    700 + (transaksi.Detail.Count * 100);

                document.DefaultPageSettings.PaperSize =
                    new PaperSize(
                        format == FormatNota.Thermal80mm
                            ? "Thermal 80mm"
                            : "Thermal 58mm",
                        lebar,
                        tinggi);

                document.DefaultPageSettings.Landscape = false;

                document.DefaultPageSettings.Margins =
                    new Margins(5, 5, 8, 8);
            }

            int indeksDetail = 0;

            document.PrintPage += (_, e) =>
            {
                if (e.Graphics == null)
                {
                    e.HasMorePages = false;
                    return;
                }

                if (format == FormatNota.A4)
                {
                    CetakA4(
                        e.Graphics,
                        e.MarginBounds,
                        transaksi,
                        profil,
                        ref indeksDetail,
                        out bool halamanBerikutnya);

                    e.HasMorePages = halamanBerikutnya;
                }
                else
                {
                    CetakThermal(
                        e.Graphics,
                        e.MarginBounds,
                        transaksi,
                        format);

                    e.HasMorePages = false;
                }
            };

            return document;
        }

        // ==========================================
        // PRATINJAU NOTA
        // ==========================================

        public void Pratinjau(
            Penjualan transaksi,
            ProfilPerusahaan profil,
            FormatNota format,
            IWin32Window? owner = null,
            bool landscape = false)
        {
            Validasi(transaksi, profil);

            using PrintDocument document =
                BuatDokumen(
                    transaksi,
                    profil,
                    format,
                    landscape);

            using PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = document,
                Width = 1100,
                Height = 800,
                StartPosition = FormStartPosition.CenterScreen
            };

            if (owner == null)
            {
                preview.ShowDialog();
            }
            else
            {
                preview.ShowDialog(owner);
            }
        }

        // ==========================================
        // CETAK NOTA
        // ==========================================

        public void Cetak(
            Penjualan transaksi,
            ProfilPerusahaan profil,
            FormatNota format,
            IWin32Window? owner = null,
            bool landscape = false)
        {
            Validasi(transaksi, profil);

            using PrintDocument document =
                BuatDokumen(
                    transaksi,
                    profil,
                    format,
                    landscape);

            using PrintDialog dialog = new PrintDialog
            {
                Document = document,
                AllowSomePages = false,
                AllowSelection = false,
                UseEXDialog = true
            };

            DialogResult hasil = owner == null
                ? dialog.ShowDialog()
                : dialog.ShowDialog(owner);

            if (hasil == DialogResult.OK)
            {
                document.Print();
            }
        }

        // ==========================================
        // FORMAT INVOICE A4
        // ==========================================

        private void CetakA4(
            Graphics graphics,
            Rectangle area,
            Penjualan transaksi,
            ProfilPerusahaan profil,
            ref int indeksDetail,
            out bool halamanBerikutnya)
        {
            int x = area.Left;
            int y = area.Top;
            int lebar = area.Width;

            int tinggiBaris = 25;

            halamanBerikutnya = false;

            using Pen garis = new Pen(Color.Black, 1);

            using StringFormat tengah = new StringFormat
            {
                Alignment = StringAlignment.Center
            };

            // IDENTITAS PERUSAHAAN

            graphics.DrawString(
                profil.NamaPerusahaan,
                JudulFont,
                Brushes.Black,
                new RectangleF(x, y, lebar, 30),
                tengah);

            y += 35;

            graphics.DrawString(
                profil.Alamat,
                KecilFont,
                Brushes.Black,
                new RectangleF(x, y, lebar, 35),
                tengah);

            y += 38;

            graphics.DrawString(
                $"Telp: {profil.NomorTelepon} | Email: {profil.Email}",
                KecilFont,
                Brushes.Black,
                new RectangleF(x, y, lebar, 20),
                tengah);

            y += 23;

            graphics.DrawString(
                $"Website: {profil.Website} | NPWP: {profil.NPWP}",
                KecilFont,
                Brushes.Black,
                new RectangleF(x, y, lebar, 20),
                tengah);

            y += 30;

            graphics.DrawLine(
                garis,
                x,
                y,
                x + lebar,
                y);

            y += 15;

            // INFORMASI INVOICE

            graphics.DrawString(
                "INVOICE PENJUALAN",
                JudulFont,
                Brushes.Black,
                x,
                y);

            y += 35;

            graphics.DrawString(
                $"Nomor Invoice : {transaksi.NoTransaksi}",
                NormalFont,
                Brushes.Black,
                x,
                y);

            y += 22;

            graphics.DrawString(
                $"Tanggal : {transaksi.Tanggal:dd/MM/yyyy HH:mm}",
                NormalFont,
                Brushes.Black,
                x,
                y);

            y += 22;

            graphics.DrawString(
                $"Pelanggan : {transaksi.NamaPelanggan}",
                NormalFont,
                Brushes.Black,
                x,
                y);

            y += 30;

            // TABEL BARANG

            int[] kolom =
            {
                x,
                x + (int)(lebar * 0.07),
                x + (int)(lebar * 0.55),
                x + (int)(lebar * 0.67),
                x + (int)(lebar * 0.82),
                x + lebar
            };

            string[] header =
            {
                "No",
                "Nama Barang",
                "Qty",
                "Harga",
                "Subtotal"
            };

            graphics.DrawRectangle(
                garis,
                x,
                y,
                lebar,
                tinggiBaris);

            for (int i = 0; i < header.Length; i++)
            {
                graphics.DrawString(
                    header[i],
                    TebalFont,
                    Brushes.Black,
                    kolom[i] + 3,
                    y + 5);
            }

            y += tinggiBaris;

            // RINCIAN BARANG DAN PAGINASI

            while (indeksDetail < transaksi.Detail.Count)
            {
                if (y + tinggiBaris > area.Bottom - 180)
                {
                    halamanBerikutnya = true;
                    break;
                }

                DetailPenjualan detail =
                    transaksi.Detail[indeksDetail];

                graphics.DrawRectangle(
                    garis,
                    x,
                    y,
                    lebar,
                    tinggiBaris);

                string[] nilai =
                {
                    (indeksDetail + 1).ToString(),
                    detail.NamaBarang,
                    detail.Jumlah.ToString(),
                    detail.Harga.ToString("N0"),
                    detail.Subtotal.ToString("N0")
                };

                for (int i = 0; i < nilai.Length; i++)
                {
                    RectangleF kotak = new RectangleF(
                        kolom[i] + 3,
                        y + 3,
                        kolom[i + 1] - kolom[i] - 6,
                        tinggiBaris - 5);

                    graphics.DrawString(
                        nilai[i],
                        KecilFont,
                        Brushes.Black,
                        kotak);
                }

                y += tinggiBaris;
                indeksDetail++;
            }

            if (halamanBerikutnya)
            {
                graphics.DrawString(
                    "Lanjutan rincian transaksi pada halaman berikutnya.",
                    KecilFont,
                    Brushes.Black,
                    x,
                    area.Bottom - 25);

                return;
            }

            // TOTAL TRANSAKSI

            y += 25;

            int labelX = x + lebar - 230;
            int nilaiX = x + lebar - 110;

            GambarTotal(
                graphics, "Subtotal",
                transaksi.Subtotal,
                labelX, nilaiX, y);

            y += 23;

            GambarTotal(
                graphics, "Diskon",
                transaksi.Diskon,
                labelX, nilaiX, y);

            y += 23;

            GambarTotal(
                graphics, "Grand Total",
                transaksi.GrandTotal,
                labelX, nilaiX, y, true);

            y += 28;

            GambarTotal(
                graphics, "Jumlah Bayar",
                transaksi.JumlahBayar,
                labelX, nilaiX, y);

            y += 23;

            GambarTotal(
                graphics, "Kembalian",
                transaksi.Kembalian,
                labelX, nilaiX, y);

            // KETERANGAN

            y += 50;

            graphics.DrawString(
                profil.Slogan,
                NormalFont,
                Brushes.Black,
                new RectangleF(x, y, lebar, 25),
                tengah);

            y += 50;

            graphics.DrawString(
                "Pelanggan,",
                NormalFont,
                Brushes.Black,
                x + 40,
                y);

            graphics.DrawString(
                "Hormat Kami,",
                NormalFont,
                Brushes.Black,
                x + lebar - 170,
                y);

            y += 75;

            graphics.DrawString(
                "(___________________)",
                NormalFont,
                Brushes.Black,
                x + 15,
                y);

            graphics.DrawString(
                "(___________________)",
                NormalFont,
                Brushes.Black,
                x + lebar - 200,
                y);
        }

        // ==========================================
        // HELPER TOTAL
        // ==========================================

        private static void GambarTotal(
            Graphics graphics,
            string label,
            decimal nilai,
            int labelX,
            int nilaiX,
            int y,
            bool tebal = false)
        {
            Font font = tebal
                ? TebalFont
                : NormalFont;

            graphics.DrawString(
                label,
                font,
                Brushes.Black,
                labelX,
                y);

            graphics.DrawString(
                "Rp " + nilai.ToString("N0"),
                font,
                Brushes.Black,
                nilaiX,
                y);
        }

        // ==========================================
        // THERMAL 80 MM DAN 58 MM
        // HANYA NAMA PERUSAHAAN
        // ==========================================

        private void CetakThermal(
            Graphics graphics,
            Rectangle area,
            Penjualan transaksi,
            FormatNota format)
        {
            int x = area.Left;
            int y = area.Top;
            int lebar = area.Width;

            bool lebar80 =
                format == FormatNota.Thermal80mm;

            using Font fontNormal = new Font(
                "Consolas",
                lebar80 ? 8F : 7F);

            using Font fontTebal = new Font(
                "Consolas",
                lebar80 ? 9F : 8F,
                FontStyle.Bold);

            using StringFormat tengah = new StringFormat
            {
                Alignment = StringAlignment.Center
            };

            void Tulis(
                string teks,
                Font font,
                bool center = false)
            {
                RectangleF kotak = new RectangleF(
                    x,
                    y,
                    lebar,
                    font.GetHeight(graphics) + 7);

                graphics.DrawString(
                    teks,
                    font,
                    Brushes.Black,
                    kotak,
                    center
                        ? tengah
                        : StringFormat.GenericDefault);

                y += (int)font.GetHeight(graphics) + 5;
            }

            string garis = new string(
                '-',
                lebar80 ? 42 : 30);

            // NAMA PERUSAHAAN

            Tulis(
                new ProfilPerusahaan().NamaPerusahaan,
                fontTebal,
                true);

            Tulis(garis, fontNormal, true);

            Tulis(
                "NOTA PENJUALAN",
                fontTebal,
                true);

            Tulis(
                "No: " + transaksi.NoTransaksi,
                fontNormal);

            Tulis(
                "Tanggal: " +
                transaksi.Tanggal.ToString("dd/MM/yyyy HH:mm"),
                fontNormal);

            Tulis(
                garis,
                fontNormal,
                true);

            foreach (DetailPenjualan detail in transaksi.Detail)
            {
                Tulis(
                    detail.NamaBarang,
                    fontTebal);

                Tulis(
                    $"{detail.Jumlah} x {detail.Harga:N0}",
                    fontNormal);

                Tulis(
                    "Subtotal: Rp" +
                    detail.Subtotal.ToString("N0"),
                    fontNormal);
            }

            Tulis(garis, fontNormal, true);

            Tulis(
                "Subtotal : Rp" +
                transaksi.Subtotal.ToString("N0"),
                fontNormal);

            Tulis(
                "Diskon   : Rp" +
                transaksi.Diskon.ToString("N0"),
                fontNormal);

            Tulis(
                "TOTAL    : Rp" +
                transaksi.GrandTotal.ToString("N0"),
                fontTebal);

            Tulis(garis, fontNormal, true);

            Tulis(
                "Bayar    : Rp" +
                transaksi.JumlahBayar.ToString("N0"),
                fontNormal);

            Tulis(
                "Kembali  : Rp" +
                transaksi.Kembalian.ToString("N0"),
                fontNormal);

            Tulis(
                "Metode   : " +
                transaksi.MetodePembayaran,
                fontNormal);

            Tulis(
                "Status   : " +
                transaksi.Status,
                fontNormal);

            Tulis(garis, fontNormal, true);

            Tulis(
                "Terima kasih atas kunjungan Anda",
                fontNormal,
                true);
        }
    }
}