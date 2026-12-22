using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AplikasiPenjualan.Models;
using AplikasiPenjualan.Services;

namespace AplikasiPenjualan.Forms
{
    public sealed class FrmRiwayatPenjualan : Form
    {
        // ==========================================
        // SERVICE DAN PROFIL
        // ==========================================

        private readonly PenjualanService _service = new();
        private readonly NotaPrintService _notaPrintService = new();
        private readonly ProfilPerusahaan _profilPerusahaan = new();

        private List<Penjualan> _semuaTransaksi = new();

        private bool _sedangMemuat;

        // ==========================================
        // WARNA TAMPILAN
        // ==========================================

        private readonly Color _navy =
            Color.FromArgb(23, 43, 77);

        private readonly Color _blue =
            Color.FromArgb(37, 99, 235);

        private readonly Color _background =
            Color.FromArgb(241, 245, 249);

        // ==========================================
        // KONTROL FILTER
        // ==========================================

        private readonly TextBox _txtCari = new();

        private readonly DateTimePicker _dtAwal = new();
        private readonly DateTimePicker _dtAkhir = new();

        private readonly Button _btnCari = new();
        private readonly Button _btnRefresh = new();
        private readonly Button _btnSemua = new();

        // ==========================================
        // GRID
        // ==========================================

        private readonly DataGridView _gridTransaksi = new();
        private readonly DataGridView _gridDetail = new();

        // ==========================================
        // LABEL RINGKASAN
        // ==========================================

        private readonly Label _lblJumlah = new();
        private readonly Label _lblTotal = new();

        // ==========================================
        // INFORMASI TRANSAKSI
        // ==========================================

        private readonly Label _lblNomor = new();
        private readonly Label _lblPelanggan = new();
        private readonly Label _lblTanggal = new();
        private readonly Label _lblSubtotal = new();
        private readonly Label _lblDiskon = new();
        private readonly Label _lblGrandTotal = new();
        private readonly Label _lblBayar = new();
        private readonly Label _lblKembalian = new();
        private readonly Label _lblMetode = new();
        private readonly Label _lblStatus = new();

        // ==========================================
        // TOMBOL NOTA
        // ==========================================

        private readonly Button _btnPratinjauNota = new();
        private readonly Button _btnCetakNota = new();
        private readonly Button _btnCetakUlang = new();

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public FrmRiwayatPenjualan()
        {
            Text = "Riwayat Penjualan - Aplikasi Penjualan";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _background;
            Font = new Font("Segoe UI", 9F);

            MinimumSize = new Size(1050, 700);
            Size = new Size(1350, 800);

            BuatTampilan();

            HubungkanEvent();
        }

        // ==========================================
        // EVENT
        // ==========================================

        private void HubungkanEvent()
        {
            _btnCari.Click += (_, _) => FilterData();

            _btnRefresh.Click += async (_, _) =>
                await MuatDataAsync();

            _btnSemua.Click += (_, _) =>
            {
                _txtCari.Clear();

                _dtAwal.Value = DateTime.Today.AddYears(-10);
                _dtAkhir.Value = DateTime.Today;

                TampilkanData(_semuaTransaksi);
            };

            _txtCari.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    FilterData();
                    e.SuppressKeyPress = true;
                }
            };

            _gridTransaksi.SelectionChanged +=
                (_, _) => TampilkanDetailTerpilih();

            _btnPratinjauNota.Click +=
                (_, _) => CetakNotaTerpilih(true);

            _btnCetakNota.Click +=
                (_, _) => CetakNotaTerpilih(false);

            _btnCetakUlang.Click +=
                (_, _) => CetakNotaTerpilih(false);

            Shown += async (_, _) => await MuatDataAsync();
        }

        // ==========================================
        // TAMPILAN UTAMA
        // ==========================================

        private void BuatTampilan()
        {
            var utama = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12),
                BackColor = _background
            };

            utama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            utama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 110));

            utama.RowStyles.Add(
                new RowStyle(SizeType.Percent, 38F));

            utama.RowStyles.Add(
                new RowStyle(SizeType.Percent, 62F));

            var judul = new Label
            {
                Text = "RIWAYAT PENJUALAN",
                Dock = DockStyle.Fill,
                Font = new Font(
                    "Segoe UI",
                    19F,
                    FontStyle.Bold),
                ForeColor = _navy,
                TextAlign = ContentAlignment.MiddleLeft
            };

            utama.Controls.Add(judul, 0, 0);
            utama.Controls.Add(BuatPanelFilter(), 0, 1);
            utama.Controls.Add(BuatPanelTransaksi(), 0, 2);
            utama.Controls.Add(BuatPanelDetail(), 0, 3);

            Controls.Add(utama);
        }

        // ==========================================
        // PANEL FILTER
        // ==========================================

        private Panel BuatPanelFilter()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 2
            };

            float[] lebarKolom = { 34, 19, 19, 14, 14 };

            for (int i = 0; i < lebarKolom.Length; i++)
            {
                layout.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        lebarKolom[i]));
            }

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 60));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 40));

            _txtCari.Font = new Font("Segoe UI", 10F);

            _dtAwal.Format = DateTimePickerFormat.Short;
            _dtAwal.Value = DateTime.Today.AddDays(-30);

            _dtAkhir.Format = DateTimePickerFormat.Short;
            _dtAkhir.Value = DateTime.Today;

            TambahFilter(
                layout,
                "Cari Nomor / Pelanggan",
                _txtCari,
                0,
                0);

            TambahFilter(
                layout,
                "Tanggal Awal",
                _dtAwal,
                1,
                0);

            TambahFilter(
                layout,
                "Tanggal Akhir",
                _dtAkhir,
                2,
                0);

            _btnCari.Text = "Cari";
            _btnRefresh.Text = "Refresh";
            _btnSemua.Text = "Semua";

            AturTombol(_btnCari, _blue);

            AturTombol(
                _btnRefresh,
                Color.FromArgb(71, 85, 105));

            AturTombol(
                _btnSemua,
                Color.FromArgb(71, 85, 105));

            _btnCari.Dock = DockStyle.Fill;
            _btnRefresh.Dock = DockStyle.Fill;
            _btnSemua.Dock = DockStyle.Fill;

            layout.Controls.Add(_btnCari, 3, 0);
            layout.Controls.Add(_btnRefresh, 4, 0);

            _lblJumlah.Text = "Jumlah transaksi: 0";
            _lblJumlah.Dock = DockStyle.Fill;
            _lblJumlah.TextAlign = ContentAlignment.MiddleLeft;
            _lblJumlah.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);

            _lblTotal.Text = "Total penjualan: Rp0";
            _lblTotal.Dock = DockStyle.Fill;
            _lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            _lblTotal.ForeColor = _blue;
            _lblTotal.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            layout.Controls.Add(_btnSemua, 0, 1);
            layout.Controls.Add(_lblJumlah, 1, 1);
            layout.Controls.Add(_lblTotal, 2, 1);

            panel.Controls.Add(layout);

            return panel;
        }

        private static void TambahFilter(
            TableLayoutPanel parent,
            string judul,
            Control kontrol,
            int kolom,
            int baris)
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(4)
            };

            panel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 23));

            panel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            var label = new Label
            {
                Text = judul,
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            kontrol.Dock = DockStyle.Fill;

            panel.Controls.Add(label, 0, 0);
            panel.Controls.Add(kontrol, 0, 1);

            parent.Controls.Add(panel, kolom, baris);
        }

        // ==========================================
        // PANEL DAFTAR TRANSAKSI
        // ==========================================

        private Panel BuatPanelTransaksi()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            var judul = new Label
            {
                Text = "DAFTAR TRANSAKSI PENJUALAN",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _navy
            };

            AturGrid(_gridTransaksi);

            TambahKolom(
                _gridTransaksi, "Nomor", "NoTransaksi");

            TambahKolom(
                _gridTransaksi, "Tanggal", "Tanggal");

            TambahKolom(
                _gridTransaksi, "Pelanggan", "Pelanggan");

            TambahKolom(
                _gridTransaksi, "Subtotal", "Subtotal");

            TambahKolom(
                _gridTransaksi, "Diskon", "Diskon");

            TambahKolom(
                _gridTransaksi, "Total", "Total");

            TambahKolom(
                _gridTransaksi, "Pembayaran", "Pembayaran");

            TambahKolom(
                _gridTransaksi, "Status", "Status");

            panel.Controls.Add(_gridTransaksi);
            panel.Controls.Add(judul);

            return panel;
        }

        // ==========================================
        // PANEL DETAIL TRANSAKSI
        // ==========================================

        
private Panel BuatPanelDetail()
{
    var panel = new Panel
    {
        Dock = DockStyle.Fill,
        BackColor = Color.White,
        Padding = new Padding(8)
    };

    // Layout utama: tombol di atas, detail di bawah.
    var layoutUtama = new TableLayoutPanel
    {
        Dock = DockStyle.Fill,
        ColumnCount = 1,
        RowCount = 2,
        BackColor = Color.White,
        Margin = Padding.Empty,
        Padding = Padding.Empty
    };

    layoutUtama.ColumnStyles.Add(
        new ColumnStyle(SizeType.Percent, 100F));

    // Baris pertama khusus tombol cetak.
    layoutUtama.RowStyles.Add(
        new RowStyle(SizeType.Absolute, 55F));

    // Baris kedua untuk detail transaksi.
    layoutUtama.RowStyles.Add(
        new RowStyle(SizeType.Percent, 100F));

    // Tombol nota
    FlowLayoutPanel panelTombol = BuatPanelTombol();

    panelTombol.Dock = DockStyle.Fill;
    panelTombol.Height = 55;
    panelTombol.MinimumSize = new Size(0, 55);
    panelTombol.FlowDirection = FlowDirection.RightToLeft;
    panelTombol.WrapContents = false;
    panelTombol.AutoScroll = false;
    panelTombol.Padding = new Padding(0, 5, 5, 5);
    panelTombol.Margin = Padding.Empty;

    // Layout detail barang dan informasi transaksi.
    var layoutIsi = new TableLayoutPanel
    {
        Dock = DockStyle.Fill,
        ColumnCount = 2,
        RowCount = 1,
        BackColor = Color.White,
        Margin = Padding.Empty,
        Padding = Padding.Empty
    };

    layoutIsi.ColumnStyles.Add(
        new ColumnStyle(SizeType.Percent, 55F));

    layoutIsi.ColumnStyles.Add(
        new ColumnStyle(SizeType.Percent, 45F));

    layoutIsi.RowStyles.Add(
        new RowStyle(SizeType.Percent, 100F));

    Panel panelBarang = BuatPanelBarang();
    Panel panelInformasi = BuatPanelInformasi();

    panelBarang.Dock = DockStyle.Fill;
    panelInformasi.Dock = DockStyle.Fill;

    layoutIsi.Controls.Add(panelBarang, 0, 0);
    layoutIsi.Controls.Add(panelInformasi, 1, 0);

    // PENTING: tombol berada pada baris pertama.
    layoutUtama.Controls.Add(panelTombol, 0, 0);
    layoutUtama.Controls.Add(layoutIsi, 0, 1);

    panel.Controls.Add(layoutUtama);

    return panel;
}


        // ==========================================
        // DETAIL BARANG
        // ==========================================

        private Panel BuatPanelBarang()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(3)
            };

            var judul = BuatJudulPanel("DETAIL BARANG");

            AturGrid(_gridDetail);

            TambahKolom(_gridDetail, "Kode", "Kode");
            TambahKolom(_gridDetail, "Nama Barang", "Nama");
            TambahKolom(_gridDetail, "Qty", "Jumlah");
            TambahKolom(_gridDetail, "Harga", "Harga");
            TambahKolom(_gridDetail, "Subtotal", "Subtotal");

            panel.Controls.Add(_gridDetail);
            panel.Controls.Add(judul);

            return panel;
        }

        // ==========================================
        // INFORMASI TRANSAKSI
        // ==========================================

        
private Panel BuatPanelInformasi()
{
    var panel = new Panel
    {
        Dock = DockStyle.Fill,
        Padding = new Padding(10, 3, 5, 3),
        BackColor = Color.White
    };

    var layout = new TableLayoutPanel
    {
        Dock = DockStyle.Fill,
        ColumnCount = 1,
        RowCount = 2,
        Margin = Padding.Empty,
        Padding = Padding.Empty
    };

    layout.ColumnStyles.Add(
        new ColumnStyle(SizeType.Percent, 100F));

    layout.RowStyles.Add(
        new RowStyle(SizeType.Absolute, 32F));

    layout.RowStyles.Add(
        new RowStyle(SizeType.Percent, 100F));

    var judul = BuatJudulPanel(
        "INFORMASI TRANSAKSI");

    var informasi = new TableLayoutPanel
    {
        Dock = DockStyle.Fill,
        ColumnCount = 2,
        RowCount = 10,
        Margin = Padding.Empty,
        Padding = Padding.Empty
    };

    informasi.ColumnStyles.Add(
        new ColumnStyle(SizeType.Percent, 43F));

    informasi.ColumnStyles.Add(
        new ColumnStyle(SizeType.Percent, 57F));

    for (int i = 0; i < 10; i++)
    {
        informasi.RowStyles.Add(
            new RowStyle(SizeType.Percent, 10F));
    }

    TambahBarisInfo(informasi, "Nomor Transaksi", _lblNomor, 0);
    TambahBarisInfo(informasi, "Pelanggan", _lblPelanggan, 1);
    TambahBarisInfo(informasi, "Tanggal", _lblTanggal, 2);
    TambahBarisInfo(informasi, "Subtotal", _lblSubtotal, 3);
    TambahBarisInfo(informasi, "Diskon", _lblDiskon, 4);
    TambahBarisInfo(informasi, "Grand Total", _lblGrandTotal, 5);
    TambahBarisInfo(informasi, "Jumlah Bayar", _lblBayar, 6);
    TambahBarisInfo(informasi, "Kembalian", _lblKembalian, 7);
    TambahBarisInfo(informasi, "Metode Pembayaran", _lblMetode, 8);
    TambahBarisInfo(informasi, "Status", _lblStatus, 9);

    layout.Controls.Add(judul, 0, 0);
    layout.Controls.Add(informasi, 0, 1);

    panel.Controls.Add(layout);

    return panel;
}

        private Label BuatJudulPanel(string teks)
        {
            return new Label
            {
                Text = teks,
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _navy,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static void TambahBarisInfo(
            TableLayoutPanel parent,
            string judul,
            Label nilai,
            int baris)
        {
            var label = new Label
            {
                Text = judul,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 8.5F),
                Margin = Padding.Empty,
                AutoEllipsis = true
            };

            nilai.Dock = DockStyle.Fill;
            nilai.TextAlign = ContentAlignment.MiddleLeft;
            nilai.Font = new Font(
                "Segoe UI", 8.5F, FontStyle.Bold);
            nilai.ForeColor = Color.FromArgb(30, 41, 59);
            nilai.Margin = Padding.Empty;
            nilai.AutoEllipsis = true;

            parent.Controls.Add(label, 0, baris);
            parent.Controls.Add(nilai, 1, baris);
        }

        // ==========================================
        // TOMBOL NOTA
        // ==========================================

        
private FlowLayoutPanel BuatPanelTombol()
{
    var panel = new FlowLayoutPanel
    {
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.RightToLeft,
        WrapContents = false,
        AutoScroll = false,
        Padding = new Padding(0, 8, 5, 5),
        Margin = Padding.Empty,
        BackColor = Color.White
    };

    _btnPratinjauNota.Text = "Pratinjau Nota";
    _btnCetakNota.Text = "Cetak Nota";
    _btnCetakUlang.Text = "Cetak Ulang";

    AturTombol(_btnPratinjauNota, _blue);

    AturTombol(
        _btnCetakNota,
        Color.FromArgb(22, 163, 74));

    AturTombol(
        _btnCetakUlang,
        Color.FromArgb(71, 85, 105));

    _btnPratinjauNota.Size = new Size(135, 36);
    _btnCetakNota.Size = new Size(115, 36);
    _btnCetakUlang.Size = new Size(115, 36);

    _btnPratinjauNota.Margin = new Padding(5, 0, 0, 0);
    _btnCetakNota.Margin = new Padding(5, 0, 0, 0);
    _btnCetakUlang.Margin = new Padding(5, 0, 0, 0);

    panel.Controls.Add(_btnCetakUlang);
    panel.Controls.Add(_btnCetakNota);
    panel.Controls.Add(_btnPratinjauNota);

    return panel;
}


        // ==========================================
        // AMBIL TRANSAKSI TERPILIH
        // ==========================================

        private Penjualan? AmbilTransaksiTerpilih()
        {
            return _gridTransaksi.CurrentRow?.Tag as Penjualan;
        }

        // ==========================================
        // CETAK DAN PRATINJAU NOTA
        // ==========================================

        private void CetakNotaTerpilih(bool pratinjau)
        {
            Penjualan? transaksi =
                AmbilTransaksiTerpilih();

            if (transaksi == null)
            {
                MessageBox.Show(
                    "Silakan pilih transaksi terlebih dahulu.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using Form pilihan = new Form
            {
                Text = "Pengaturan Cetak Nota",
                Width = 410,
                Height = 300,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            Label lblFormat = new Label
            {
                Text = "Pilih ukuran nota:",
                Left = 20,
                Top = 15,
                Width = 340,
                Height = 22
            };

            ComboBox cmbFormat = new ComboBox
            {
                Left = 20,
                Top = 40,
                Width = 350,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbFormat.Items.Add("Invoice A4");
            cmbFormat.Items.Add("Thermal 80 mm");
            cmbFormat.Items.Add("Thermal 58 mm");
            cmbFormat.SelectedIndex = 0;

            Label lblOrientasi = new Label
            {
                Text = "Orientasi kertas A4:",
                Left = 20,
                Top = 85,
                Width = 340,
                Height = 22
            };

            ComboBox cmbOrientasi = new ComboBox
            {
                Left = 20,
                Top = 110,
                Width = 350,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbOrientasi.Items.Add("Portrait (Tegak)");
            cmbOrientasi.Items.Add("Landscape (Mendatar)");
            cmbOrientasi.SelectedIndex = 0;

            cmbFormat.SelectedIndexChanged += (_, _) =>
            {
                cmbOrientasi.Enabled =
                    cmbFormat.SelectedIndex == 0;
            };

            Button btnProses = new Button
            {
                Text = pratinjau ? "Pratinjau" : "Lanjut Cetak",
                Left = 20,
                Top = 165,
                Width = 350,
                Height = 38,
                DialogResult = DialogResult.OK
            };

            AturTombol(btnProses, _blue);

            pilihan.Controls.Add(lblFormat);
            pilihan.Controls.Add(cmbFormat);
            pilihan.Controls.Add(lblOrientasi);
            pilihan.Controls.Add(cmbOrientasi);
            pilihan.Controls.Add(btnProses);

            pilihan.AcceptButton = btnProses;

            if (pilihan.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            FormatNota format = cmbFormat.SelectedIndex switch
            {
                0 => FormatNota.A4,
                1 => FormatNota.Thermal80mm,
                2 => FormatNota.Thermal58mm,
                _ => FormatNota.A4
            };

            bool landscape =
                format == FormatNota.A4 &&
                cmbOrientasi.SelectedIndex == 1;

            try
            {
                if (pratinjau)
                {
                    _notaPrintService.Pratinjau(
                        transaksi,
                        _profilPerusahaan,
                        format,
                        this,
                        landscape);
                }
                else
                {
                    _notaPrintService.Cetak(
                        transaksi,
                        _profilPerusahaan,
                        format,
                        this,
                        landscape);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memproses nota:\n" + ex.Message,
                    "Kesalahan Pencetakan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // PENGATURAN GRID
        // ==========================================

        private static void AturGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;

            grid.ReadOnly = true;
            grid.MultiSelect = false;

            grid.RowHeadersVisible = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.RowTemplate.Height = 29;
            grid.ColumnHeadersHeight = 36;

            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(23, 43, 77);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(37, 99, 235);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);
        }

        private static void TambahKolom(
            DataGridView grid,
            string judul,
            string nama)
        {
            grid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = judul,
                    Name = nama,
                    SortMode =
                        DataGridViewColumnSortMode.NotSortable
                });
        }

        private static void AturTombol(
            Button tombol,
            Color warna)
        {
            tombol.Height = 32;
            tombol.FlatStyle = FlatStyle.Flat;
            tombol.FlatAppearance.BorderSize = 0;
            tombol.BackColor = warna;
            tombol.ForeColor = Color.White;

            tombol.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);

            tombol.Cursor = Cursors.Hand;
        }

        // ==========================================
        // MEMUAT DATA
        // ==========================================

        private async Task MuatDataAsync()
        {
            try
            {
                _sedangMemuat = true;

                _btnRefresh.Enabled = false;

                _semuaTransaksi =
                    await _service.GetAllAsync();

                TampilkanData(_semuaTransaksi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal membaca riwayat penjualan:\n" +
                    ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _sedangMemuat = false;
                _btnRefresh.Enabled = true;
            }
        }

        // ==========================================
        // FILTER DATA
        // ==========================================

        private void FilterData()
        {
            if (_dtAwal.Value.Date > _dtAkhir.Value.Date)
            {
                MessageBox.Show(
                    "Tanggal awal tidak boleh melebihi tanggal akhir.",
                    "Validasi Tanggal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DateTime awal = _dtAwal.Value.Date;
            DateTime akhir = _dtAkhir.Value.Date.AddDays(1);

            string keyword = _txtCari.Text.Trim();

            List<Penjualan> hasil = _semuaTransaksi
                .Where(x =>
                    x.Tanggal >= awal &&
                    x.Tanggal < akhir)
                .Where(x =>
                    string.IsNullOrWhiteSpace(keyword) ||
                    x.NoTransaksi.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase) ||
                    x.NamaPelanggan.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            TampilkanData(hasil);
        }

        // ==========================================
        // MENAMPILKAN DATA TRANSAKSI
        // ==========================================

        private void TampilkanData(List<Penjualan> daftar)
        {
            _sedangMemuat = true;

            try
            {
                _gridTransaksi.Rows.Clear();
                _gridDetail.Rows.Clear();

                BersihkanDetail();

                foreach (Penjualan transaksi in daftar)
                {
                    int index = _gridTransaksi.Rows.Add(
                        transaksi.NoTransaksi,
                        transaksi.Tanggal.ToString(
                            "dd/MM/yyyy HH:mm"),
                        transaksi.NamaPelanggan,
                        transaksi.Subtotal.ToString("N0"),
                        transaksi.Diskon.ToString("N0"),
                        transaksi.GrandTotal.ToString("N0"),
                        transaksi.MetodePembayaran,
                        transaksi.Status);

                    _gridTransaksi.Rows[index].Tag =
                        transaksi;
                }

                _lblJumlah.Text =
                    $"Jumlah transaksi: {daftar.Count}";

                decimal total = daftar
                    .Where(x => x.Status == "Selesai")
                    .Sum(x => x.GrandTotal);

                _lblTotal.Text =
                    $"Total penjualan: Rp{total:N0}";
            }
            finally
            {
                _sedangMemuat = false;
            }

            if (_gridTransaksi.Rows.Count > 0)
            {
                _gridTransaksi.ClearSelection();

                _gridTransaksi.Rows[0].Selected = true;

                _gridTransaksi.CurrentCell =
                    _gridTransaksi.Rows[0].Cells[0];

                TampilkanDetailTerpilih();
            }
        }

        // ==========================================
        // MENAMPILKAN DETAIL TRANSAKSI
        // ==========================================

        private void TampilkanDetailTerpilih()
        {
            if (_sedangMemuat)
            {
                return;
            }

            if (_gridTransaksi.CurrentRow?.Tag
                is not Penjualan transaksi)
            {
                return;
            }

            _gridDetail.Rows.Clear();

            foreach (DetailPenjualan detail in transaksi.Detail)
            {
                _gridDetail.Rows.Add(
                    detail.KodeBarang,
                    detail.NamaBarang,
                    detail.Jumlah,
                    detail.Harga.ToString("N0"),
                    detail.Subtotal.ToString("N0"));
            }

            _lblNomor.Text = transaksi.NoTransaksi;
            _lblPelanggan.Text = transaksi.NamaPelanggan;

            _lblTanggal.Text =
                transaksi.Tanggal.ToString(
                    "dd/MM/yyyy HH:mm");

            _lblSubtotal.Text =
                $"Rp{transaksi.Subtotal:N0}";

            _lblDiskon.Text =
                $"Rp{transaksi.Diskon:N0}";

            _lblGrandTotal.Text =
                $"Rp{transaksi.GrandTotal:N0}";

            _lblBayar.Text =
                $"Rp{transaksi.JumlahBayar:N0}";

            _lblKembalian.Text =
                $"Rp{transaksi.Kembalian:N0}";

            _lblMetode.Text =
                transaksi.MetodePembayaran;

            _lblStatus.Text =
                transaksi.Status;
        }

        // ==========================================
        // MEMBERSIHKAN DETAIL
        // ==========================================

        private void BersihkanDetail()
        {
            _gridDetail.Rows.Clear();

            _lblNomor.Text = "-";
            _lblPelanggan.Text = "-";
            _lblTanggal.Text = "-";

            _lblSubtotal.Text = "Rp0";
            _lblDiskon.Text = "Rp0";
            _lblGrandTotal.Text = "Rp0";

            _lblBayar.Text = "Rp0";
            _lblKembalian.Text = "Rp0";

            _lblMetode.Text = "-";
            _lblStatus.Text = "-";
        }
    }
}
