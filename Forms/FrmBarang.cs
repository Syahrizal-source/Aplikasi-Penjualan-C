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
    public sealed class FrmBarang : Form
    {

      private readonly KategoriService _kategoriService = new();

private readonly ComboBox _cmbKategori = new();

private List<Kategori> _daftarKategori = new();
        private readonly BarangService _barangService = new();

        private readonly DataGridView _grid = new();
        private readonly TextBox _txtCari = new();
        private readonly TextBox _txtKode = new();
        private readonly TextBox _txtNama = new();
        private readonly TextBox _txtSatuan = new();
        private readonly TextBox _txtHargaBeli = new();
        private readonly TextBox _txtHargaJual = new();
        private readonly TextBox _txtStok = new();
        private readonly TextBox _txtStokMinimum = new();

        private readonly Button _btnSimpan = new();
        private readonly Button _btnBaru = new();
        private readonly Button _btnNonaktifkan = new();
        private readonly Button _btnCari = new();
        private readonly Button _btnRefresh = new();

        private int? _barangTerpilihId;
        private bool _sedangMemuat;

        public FrmBarang()
        {
            Text = "Master Data Barang - Aplikasi Penjualan";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1150, 720);
            MinimumSize = new Size(950, 600);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9F);

            BuatTampilan();
            Shown += async (_, _) =>
{
    await MuatKategoriAsync();
    await MuatBarangAsync();
};
        }

        private void BuatTampilan()
        {
            var judul = new Label
            {
                Text = "MASTER DATA BARANG",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Top,
                Height = 55,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var panelUtama = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(20),
                BackColor = BackColor
            };

            panelUtama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            panelUtama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 205));

            panelUtama.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            panelUtama.Controls.Add(judul, 0, 0);

            var panelInput = BuatPanelInput();
            panelUtama.Controls.Add(panelInput, 0, 1);

            var panelTabel = BuatPanelTabel();
            panelUtama.Controls.Add(panelTabel, 0, 2);

            Controls.Add(panelUtama);
        }

        private Panel BuatPanelInput()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            var tabel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 3,
                Padding = new Padding(5)
            };

            tabel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tabel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tabel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tabel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            for (int i = 0; i < 3; i++)
            {
                tabel.RowStyles.Add(
    new RowStyle(SizeType.Absolute, 60));

tabel.RowStyles.Add(
    new RowStyle(SizeType.Absolute, 60));

tabel.RowStyles.Add(
    new RowStyle(SizeType.Absolute, 45));
            }

            AturInput(_txtKode, "Kode Barang", tabel, 0, 0);
            AturInput(_txtNama, "Nama Barang", tabel, 1, 0);
            AturInput(_txtSatuan, "Satuan", tabel, 2, 0);
            AturComboKategori(
    _cmbKategori,
    "Kategori",
    tabel,
    3,
    0);
            AturInput(_txtHargaBeli, "Harga Beli", tabel, 0, 1);
            AturInput(_txtHargaJual, "Harga Jual", tabel, 1, 1);
            AturInput(_txtStok, "Stok Awal", tabel, 2, 1);
            AturInput(_txtStokMinimum, "Stok Minimum", tabel, 3, 1);

            _txtSatuan.Text = "PCS";
            _txtStok.Text = "0";
            _txtStokMinimum.Text = "0";

            var panelTombol = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            _btnSimpan.Text = "Simpan";
            _btnBaru.Text = "Baru";
            _btnNonaktifkan.Text = "Nonaktifkan";

            AturTombol(_btnSimpan, Color.FromArgb(22, 163, 74));
            AturTombol(_btnBaru, Color.FromArgb(71, 85, 105));
            AturTombol(_btnNonaktifkan, Color.FromArgb(220, 38, 38));

            panelTombol.Controls.Add(_btnSimpan);
            panelTombol.Controls.Add(_btnBaru);
            panelTombol.Controls.Add(_btnNonaktifkan);

            tabel.Controls.Add(panelTombol, 0, 2);
            tabel.SetColumnSpan(panelTombol, 4);

            panel.Controls.Add(tabel);

            _btnSimpan.Click += async (_, _) => await SimpanAsync();
            _btnBaru.Click += (_, _) => BersihkanForm();
            _btnNonaktifkan.Click += async (_, _) => await NonaktifkanAsync();

            return panel;
        }

       private static void AturComboKategori(
    ComboBox combo,
    string label,
    TableLayoutPanel parent,
    int column,
    int row)
{
    var panel = new Panel
    {
        Dock = DockStyle.Fill,
        Padding = new Padding(4)
    };

    var lbl = new Label
    {
        Text = label,
        Dock = DockStyle.Top,
        Height = 22,
        ForeColor = Color.FromArgb(71, 85, 105),
        Font = new Font("Segoe UI", 9F)
    };

    combo.Dock = DockStyle.Top;
    combo.Height = 30;
    combo.Font = new Font("Segoe UI", 10F);
    combo.DropDownStyle = ComboBoxStyle.DropDownList;

    panel.Controls.Add(combo);
    panel.Controls.Add(lbl);

    parent.Controls.Add(panel, column, row);
}

        private static void AturInput(
    TextBox input,
    string label,
    TableLayoutPanel parent,
    int column,
    int row)
{
    var panel = new Panel
    {
        Dock = DockStyle.Fill,
        Padding = new Padding(4)
    };

    var lbl = new Label
    {
        Text = label,
        Dock = DockStyle.Top,
        Height = 22,
        ForeColor = Color.FromArgb(71, 85, 105),
        Font = new Font("Segoe UI", 9F)
    };

    input.Dock = DockStyle.Top;
    input.Height = 30;
    input.Font = new Font("Segoe UI", 10F);
    input.Margin = new Padding(0, 2, 0, 0);

    panel.Controls.Add(input);
    panel.Controls.Add(lbl);

    parent.Controls.Add(panel, column, row);
}

        private Panel BuatPanelTabel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 0, 0)
            };

            var panelAtas = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = Color.White
            };

            _txtCari.Width = 250;
            _txtCari.Location = new Point(10, 9);

            _btnCari.Text = "Cari";
            _btnRefresh.Text = "Refresh";

            AturTombol(_btnCari, Color.FromArgb(37, 99, 235));
            AturTombol(_btnRefresh, Color.FromArgb(71, 85, 105));

            _btnCari.Location = new Point(270, 5);
            _btnRefresh.Location = new Point(365, 5);

            panelAtas.Controls.Add(_txtCari);
            panelAtas.Controls.Add(_btnCari);
            panelAtas.Controls.Add(_btnRefresh);

            _grid.Dock = DockStyle.Fill;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.ReadOnly = true;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            _grid.RowHeadersVisible = false;

            _grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            _grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            _grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            _grid.EnableHeadersVisualStyles = false;
            _grid.RowTemplate.Height = 32;

            TambahKolom("Kode", "KodeBarang");
            TambahKolom("Nama Barang", "NamaBarang");
            TambahKolom("Kategori ID", "KategoriId");
            TambahKolom("Satuan", "Satuan");
            TambahKolom("Harga Beli", "HargaBeli");
            TambahKolom("Harga Jual", "HargaJual");
            TambahKolom("Stok", "Stok");
            TambahKolom("Status", "Aktif");

            _grid.SelectionChanged += Grid_SelectionChanged;

            _btnCari.Click += async (_, _) => await CariBarangAsync();
            _btnRefresh.Click += async (_, _) =>
            {
                _txtCari.Clear();
                await MuatBarangAsync();
            };

            panel.Controls.Add(_grid);
            panel.Controls.Add(panelAtas);

            return panel;
        }

        private void TambahKolom(string judul, string nama)
        {
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = judul,
                Name = nama,
                DataPropertyName = nama,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        private static void AturTombol(Button tombol, Color warna)
        {
            tombol.Width = 110;
            tombol.Height = 32;
            tombol.FlatStyle = FlatStyle.Flat;
            tombol.FlatAppearance.BorderSize = 0;
            tombol.BackColor = warna;
            tombol.ForeColor = Color.White;
            tombol.Cursor = Cursors.Hand;
        }

        private async Task MuatBarangAsync()
        {
            try
            {
                _sedangMemuat = true;

                List<Barang> daftar =
                    await _barangService.GetAllAsync();

                TampilkanBarang(daftar);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal membaca data barang:\n" + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _sedangMemuat = false;
            }
        }

        private async Task CariBarangAsync()
        {
            try
            {
                _sedangMemuat = true;

                List<Barang> daftar =
                    await _barangService.CariAsync(_txtCari.Text);

                TampilkanBarang(daftar);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kesalahan");
            }
            finally
            {
                _sedangMemuat = false;
            }
        }

        private async Task MuatKategoriAsync()
{
    _daftarKategori =
        await _kategoriService.GetAktifAsync();

    _cmbKategori.DataSource = null;
    _cmbKategori.DisplayMember = nameof(Kategori.NamaKategori);
    _cmbKategori.ValueMember = nameof(Kategori.Id);
    _cmbKategori.DataSource = _daftarKategori;

    _cmbKategori.SelectedIndex = -1;
}

        
private void TampilkanBarang(List<Barang> daftar)
{
    _grid.Rows.Clear();

    foreach (Barang barang in daftar)
    {
        Kategori? kategori = _daftarKategori
            .FirstOrDefault(x => x.Id == barang.KategoriId);

        string namaKategori = kategori?.NamaKategori
            ?? "Belum dikategorikan";

        int index = _grid.Rows.Add(
            barang.KodeBarang,
            barang.NamaBarang,
            namaKategori,
            barang.Satuan,
            barang.HargaBeli.ToString("N0"),
            barang.HargaJual.ToString("N0"),
            barang.Stok,
            barang.Aktif ? "Aktif" : "Nonaktif");

        _grid.Rows[index].Tag = barang;
    }
}


        private void Grid_SelectionChanged(
            object? sender,
            EventArgs e)
        {
            if (_sedangMemuat ||
                _grid.CurrentRow?.Tag is not Barang barang)
            {
                return;
            }

            _barangTerpilihId = barang.Id;

            _txtKode.Text = barang.KodeBarang;
            _txtNama.Text = barang.NamaBarang;
            _cmbKategori.SelectedValue = barang.KategoriId;
            _txtSatuan.Text = barang.Satuan;
            _txtHargaBeli.Text = barang.HargaBeli.ToString(
                CultureInfo.CurrentCulture);
            _txtHargaJual.Text = barang.HargaJual.ToString(
                CultureInfo.CurrentCulture);
            _txtStok.Text = barang.Stok.ToString();
            _txtStokMinimum.Text = barang.StokMinimum.ToString();

            _btnSimpan.Text = "Update";
            _btnNonaktifkan.Enabled = barang.Aktif;
        }

        private async Task SimpanAsync()
        {
            try
            {
                if (!decimal.TryParse(
                    _txtHargaBeli.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal hargaBeli))
                {
                    throw new ArgumentException(
                        "Harga beli tidak valid.");
                }

                if (!decimal.TryParse(
                    _txtHargaJual.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal hargaJual))
                {
                    throw new ArgumentException(
                        "Harga jual tidak valid.");
                }

                if (!int.TryParse(_txtStok.Text, out int stok))
                {
                    throw new ArgumentException(
                        "Stok tidak valid.");
                }

                if (!int.TryParse(
                    _txtStokMinimum.Text,
                    out int stokMinimum))
                {
                    throw new ArgumentException(
                        "Stok minimum tidak valid.");
                }

                if (_cmbKategori.SelectedValue is not int kategoriId)
{
    MessageBox.Show("Silakan pilih kategori barang.");
    return;
}

Barang barang = new()
{
    Id = _barangTerpilihId ?? 0,
    KodeBarang = _txtKode.Text,
    NamaBarang = _txtNama.Text,
    KategoriId = kategoriId,
    Satuan = _txtSatuan.Text,
    HargaBeli = hargaBeli,
    HargaJual = hargaJual,
    Stok = stok,
    StokMinimum = stokMinimum
};

                if (_barangTerpilihId.HasValue)
                {
                    await _barangService.UpdateAsync(barang);

                    MessageBox.Show(
                        "Data barang berhasil diperbarui.",
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    await _barangService.TambahAsync(barang);

                    MessageBox.Show(
                        "Barang berhasil ditambahkan.",
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                BersihkanForm();
                
                await MuatBarangAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Gagal menyimpan barang",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private async Task NonaktifkanAsync()
        {
            if (!_barangTerpilihId.HasValue)
            {
                MessageBox.Show("Pilih barang terlebih dahulu.");
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Apakah Anda yakin ingin menonaktifkan barang ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await _barangService.NonaktifkanAsync(
                    _barangTerpilihId.Value);

                MessageBox.Show("Barang berhasil dinonaktifkan.");

                BersihkanForm();
                await MuatBarangAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BersihkanForm()
        {
            _barangTerpilihId = null;

            _txtKode.Clear();
            _txtNama.Clear();
            _txtSatuan.Text = "PCS";
            _txtHargaBeli.Clear();
            _txtHargaJual.Clear();
            _txtStok.Text = "0";
            _txtStokMinimum.Text = "0";
            _cmbKategori.SelectedIndex = -1;
            _btnSimpan.Text = "Simpan";
            _btnNonaktifkan.Enabled = false;
            _grid.ClearSelection();
        }
    }
}
