using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AplikasiPenjualan.Models;
using AplikasiPenjualan.Services;

namespace AplikasiPenjualan.Forms
{
    public sealed class FrmFakturPajak : Form
    {
        private readonly PenjualanService _penjualanService = new();
        private readonly FakturPajakService _fakturService = new();
        private readonly PelangganService _pelangganService = new();
        private readonly ComboBox _transaksi = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 360 };
        private readonly TextBox _sellerTin = new() { Width = 220 };
        private readonly TextBox _sellerTku = new() { Width = 220 };
        private readonly TextBox _buyerTin = new() { Width = 220 };
        private readonly TextBox _buyerName = new() { Width = 320 };
        private readonly TextBox _buyerAddress = new() { Width = 420, Multiline = true, Height = 48 };
        private readonly TextBox _buyerEmail = new() { Width = 260 };
        private readonly TextBox _buyerTku = new() { Width = 220 };
        private readonly TextBox _trxCode = new() { Width = 90 };
        private readonly TextBox _vatRate = new() { Width = 90 };
        private readonly TextBox _stlgRate = new() { Width = 90, Text = "0" };
        private readonly DateTimePicker _tanggal = new() { Width = 150, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
        private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
        private readonly Label _info = new() { AutoSize = true, ForeColor = Color.DarkSlateGray };

        public FrmFakturPajak()
        {
            Text = "Persiapan Faktur Pajak - Coretax";
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9F);
            Padding = new Padding(16);
            BuatTampilan();
            Load += async (_, _) => await MuatTransaksiAsync();
            _transaksi.SelectedIndexChanged += (_, _) => TampilkanRincian();
        }

        private void BuatTampilan()
        {
            TableLayoutPanel root = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label title = new() { Text = "PERSIAPAN FAKTUR PAJAK", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Padding = new Padding(0, 0, 0, 12) };
            FlowLayoutPanel fields = new() { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, BackColor = Color.White, Padding = new Padding(12), Margin = new Padding(0, 0, 0, 10) };
            AddField(fields, "Transaksi Penjualan", _transaksi);
            AddField(fields, "Tanggal Faktur", _tanggal);
            AddField(fields, "TIN / NPWP 16 digit Penjual", _sellerTin);
            AddField(fields, "SellerIDTKU / NITKU", _sellerTku);
            AddField(fields, "Kode Transaksi (TrxCode)", _trxCode);
            AddField(fields, "TIN / NPWP / NIK Pembeli", _buyerTin);
            AddField(fields, "Nama Pembeli", _buyerName);
            AddField(fields, "Alamat Pembeli", _buyerAddress);
            AddField(fields, "Email Pembeli", _buyerEmail);
            AddField(fields, "BuyerIDTKU", _buyerTku);
            AddField(fields, "Tarif PPN (%)", _vatRate);
            AddField(fields, "Tarif STLG (%)", _stlgRate);
            _grid.BackgroundColor = Color.White;
            _grid.Columns.Add("Kode", "Kode Barang");
            _grid.Columns.Add("Nama", "Barang / Jasa");
            _grid.Columns.Add("Qty", "Qty");
            _grid.Columns.Add("Harga", "Harga");
            _grid.Columns.Add("Diskon", "Diskon");
            _grid.Columns.Add("Dpp", "Subtotal / DPP awal");
            FlowLayoutPanel bottom = new() { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 10, 0, 0) };
            Button export = new() { Text = "Ekspor XML Coretax", Width = 170, Height = 36, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            export.Click += async (_, _) => await EksporAsync();
            bottom.Controls.Add(export);
            bottom.Controls.Add(_info);
            root.Controls.Add(title, 0, 0);
            root.Controls.Add(fields, 0, 1);
            root.Controls.Add(_grid, 0, 2);
            root.Controls.Add(bottom, 0, 3);
            Controls.Add(root);
        }

        private static void AddField(Control parent, string caption, Control input)
        {
            FlowLayoutPanel group = new() { FlowDirection = FlowDirection.TopDown, AutoSize = true, Margin = new Padding(5, 4, 12, 4) };
            group.Controls.Add(new Label { Text = caption, AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
            group.Controls.Add(input);
            parent.Controls.Add(group);
        }

        private async Task MuatTransaksiAsync()
        {
            try
            {
                var data = await _penjualanService.GetAllAsync();
                _transaksi.DataSource = data.Where(x => x.Status.Equals("Selesai", StringComparison.OrdinalIgnoreCase)).ToList();
                _transaksi.DisplayMember = nameof(Penjualan.NoTransaksi);
                _transaksi.ValueMember = nameof(Penjualan.Id);
                if (_transaksi.Items.Count == 0) _info.Text = "Belum ada transaksi berstatus Selesai.";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Gagal memuat transaksi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void TampilkanRincian()
        {
            if (_transaksi.SelectedItem is not Penjualan p) return;
            _tanggal.Value = p.Tanggal.Date;
            _grid.Rows.Clear();
            foreach (DetailPenjualan d in p.Detail)
                _grid.Rows.Add(d.KodeBarang, d.NamaBarang, d.Jumlah, d.Harga.ToString("N2"), d.Diskon.ToString("N2"), d.Subtotal.ToString("N2"));
            _info.Text = $"{p.NoTransaksi} | Pelanggan: {p.NamaPelanggan} | Total transaksi: {p.GrandTotal:N2}";
            _ = MuatIdentitasPelangganAsync(p);
        }

        private async Task MuatIdentitasPelangganAsync(Penjualan transaksi)
        {
            if (!transaksi.PelangganId.HasValue)
            {
                _info.Text = "Transaksi pelanggan umum: lengkapi identitas pembeli secara manual.";
                return;
            }

            try
            {
                List<Pelanggan> daftar = await _pelangganService.GetAllAsync();
                Pelanggan? pelanggan = daftar.FirstOrDefault(
                    item => item.Id == transaksi.PelangganId.Value);

                if (pelanggan is null)
                {
                    _info.Text = "Data pelanggan tidak ditemukan di Master Data Pelanggan.";
                    return;
                }

                _buyerTin.Text = pelanggan.NPWP;
                _buyerName.Text = pelanggan.NamaPelanggan;
                _buyerAddress.Text = string.Join(" ", new[] { pelanggan.Alamat, pelanggan.Kota }
                    .Where(value => !string.IsNullOrWhiteSpace(value)));
                _buyerEmail.Text = pelanggan.Email;
                _buyerTku.Text = pelanggan.BuyerIDTKU;

                _info.Text = string.IsNullOrWhiteSpace(pelanggan.BuyerIDTKU)
                    ? "Data pelanggan dimuat. Lengkapi BuyerIDTKU pada Master Data Pelanggan."
                    : "Identitas pembeli otomatis dimuat dari Master Data Pelanggan.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengambil identitas pelanggan: " + ex.Message,
                    "Data pelanggan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private async Task EksporAsync()
        {
            if (_transaksi.SelectedItem is not Penjualan p) { MessageBox.Show("Pilih transaksi penjualan terlebih dahulu."); return; }
            if (!decimal.TryParse(_vatRate.Text, out decimal vat) || !decimal.TryParse(_stlgRate.Text, out decimal stlg))
            { MessageBox.Show("Tarif PPN dan STLG harus berupa angka."); return; }
            using SaveFileDialog dialog = new() { Filter = "XML Coretax (*.xml)|*.xml", FileName = $"FakturPajak_{p.NoTransaksi}.xml", Title = "Simpan XML Faktur Pajak" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                FakturPajak faktur = new()
                {
                    PenjualanId = p.Id, NomorTransaksi = p.NoTransaksi, TanggalFaktur = _tanggal.Value.Date,
                    SellerTIN = _sellerTin.Text.Trim(), SellerIDTKU = _sellerTku.Text.Trim(),
                    BuyerTin = _buyerTin.Text.Trim(), BuyerName = _buyerName.Text.Trim(), BuyerAddress = _buyerAddress.Text.Trim(),
                    BuyerEmail = _buyerEmail.Text.Trim(), BuyerIDTKU = _buyerTku.Text.Trim(), TrxCode = _trxCode.Text.Trim(),
                    VATRate = vat, STLGRate = stlg,
                    Items = p.Detail.Select(d =>
                    {
                        decimal alokasiDiskonTransaksi = p.Subtotal > 0
                            ? Math.Round(p.Diskon * d.Subtotal / p.Subtotal, 2, MidpointRounding.AwayFromZero)
                            : 0m;
                        decimal totalDiskonBaris = d.Diskon + alokasiDiskonTransaksi;
                        decimal baseAmount = Math.Max(0m, d.Subtotal - totalDiskonBaris);
                        return new FakturPajakItem { Code = d.KodeBarang, Name = d.NamaBarang, Unit = d.Satuan,
                            Price = d.Harga, Qty = d.Jumlah, TotalDiscount = totalDiskonBaris, TaxBase = baseAmount,
                            OtherTaxBase = baseAmount, VATRate = vat, VAT = Math.Round(baseAmount * vat / 100m, 0, MidpointRounding.AwayFromZero),
                            STLGRate = stlg, STLG = Math.Round(baseAmount * stlg / 100m, 0, MidpointRounding.AwayFromZero) };
                    }).ToList()
                };
                Cursor = Cursors.WaitCursor;
                string path = await _fakturService.EksporXmlAsync(faktur, dialog.FileName);
                _info.Text = "XML berhasil dibuat. Belum diterbitkan/tervalidasi DJP.";
                MessageBox.Show("XML berhasil dibuat:\n" + path + "\n\nSilakan validasi melalui mekanisme Coretax DJP. File ini belum merupakan Faktur Pajak resmi.", "Ekspor XML selesai", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ekspor XML gagal", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { Cursor = Cursors.Default; }
        }
    }
}
