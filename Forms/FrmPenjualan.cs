using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AplikasiPenjualan.Models;
using AplikasiPenjualan.Services;

namespace AplikasiPenjualan.Forms
{
    public sealed class FrmPenjualan : Form
    {
        private readonly BarangService _barangService = new();
        private readonly PelangganService _pelangganService = new();
        private readonly PenjualanService _penjualanService = new();

        private readonly Color _navy = Color.FromArgb(23, 43, 77);
        private readonly Color _blue = Color.FromArgb(37, 99, 235);
        private readonly Color _background = Color.FromArgb(241, 245, 249);
        private readonly Color _green = Color.FromArgb(22, 163, 74);

        private readonly ComboBox _cmbPelanggan = new();
        private readonly ComboBox _cmbBarang = new();
        private readonly ComboBox _cmbMetode = new();

        private readonly NumericUpDown _nudJumlah = new();

        private readonly TextBox _txtDiskon = new();
        private readonly TextBox _txtBayar = new();

        private readonly DataGridView _grid = new();

        private readonly Label _lblNomor = new();
        private readonly Label _lblTanggal = new();
        private readonly Label _lblSubtotal = new();
        private readonly Label _lblGrandTotal = new();
        private readonly Label _lblKembalian = new();

        private readonly Button _btnTambah = new();
        private readonly Button _btnHapus = new();
        private readonly Button _btnSimpan = new();
        private readonly Button _btnBaru = new();

        private List<Barang> _barangAktif = new();
        private List<Pelanggan> _pelangganAktif = new();

        private readonly List<DetailPenjualan> _keranjang = new();

        private bool _sedangSimpan;

        private sealed class PilihanPelanggan
        {
            public int? Id { get; init; }

            public string Nama { get; init; } = string.Empty;
        }

        public FrmPenjualan()
        {
            Text = "Transaksi Penjualan";
            BackColor = _background;
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(850, 600);

            BuatTampilan();

            Shown += async (_, _) => await MuatReferensiAsync();
        }

        private void BuatTampilan()
        {
            var utama = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(5)
            };

            utama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            utama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 125));

            utama.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            utama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 190));

            var judul = new Label
            {
                Text = "TRANSAKSI PENJUALAN",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = _navy,
                TextAlign = ContentAlignment.MiddleLeft
            };

            utama.Controls.Add(judul, 0, 0);
            utama.Controls.Add(BuatPanelInformasi(), 0, 1);
            utama.Controls.Add(BuatPanelKeranjang(), 0, 2);
            utama.Controls.Add(BuatPanelPembayaran(), 0, 3);

            Controls.Add(utama);
        }

        private Panel BuatPanelInformasi()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var tabel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2
            };

            for (int i = 0; i < 4; i++)
            {
                tabel.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));
            }

            tabel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            tabel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            _lblNomor.Text = "Otomatis saat disimpan";
            _lblTanggal.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            TambahInfo(tabel, "Nomor Transaksi", _lblNomor, 0, 0);
            TambahInfo(tabel, "Tanggal", _lblTanggal, 1, 0);

            _cmbPelanggan.Dock = DockStyle.Top;
            _cmbPelanggan.DropDownStyle =
                ComboBoxStyle.DropDownList;

            TambahKontrol(
                tabel,
                "Pelanggan",
                _cmbPelanggan,
                2,
                0);

            _cmbBarang.Dock = DockStyle.Top;
            _cmbBarang.DropDownStyle =
                ComboBoxStyle.DropDownList;

            TambahKontrol(
                tabel,
                "Pilih Barang",
                _cmbBarang,
                0,
                1);

            _nudJumlah.Minimum = 1;
            _nudJumlah.Maximum = 100000;
            _nudJumlah.Value = 1;
            _nudJumlah.Width = 100;
            _nudJumlah.Dock = DockStyle.Top;

            TambahKontrol(
                tabel,
                "Jumlah",
                _nudJumlah,
                1,
                1);

            _btnTambah.Text = "+ Tambah Barang";
            AturTombol(_btnTambah, _blue);
            _btnTambah.Width = 145;
            _btnTambah.Margin = new Padding(5, 20, 5, 0);

            _btnTambah.Click += (_, _) => TambahBarang();

            var panelTombol = new Panel
            {
                Dock = DockStyle.Fill
            };

            panelTombol.Controls.Add(_btnTambah);

            tabel.Controls.Add(panelTombol, 2, 1);

            var info = new Label
            {
                Text = "Pilih barang dan jumlah untuk menambah keranjang.",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(100, 116, 139),
                TextAlign = ContentAlignment.MiddleLeft
            };

            tabel.Controls.Add(info, 3, 1);

            panel.Controls.Add(tabel);

            return panel;
        }

        private static void TambahInfo(
            TableLayoutPanel parent,
            string judul,
            Label nilai,
            int kolom,
            int baris)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5)
            };

            var label = new Label
            {
                Text = judul,
                Dock = DockStyle.Top,
                Height = 20,
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            nilai.Dock = DockStyle.Top;
            nilai.Height = 28;
            nilai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nilai.ForeColor = Color.FromArgb(30, 41, 59);

            panel.Controls.Add(nilai);
            panel.Controls.Add(label);

            parent.Controls.Add(panel, kolom, baris);
        }

        private static void TambahKontrol(
            TableLayoutPanel parent,
            string judul,
            Control kontrol,
            int kolom,
            int baris)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5)
            };

            var label = new Label
            {
                Text = judul,
                Dock = DockStyle.Top,
                Height = 20,
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            kontrol.Dock = DockStyle.Top;

            panel.Controls.Add(kontrol);
            panel.Controls.Add(label);

            parent.Controls.Add(panel, kolom, baris);
        }

        private Panel BuatPanelKeranjang()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            var atas = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38
            };

            var judul = new Label
            {
                Text = "DAFTAR BARANG PENJUALAN",
                Dock = DockStyle.Left,
                Width = 300,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _navy,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _btnHapus.Text = "Hapus Item";
            AturTombol(
                _btnHapus,
                Color.FromArgb(220, 38, 38));

            _btnHapus.Dock = DockStyle.Right;
            _btnHapus.Width = 110;

            _btnHapus.Click += (_, _) => HapusBarang();

            atas.Controls.Add(_btnHapus);
            atas.Controls.Add(judul);

            _grid.Dock = DockStyle.Fill;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.ReadOnly = true;
            _grid.MultiSelect = false;
            _grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            _grid.RowHeadersVisible = false;
            _grid.RowTemplate.Height = 30;
            _grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            _grid.ColumnHeadersHeight = 36;
            _grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersDefaultCellStyle.BackColor = _navy;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            _grid.Columns.Add("Kode", "Kode Barang");
            _grid.Columns.Add("Nama", "Nama Barang");
            _grid.Columns.Add("Jumlah", "Jumlah");
            _grid.Columns.Add("Satuan", "Satuan");
            _grid.Columns.Add("Harga", "Harga");
            _grid.Columns.Add("Subtotal", "Subtotal");

            _grid.Columns["Kode"]!.FillWeight = 18;
            _grid.Columns["Nama"]!.FillWeight = 30;
            _grid.Columns["Jumlah"]!.FillWeight = 12;
            _grid.Columns["Satuan"]!.FillWeight = 12;
            _grid.Columns["Harga"]!.FillWeight = 18;
            _grid.Columns["Subtotal"]!.FillWeight = 20;

            panel.Controls.Add(_grid);
            panel.Controls.Add(atas);

            return panel;
        }

        private Panel BuatPanelPembayaran()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 55));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 45));

            var panelTotal = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5)
            };

            _lblSubtotal.Text = "Rp0";
            _lblGrandTotal.Text = "Rp0";
            _lblKembalian.Text = "Rp0";

            TambahBarisTotal(
                panelTotal,
                "Subtotal",
                _lblSubtotal,
                0);

            var panelDiskon = new Panel
            {
                Dock = DockStyle.Top,
                Height = 43
            };

            var lblDiskon = new Label
            {
                Text = "Diskon (Rp)",
                Dock = DockStyle.Left,
                Width = 110,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _txtDiskon.Text = "0";
            _txtDiskon.Width = 150;
            _txtDiskon.Location = new Point(115, 5);

            _txtDiskon.TextChanged += (_, _) => HitungTotal();

            panelDiskon.Controls.Add(_txtDiskon);
            panelDiskon.Controls.Add(lblDiskon);

            panelTotal.Controls.Add(panelDiskon);

            TambahBarisTotal(
                panelTotal,
                "GRAND TOTAL",
                _lblGrandTotal,
                43);

            var panelBayar = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 0, 5, 0)
            };

            var lblMetode = new Label
            {
                Text = "Metode Pembayaran",
                Location = new Point(5, 0),
                Width = 140,
                Height = 20
            };

            _cmbMetode.DropDownStyle =
                ComboBoxStyle.DropDownList;

            _cmbMetode.Items.Add("Tunai");
            _cmbMetode.Items.Add("Transfer");
            _cmbMetode.SelectedIndex = 0;
            _cmbMetode.Location = new Point(5, 22);
            _cmbMetode.Width = 150;

            var lblBayar = new Label
            {
                Text = "Jumlah Bayar (Rp)",
                Location = new Point(175, 0),
                Width = 150,
                Height = 20
            };

            _txtBayar.Text = "0";
            _txtBayar.Location = new Point(175, 22);
            _txtBayar.Width = 160;

            _txtBayar.TextChanged += (_, _) => HitungTotal();

            _lblKembalian.Location = new Point(175, 63);
            _lblKembalian.Width = 200;
            _lblKembalian.Height = 30;
            _lblKembalian.Font =
                new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblKembalian.ForeColor = _green;

            var lblKembali = new Label
            {
                Text = "Kembalian",
                Location = new Point(5, 63),
                Width = 150,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _btnSimpan.Text = "Simpan Transaksi";
            AturTombol(_btnSimpan, _green);
            _btnSimpan.Width = 150;
            _btnSimpan.Location = new Point(5, 105);

            _btnSimpan.Click += async (_, _) =>
                await SimpanTransaksiAsync();

            _btnBaru.Text = "Transaksi Baru";
            AturTombol(
                _btnBaru,
                Color.FromArgb(71, 85, 105));

            _btnBaru.Width = 125;
            _btnBaru.Location = new Point(165, 105);

            _btnBaru.Click += (_, _) => BersihkanTransaksi();

            panelBayar.Controls.Add(lblMetode);
            panelBayar.Controls.Add(_cmbMetode);
            panelBayar.Controls.Add(lblBayar);
            panelBayar.Controls.Add(_txtBayar);
            panelBayar.Controls.Add(lblKembali);
            panelBayar.Controls.Add(_lblKembalian);
            panelBayar.Controls.Add(_btnSimpan);
            panelBayar.Controls.Add(_btnBaru);

            layout.Controls.Add(panelTotal, 0, 0);
            layout.Controls.Add(panelBayar, 1, 0);

            panel.Controls.Add(layout);

            return panel;
        }

        private static void TambahBarisTotal(
            Panel parent,
            string judul,
            Label nilai,
            int posisi)
        {
            var baris = new Panel
            {
                Dock = DockStyle.Top,
                Height = 43
            };

            var lbl = new Label
            {
                Text = judul,
                Dock = DockStyle.Left,
                Width = 130,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            nilai.Dock = DockStyle.Fill;
            nilai.TextAlign = ContentAlignment.MiddleRight;
            nilai.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            nilai.ForeColor = Color.FromArgb(30, 41, 59);

            baris.Controls.Add(nilai);
            baris.Controls.Add(lbl);

            parent.Controls.Add(baris);
            parent.Controls.SetChildIndex(baris, 0);
        }

        private static void AturTombol(
            Button tombol,
            Color warna)
        {
            tombol.Height = 34;
            tombol.FlatStyle = FlatStyle.Flat;
            tombol.FlatAppearance.BorderSize = 0;
            tombol.BackColor = warna;
            tombol.ForeColor = Color.White;
            tombol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tombol.Cursor = Cursors.Hand;
        }

        private async Task MuatReferensiAsync()
        {
            try
            {
                _barangAktif = (await _barangService.GetAllAsync())
                    .Where(x => x.Aktif)
                    .ToList();

                _pelangganAktif =
                    await _pelangganService.GetAktifAsync();

                _cmbBarang.DataSource = null;
                _cmbBarang.DisplayMember =
                    nameof(Barang.NamaBarang);
                _cmbBarang.ValueMember =
                    nameof(Barang.Id);
                _cmbBarang.DataSource = _barangAktif;

                List<PilihanPelanggan> pilihan = new()
                {
                    new PilihanPelanggan
                    {
                        Id = null,
                        Nama = "Pelanggan Umum"
                    }
                };

                pilihan.AddRange(
                    _pelangganAktif.Select(x =>
                        new PilihanPelanggan
                        {
                            Id = x.Id,
                            Nama = x.NamaPelanggan
                        }));

                _cmbPelanggan.DataSource = pilihan;
                _cmbPelanggan.DisplayMember =
                    nameof(PilihanPelanggan.Nama);

                _cmbPelanggan.SelectedIndex = 0;

                _lblTanggal.Text =
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                HitungTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat barang atau pelanggan:\n" +
                    ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TambahBarang()
        {
            if (_cmbBarang.SelectedItem is not Barang barang)
            {
                MessageBox.Show("Belum ada barang yang dipilih.");
                return;
            }

            int jumlah = decimal.ToInt32(_nudJumlah.Value);

            DetailPenjualan? detailLama =
                _keranjang.FirstOrDefault(
                    x => x.BarangId == barang.Id);

            int jumlahBaru =
                (detailLama?.Jumlah ?? 0) + jumlah;

            if (jumlahBaru > barang.Stok)
            {
                MessageBox.Show(
                    $"Stok {barang.NamaBarang} tidak mencukupi.\n" +
                    $"Stok tersedia: {barang.Stok}.",
                    "Stok tidak mencukupi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (detailLama is null)
            {
                _keranjang.Add(new DetailPenjualan
                {
                    Id = _keranjang.Count + 1,
                    BarangId = barang.Id,
                    KodeBarang = barang.KodeBarang,
                    NamaBarang = barang.NamaBarang,
                    Satuan = barang.Satuan,
                    Jumlah = jumlah,
                    Harga = barang.HargaJual,
                    Diskon = 0,
                    Subtotal = barang.HargaJual * jumlah
                });
            }
            else
            {
                detailLama.Jumlah = jumlahBaru;
                detailLama.Subtotal =
                    detailLama.Harga * jumlahBaru;
            }

            TampilkanKeranjang();

            _nudJumlah.Value = 1;
        }

        private void HapusBarang()
        {
            if (_grid.CurrentRow?.Tag is not DetailPenjualan detail)
            {
                MessageBox.Show("Pilih barang yang ingin dihapus.");
                return;
            }

            _keranjang.Remove(detail);

            TampilkanKeranjang();
        }

        private void TampilkanKeranjang()
        {
            _grid.Rows.Clear();

            foreach (DetailPenjualan detail in _keranjang)
            {
                int index = _grid.Rows.Add(
                    detail.KodeBarang,
                    detail.NamaBarang,
                    detail.Jumlah,
                    detail.Satuan,
                    detail.Harga.ToString("N0"),
                    detail.Subtotal.ToString("N0"));

                _grid.Rows[index].Tag = detail;
            }

            HitungTotal();
        }

        private static decimal BacaAngka(string nilai)
        {
            if (decimal.TryParse(
                nilai,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal hasil))
            {
                return hasil;
            }

            if (decimal.TryParse(
                nilai,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out hasil))
            {
                return hasil;
            }

            return 0;
        }

        private void HitungTotal()
        {
            decimal subtotal = _keranjang.Sum(x => x.Subtotal);
            decimal diskon = BacaAngka(_txtDiskon.Text);
            decimal bayar = BacaAngka(_txtBayar.Text);

            if (diskon < 0)
            {
                diskon = 0;
            }

            decimal grandTotal = Math.Max(0, subtotal - diskon);

            decimal kembalian = Math.Max(0, bayar - grandTotal);

            _lblSubtotal.Text = "Rp" + subtotal.ToString("N0");
            _lblGrandTotal.Text = "Rp" + grandTotal.ToString("N0");
            _lblKembalian.Text = "Rp" + kembalian.ToString("N0");
        }

        private async Task SimpanTransaksiAsync()
        {
            if (_sedangSimpan)
            {
                return;
            }

            if (_keranjang.Count == 0)
            {
                MessageBox.Show("Keranjang penjualan masih kosong.");
                return;
            }

            decimal subtotal = _keranjang.Sum(x => x.Subtotal);
            decimal diskon = BacaAngka(_txtDiskon.Text);
            decimal bayar = BacaAngka(_txtBayar.Text);

            if (diskon < 0 || diskon > subtotal)
            {
                MessageBox.Show("Diskon tidak valid.");
                return;
            }

            decimal grandTotal = subtotal - diskon;

            if (bayar < grandTotal)
            {
                MessageBox.Show(
                    "Jumlah pembayaran belum mencukupi.",
                    "Pembayaran",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            PilihanPelanggan? pilihan =
                _cmbPelanggan.SelectedItem as PilihanPelanggan;

            Penjualan permintaan = new()
            {
                PelangganId = pilihan?.Id,
                Diskon = diskon,
                JumlahBayar = bayar,
                MetodePembayaran =
                    _cmbMetode.SelectedItem?.ToString() ?? "Tunai",
                Detail = _keranjang.Select(x =>
                    new DetailPenjualan
                    {
                        BarangId = x.BarangId,
                        Jumlah = x.Jumlah
                    }).ToList()
            };

            try
            {
                _sedangSimpan = true;
                _btnSimpan.Enabled = false;

                Penjualan transaksi =
                    await _penjualanService.SimpanAsync(permintaan);

                MessageBox.Show(
                    "Transaksi berhasil disimpan.\n\n" +
                    $"Nomor: {transaksi.NoTransaksi}\n" +
                    $"Pelanggan: {transaksi.NamaPelanggan}\n" +
                    $"Total: Rp{transaksi.GrandTotal:N0}\n" +
                    $"Bayar: Rp{transaksi.JumlahBayar:N0}\n" +
                    $"Kembalian: Rp{transaksi.Kembalian:N0}",
                    "Transaksi berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                BersihkanTransaksi();

                await MuatReferensiAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Transaksi gagal disimpan.\n\n" +
                    ex.Message,
                    "Kesalahan transaksi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _sedangSimpan = false;
                _btnSimpan.Enabled = true;
            }
        }

        private void BersihkanTransaksi()
        {
            _keranjang.Clear();

            _grid.Rows.Clear();

            _txtDiskon.Text = "0";
            _txtBayar.Text = "0";

            _nudJumlah.Value = 1;

            _cmbMetode.SelectedIndex = 0;

            _cmbPelanggan.SelectedIndex = 0;

            _lblNomor.Text = "Otomatis saat disimpan";

            _lblTanggal.Text =
                DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            HitungTotal();
        }
    }
}