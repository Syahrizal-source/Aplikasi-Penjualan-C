using System;
using System.Drawing;
using System.Windows.Forms;
using AplikasiPenjualan.Forms;

namespace AplikasiPenjualan.Forms
{
    public sealed class FrmMain : Form
    {
        private readonly Color _navy = Color.FromArgb(23, 43, 77);
        private readonly Color _blue = Color.FromArgb(37, 99, 235);
        private readonly Color _background = Color.FromArgb(241, 245, 249);
        private readonly Color _textColor = Color.FromArgb(30, 41, 59);

        private readonly Panel _sidebar = new();
        private readonly Panel _header = new();
        private readonly Panel _workspace = new();

        private readonly Label _lblJudul = new();
        private readonly Label _lblBreadcrumb = new();

        private Button? _activeButton;
        private Form? _activeChild;

        public FrmMain()
        {
            Text = "Aplikasi Penjualan - Enterprise Management System";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 700);
            BackColor = _background;
            Font = new Font("Segoe UI", 9F);

            BuatLayoutUtama();
            BuatSidebar();
            BuatHeader();

            TampilkanDashboard();
        }

        private void BuatLayoutUtama()
        {
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Width = 245;
            _sidebar.BackColor = _navy;

            _header.Dock = DockStyle.Top;
            _header.Height = 76;
            _header.BackColor = Color.White;

            _workspace.Dock = DockStyle.Fill;
            _workspace.BackColor = _background;
            _workspace.Padding = new Padding(22);

            Controls.Add(_workspace);
            Controls.Add(_header);
            Controls.Add(_sidebar);
        }

        private void BuatSidebar()
        {
            var logoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 105,
                Padding = new Padding(20, 20, 10, 10),
                BackColor = _navy
            };

            var lblLogo = new Label
            {
                Text = "APLIKASI PENJUALAN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30
            };

            var lblSubLogo = new Label
            {
                Text = "ENTERPRISE MANAGEMENT",
                ForeColor = Color.FromArgb(173, 190, 215),
                Font = new Font("Segoe UI", 7.5F),
                Dock = DockStyle.Top,
                Height = 22
            };

            logoPanel.Controls.Add(lblSubLogo);
            logoPanel.Controls.Add(lblLogo);

            var menuPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(10, 10, 10, 10),
                BackColor = _navy
            };

            TambahJudulMenu(menuPanel, "MENU UTAMA");

            TambahMenu(menuPanel, "Dashboard", "DASHBOARD", true);

            TambahJudulMenu(menuPanel, "MASTER DATA");

            TambahMenu(menuPanel, "Data Barang", "BARANG");
            TambahMenu(menuPanel, "Kategori Barang", "KATEGORI");
            TambahMenu(menuPanel, "Data Pelanggan", "PELANGGAN");

            TambahJudulMenu(menuPanel, "TRANSAKSI");

            TambahMenu(menuPanel, "Penjualan", "PENJUALAN");
            TambahMenu(menuPanel, "Riwayat Penjualan", "RIWAYAT");

            TambahJudulMenu(menuPanel, "LAPORAN");

            TambahMenu(menuPanel, "Laporan Penjualan", "LAPORAN");
            TambahMenu(menuPanel, "Faktur Pajak", "FAKTURPAJAK");

            TambahJudulMenu(menuPanel, "PENGATURAN");

            TambahMenu(menuPanel, "Pengaturan", "PENGATURAN");

            _sidebar.Controls.Add(menuPanel);
            _sidebar.Controls.Add(logoPanel);
        }

        private void TambahJudulMenu(
            FlowLayoutPanel parent,
            string judul)
        {
            var label = new Label
            {
                Text = judul,
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Width = 205,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(8, 12, 0, 2)
            };

            parent.Controls.Add(label);
        }

        private void TambahMenu(
            FlowLayoutPanel parent,
            string teks,
            string kode,
            bool aktif = false)
        {
            var button = new Button
            {
                Text = "   " + teks,
                Tag = kode,
                Width = 215,
                Height = 42,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(226, 232, 240),
                BackColor = aktif ? _blue : _navy,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 0, 2)
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(39, 64, 103);

            button.Click += Menu_Click;

            parent.Controls.Add(button);

            if (aktif)
            {
                _activeButton = button;
            }
        }

        private void Menu_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button ||
                button.Tag is not string kode)
            {
                return;
            }

            if (_activeButton != null)
            {
                _activeButton.BackColor = _navy;
            }

            _activeButton = button;
            button.BackColor = _blue;

            switch (kode)
            {
                case "DASHBOARD":
                    TampilkanDashboard();
                    break;

                case "BARANG":
                    TampilkanForm(
                        new FrmBarang(),
                        "Master Data Barang");
                    break;

                case "KATEGORI":
                    TampilkanForm(
                        new FrmKategori(),
                        "Master Kategori Barang");
                    break;

                    case "PELANGGAN":
                      TampilkanForm(
                        new FrmPelanggan(),
                        "Master Data Pelanggan");
                    break;

                    case "PENJUALAN":
                        TampilkanForm(
                      new FrmPenjualan(),
                      "Transaksi Penjualan");
                  break;

                  case "RIWAYAT":
                          TampilkanForm(
                    new FrmRiwayatPenjualan(),
                    "Riwayat Penjualan");
                break;

                case "LAPORAN":
                    TampilkanForm(
                        new FrmLaporanPenjualan(),
                        "Laporan Penjualan");
                    break;

                case "FAKTURPAJAK":
                    TampilkanForm(
                        new FrmFakturPajak(),
                        "Persiapan Faktur Pajak");
                    break;

                default:
                    MessageBox.Show(
                        "Modul ini akan dibuat pada tahap berikutnya.",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    break;
            }
        }

        private void BuatHeader()
        {
            var panelKiri = new Panel
            {
                Dock = DockStyle.Left,
                Width = 600,
                Padding = new Padding(24, 12, 0, 5)
            };

            _lblJudul.Text = "Dashboard";
            _lblJudul.Font = new Font(
                "Segoe UI",
                16F,
                FontStyle.Bold);

            _lblJudul.ForeColor = _textColor;
            _lblJudul.Dock = DockStyle.Top;
            _lblJudul.Height = 30;

            _lblBreadcrumb.Text = "Beranda / Dashboard";
            _lblBreadcrumb.Font = new Font("Segoe UI", 8F);
            _lblBreadcrumb.ForeColor = Color.Gray;
            _lblBreadcrumb.Dock = DockStyle.Top;
            _lblBreadcrumb.Height = 22;

            panelKiri.Controls.Add(_lblBreadcrumb);
            panelKiri.Controls.Add(_lblJudul);

            var panelKanan = new Panel
            {
                Dock = DockStyle.Right,
                Width = 260,
                Padding = new Padding(5, 17, 20, 5)
            };

            var lblUser = new Label
            {
                Text = "Administrator",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _textColor,
                TextAlign = ContentAlignment.MiddleRight
            };

            panelKanan.Controls.Add(lblUser);

            _header.Controls.Add(panelKiri);
            _header.Controls.Add(panelKanan);
        }

        private void TampilkanForm(Form form, string judul)
        {
            BersihkanWorkspace();

            _lblJudul.Text = judul;
            _lblBreadcrumb.Text = "Beranda / " + judul;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.StartPosition = FormStartPosition.Manual;

            _activeChild = form;

            _workspace.Controls.Add(form);

            form.Show();
        }

        private void TampilkanDashboard()
        {
            BersihkanWorkspace();

            _lblJudul.Text = "Dashboard";
            _lblBreadcrumb.Text = "Beranda / Dashboard";

            var dashboard = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = _background
            };

            var lblSelamat = new Label
            {
                Text = "Selamat Datang di Aplikasi Penjualan",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = _textColor,
                Dock = DockStyle.Top,
                Height = 45
            };

            var lblDeskripsi = new Label
            {
                Text = "Sistem pengelolaan penjualan dan persediaan barang.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Top,
                Height = 32
            };

            var kartu = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 125,
                ColumnCount = 4,
                Padding = new Padding(0, 8, 0, 8)
            };

            for (int i = 0; i < 4; i++)
            {
                kartu.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));
            }

            kartu.Controls.Add(
                BuatKartu("TOTAL BARANG", "0", "Master persediaan"),
                0, 0);

            kartu.Controls.Add(
                BuatKartu("TOTAL KATEGORI", "0", "Kategori aktif"),
                1, 0);

            kartu.Controls.Add(
                BuatKartu("TOTAL PELANGGAN", "0", "Data pelanggan"),
                2, 0);

            kartu.Controls.Add(
                BuatKartu("TRANSAKSI HARI INI", "0", "Penjualan"),
                3, 0);

            var informasi = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                BackColor = Color.White,
                Padding = new Padding(20),
                Margin = new Padding(0, 15, 0, 0)
            };

            var lblInfo = new Label
            {
                Text = "INFORMASI SISTEM",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _textColor,
                Dock = DockStyle.Top,
                Height = 30
            };

            var lblDetail = new Label
            {
                Text =
                    "Aplikasi Penjualan Desktop\n" +
                    "Platform       : C# Windows Forms .NET 10\n" +
                    "Penyimpanan    : JSON Lokal\n" +
                    "Status         : Sistem siap digunakan",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Dock = DockStyle.Fill
            };

            informasi.Controls.Add(lblDetail);
            informasi.Controls.Add(lblInfo);

            dashboard.Controls.Add(informasi);
            dashboard.Controls.Add(kartu);
            dashboard.Controls.Add(lblDeskripsi);
            dashboard.Controls.Add(lblSelamat);

            _workspace.Controls.Add(dashboard);
        }

        private Panel BuatKartu(
            string judul,
            string nilai,
            string deskripsi)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(5),
                Padding = new Padding(15)
            };

            var lblJudul = new Label
            {
                Text = judul,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Top,
                Height = 24
            };

            var lblNilai = new Label
            {
                Text = nilai,
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = _blue,
                Dock = DockStyle.Top,
                Height = 42
            };

            var lblDeskripsi = new Label
            {
                Text = deskripsi,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill
            };

            panel.Controls.Add(lblDeskripsi);
            panel.Controls.Add(lblNilai);
            panel.Controls.Add(lblJudul);

            return panel;
        }

        private void BersihkanWorkspace()
        {
            if (_activeChild != null)
            {
                _activeChild.Close();
                _activeChild.Dispose();
                _activeChild = null;
            }

            _workspace.Controls.Clear();
        }
    }
}
