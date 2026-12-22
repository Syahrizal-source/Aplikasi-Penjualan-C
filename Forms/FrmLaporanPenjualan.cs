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
    public sealed class FrmLaporanPenjualan : Form
    {
        private readonly PenjualanService _penjualanService = new();
        private readonly LaporanPdfService _pdfService = new();
        private readonly DateTimePicker _tanggalAwal = new();
        private readonly DateTimePicker _tanggalAkhir = new();
        private readonly ComboBox _metode = new();
        private readonly ComboBox _status = new();
        private readonly TextBox _pelanggan = new();
        private readonly DataGridView _grid = new();
        private Label _lblJumlah = new();
        private Label _lblTotal = new();
        private Label _lblInfo = new();
        private List<Penjualan> _semuaTransaksi = new();
        private List<Penjualan> _hasilFilter = new();

        public FrmLaporanPenjualan()
        {
            Text = "Laporan Penjualan";
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9F);
            BuildLayout();
            Shown += async (_, _) => await MuatDataAsync();
        }

        private void BuildLayout()
        {
            Panel root = new() { Dock = DockStyle.Fill, Padding = new Padding(4), BackColor = BackColor };
            Controls.Add(root);
            Label title = new() { Text = "Laporan Penjualan", Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.FromArgb(23, 43, 77), Dock = DockStyle.Top, Height = 38 };
            Label desc = new() { Text = "Rekap seluruh transaksi penjualan berdasarkan periode dan filter.", ForeColor = Color.DimGray, Dock = DockStyle.Top, Height = 27 };
            root.Controls.Add(_grid);
            root.Controls.Add(BuildSummary());
            root.Controls.Add(BuildFilters());
            root.Controls.Add(desc);
            root.Controls.Add(title);
            ConfigureGrid();
        }

        private Control BuildFilters()
        {
            TableLayoutPanel panel = new() { Dock = DockStyle.Top, Height = 124, BackColor = Color.White, Padding = new Padding(12), ColumnCount = 8, RowCount = 2 };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 85));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 85));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            ConfigureDate(_tanggalAwal, new DateTime( DateTime.Today.Year, 1, 1));
            ConfigureDate(_tanggalAkhir, DateTime.Today);
            ConfigureCombo(_metode, "Semua", "Tunai", "Transfer");
            ConfigureCombo(_status, "Semua");
            _pelanggan.Dock = DockStyle.Fill;
            _pelanggan.PlaceholderText = "Cari nama pelanggan";
            panel.Controls.Add(MakeLabel("Dari tanggal"), 0, 0); panel.Controls.Add(_tanggalAwal, 1, 0);
            panel.Controls.Add(MakeLabel("Sampai"), 2, 0); panel.Controls.Add(_tanggalAkhir, 3, 0);
            panel.Controls.Add(MakeLabel("Metode"), 4, 0); panel.Controls.Add(_metode, 5, 0);
            panel.Controls.Add(MakeLabel("Status"), 6, 0); panel.Controls.Add(_status, 7, 0);
            panel.Controls.Add(MakeLabel("Pelanggan"), 0, 1); panel.Controls.Add(_pelanggan, 1, 1); panel.SetColumnSpan(_pelanggan, 3);
            Button filter = MakeButton("Terapkan Filter", Color.FromArgb(37, 99, 235));
            filter.Click += (_, _) => TerapkanFilter();
            Button reset = MakeButton("Reset", Color.FromArgb(100, 116, 139));
            reset.Click += (_, _) => ResetFilter();
            Button pdf = MakeButton("Ekspor PDF", Color.FromArgb(15, 118, 110));
            pdf.Click += async (_, _) => await EksporPdfAsync();
            FlowLayoutPanel actions = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            actions.Controls.Add(filter); actions.Controls.Add(reset); actions.Controls.Add(pdf);
            panel.Controls.Add(actions, 4, 1); panel.SetColumnSpan(actions, 4);
            return panel;
        }

        private Control BuildSummary()
        {
            FlowLayoutPanel panel = new() { Dock = DockStyle.Top, Height = 65, Padding = new Padding(8, 10, 8, 8), BackColor = BackColor };
            _lblJumlah = SummaryLabel("Transaksi: 0");
            _lblTotal = SummaryLabel("Total penjualan: Rp0");
            _lblInfo = SummaryLabel("Data dimuat dari penyimpanan lokal.");
            panel.Controls.Add(_lblJumlah); panel.Controls.Add(_lblTotal); panel.Controls.Add(_lblInfo);
            return panel;
        }

        private void ConfigureGrid()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AutoGenerateColumns = false;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.RowHeadersVisible = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(23, 43, 77);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            AddColumn("Tanggal", "Tanggal", 12);
            AddColumn("NoTransaksi", "No. Transaksi", 17);
            AddColumn("NamaPelanggan", "Pelanggan", 19);
            AddColumn("MetodePembayaran", "Metode", 10);
            AddColumn("Status", "Status", 10);
            AddColumn("Subtotal", "Subtotal", 15, true);
            AddColumn("GrandTotal", "Total", 17, true);
        }

        private void AddColumn(string property, string header, float fill, bool currency = false)
        {
            DataGridViewTextBoxColumn column = new() { DataPropertyName = property, HeaderText = header, FillWeight = fill, SortMode = DataGridViewColumnSortMode.Automatic };
            if (property == "Tanggal") column.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (currency) column.DefaultCellStyle.Format = "C0";
            if (currency) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            _grid.Columns.Add(column);
        }

        private async Task MuatDataAsync()
        {
            try
            {
                _grid.DataSource = null;
                _lblInfo.Text = "Memuat data...";
                _semuaTransaksi = await _penjualanService.GetAllAsync();
                string[] statuses = _semuaTransaksi.Select(x => x.Status).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToArray();
                _status.Items.Clear(); _status.Items.Add("Semua");
                foreach (string value in statuses) _status.Items.Add(value);
                _status.SelectedIndex = 0;
                TerapkanFilter();
                _lblInfo.Text = "Sumber: data transaksi lokal (baca saja).";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data laporan gagal dimuat.\n\n" + ex.Message, "Laporan Penjualan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _lblInfo.Text = "Gagal memuat data.";
            }
        }

        private void TerapkanFilter()
        {
            if (_tanggalAkhir.Value.Date < _tanggalAwal.Value.Date)
            {
                MessageBox.Show("Tanggal akhir tidak boleh lebih awal dari tanggal awal.", "Validasi Filter", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string metode = _metode.Text;
            string status = _status.Text;
            string pelanggan = _pelanggan.Text.Trim();
            _hasilFilter = _semuaTransaksi.Where(x => x.Tanggal.Date >= _tanggalAwal.Value.Date && x.Tanggal.Date <= _tanggalAkhir.Value.Date)
                .Where(x => metode == "Semua" || string.Equals(x.MetodePembayaran, metode, StringComparison.OrdinalIgnoreCase))
                .Where(x => status == "Semua" || string.Equals(x.Status, status, StringComparison.OrdinalIgnoreCase))
                .Where(x => pelanggan.Length == 0 || (x.NamaPelanggan ?? string.Empty).Contains(pelanggan, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.Tanggal).ThenByDescending(x => x.Id).ToList();
            _grid.DataSource = _hasilFilter.Select(x => new BarisLaporan { Tanggal = x.Tanggal, NoTransaksi = x.NoTransaksi, NamaPelanggan = x.NamaPelanggan, MetodePembayaran = x.MetodePembayaran, Status = x.Status, Subtotal = x.Subtotal, GrandTotal = x.GrandTotal }).ToList();
            _lblJumlah.Text = $"Transaksi: {_hasilFilter.Count:N0}";
            _lblTotal.Text = $"Total penjualan: {_hasilFilter.Sum(x => x.GrandTotal):C0}";
        }

        private void ResetFilter()
        {
            _tanggalAwal.Value = new DateTime(DateTime.Today.Year, 1, 1);
            _tanggalAkhir.Value = DateTime.Today;
            _metode.SelectedIndex = 0;
            _status.SelectedIndex = 0;
            _pelanggan.Clear();
            TerapkanFilter();
        }

        private async Task EksporPdfAsync()
        {
            if (_tanggalAkhir.Value.Date < _tanggalAwal.Value.Date)
            {
                MessageBox.Show("Tanggal akhir tidak boleh lebih awal dari tanggal awal.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using SaveFileDialog dialog = new() { Title = "Simpan Laporan Penjualan PDF", Filter = "PDF (*.pdf)|*.pdf", FileName = $"Laporan_Penjualan_{_tanggalAwal.Value:yyyyMMdd}_{_tanggalAkhir.Value:yyyyMMdd}.pdf", DefaultExt = "pdf", AddExtension = true };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                // Pastikan ekspor memakai filter terkini, bukan hasil filter lama.
                TerapkanFilter();

                List<Penjualan> dataEkspor = _hasilFilter.ToList();
                DateTime awal = _tanggalAwal.Value.Date;
                DateTime akhir = _tanggalAkhir.Value.Date;
                string metode = _metode.Text;
                string status = _status.Text;
                string lokasiFile = dialog.FileName;

                Cursor = Cursors.WaitCursor;
                await Task.Run(() => _pdfService.Export(
                    dataEkspor, awal, akhir, metode, status, lokasiFile));
                MessageBox.Show("Laporan PDF berhasil dibuat.\n\n" + dialog.FileName, "Ekspor PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF gagal dibuat.\n\n" + ex.Message, "Ekspor PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private static void ConfigureDate(DateTimePicker picker, DateTime value)
        { picker.Value = value; picker.Format = DateTimePickerFormat.Custom; picker.CustomFormat = "dd MMM yyyy"; picker.Dock = DockStyle.Fill; }
        private static void ConfigureCombo(ComboBox combo, params string[] values)
        { combo.DropDownStyle = ComboBoxStyle.DropDownList; combo.Dock = DockStyle.Fill; combo.Items.AddRange(values); combo.SelectedIndex = 0; }
        private static Label MakeLabel(string text) => new() { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(51, 65, 85) };
        private static Label SummaryLabel(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(8, 8, 22, 4), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(23, 43, 77) };
        private static Button MakeButton(string text, Color color) => new() { Text = text, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 32, Width = 112, Margin = new Padding(3), Cursor = Cursors.Hand };

        private sealed class BarisLaporan
        {
            public DateTime Tanggal { get; set; }
            public string NoTransaksi { get; set; } = string.Empty;
            public string NamaPelanggan { get; set; } = string.Empty;
            public string MetodePembayaran { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public decimal Subtotal { get; set; }
            public decimal GrandTotal { get; set; }
        }
    }
}
