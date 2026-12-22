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
    public sealed class FrmKategori : Form
    {
        private readonly KategoriService _service = new();

        private readonly TextBox _txtNama = new();
        private readonly TextBox _txtKeterangan = new();
        private readonly TextBox _txtCari = new();
        private readonly DataGridView _grid = new();

        private readonly Button _btnSimpan = new();
        private readonly Button _btnBaru = new();
        private readonly Button _btnNonaktifkan = new();

        private int? _selectedId;
        private List<Kategori> _daftar = new();

        public FrmKategori()
        {
            Text = "Master Kategori - Aplikasi Penjualan";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 600);
            MinimumSize = new Size(750, 450);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9F);

            BuatTampilan();

            Shown += async (_, _) => await MuatDataAsync();
        }

        private void BuatTampilan()
        {
            var utama = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(20)
            };

            utama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            utama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 145));

            utama.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            var judul = new Label
            {
                Text = "MASTER KATEGORI BARANG",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                TextAlign = ContentAlignment.MiddleLeft
            };

            utama.Controls.Add(judul, 0, 0);
            utama.Controls.Add(BuatPanelInput(), 0, 1);
            utama.Controls.Add(BuatPanelTabel(), 0, 2);

            Controls.Add(utama);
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
                ColumnCount = 2,
                RowCount = 3
            };

            tabel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            tabel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            tabel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            tabel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            tabel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            _txtNama.Dock = DockStyle.Fill;
            _txtKeterangan.Dock = DockStyle.Fill;

            tabel.Controls.Add(
                BuatInput("Nama Kategori", _txtNama), 0, 0);

            tabel.Controls.Add(
                BuatInput("Keterangan", _txtKeterangan), 1, 0);

            var tombol = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false
            };

            _btnSimpan.Text = "Simpan";
            _btnBaru.Text = "Baru";
            _btnNonaktifkan.Text = "Nonaktifkan";

            AturTombol(_btnSimpan, Color.FromArgb(22, 163, 74));
            AturTombol(_btnBaru, Color.FromArgb(71, 85, 105));
            AturTombol(_btnNonaktifkan, Color.FromArgb(220, 38, 38));

            tombol.Controls.Add(_btnSimpan);
            tombol.Controls.Add(_btnBaru);
            tombol.Controls.Add(_btnNonaktifkan);

            tabel.Controls.Add(tombol, 0, 2);
            tabel.SetColumnSpan(tombol, 2);

            panel.Controls.Add(tabel);

            _btnSimpan.Click += async (_, _) => await SimpanAsync();
            _btnBaru.Click += (_, _) => Bersihkan();
            _btnNonaktifkan.Click += async (_, _) =>
                await NonaktifkanAsync();

            return panel;
        }

        private static Control BuatInput(string label, TextBox input)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5)
            };

            var lbl = new Label
            {
                Text = label,
                Dock = DockStyle.Top,
                Height = 20
            };

            panel.Controls.Add(input);
            panel.Controls.Add(lbl);

            return panel;
        }

        private Panel BuatPanelTabel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 12, 0, 0),
                BackColor = Color.White
            };

            var atas = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                Padding = new Padding(8)
            };

            _txtCari.Width = 250;
            _txtCari.Location = new Point(8, 8);

            var btnCari = new Button
            {
                Text = "Cari",
                Location = new Point(270, 5)
            };

            var btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(365, 5)
            };

            AturTombol(btnCari, Color.FromArgb(37, 99, 235));
            AturTombol(btnRefresh, Color.FromArgb(71, 85, 105));

            btnCari.Click += (_, _) => TampilkanHasilCari();
            btnRefresh.Click += async (_, _) =>
            {
                _txtCari.Clear();
                await MuatDataAsync();
            };

            atas.Controls.Add(_txtCari);
            atas.Controls.Add(btnCari);
            atas.Controls.Add(btnRefresh);

            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.MultiSelect = false;
            _grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            _grid.RowHeadersVisible = false;

            _grid.Columns.Add("Id", "ID");
            _grid.Columns.Add("Nama", "Nama Kategori");
            _grid.Columns.Add("Keterangan", "Keterangan");
            _grid.Columns.Add("Status", "Status");

            _grid.Columns["Id"]!.FillWeight = 15;
            _grid.Columns["Nama"]!.FillWeight = 30;
            _grid.Columns["Keterangan"]!.FillWeight = 40;
            _grid.Columns["Status"]!.FillWeight = 15;

            _grid.SelectionChanged += (_, _) =>
            {
                if (_grid.CurrentRow?.Tag is Kategori kategori)
                {
                    _selectedId = kategori.Id;
                    _txtNama.Text = kategori.NamaKategori;
                    _txtKeterangan.Text = kategori.Keterangan;
                    _btnSimpan.Text = "Update";
                    _btnNonaktifkan.Enabled = kategori.Aktif;
                }
            };

            panel.Controls.Add(_grid);
            panel.Controls.Add(atas);

            return panel;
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

        private async Task MuatDataAsync()
        {
            try
            {
                _daftar = await _service.GetAllAsync();
                TampilkanData(_daftar);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal membaca kategori:\n" + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TampilkanData(List<Kategori> daftar)
        {
            _grid.Rows.Clear();

            foreach (Kategori kategori in daftar)
            {
                int index = _grid.Rows.Add(
                    kategori.Id,
                    kategori.NamaKategori,
                    kategori.Keterangan,
                    kategori.Aktif ? "Aktif" : "Nonaktif");

                _grid.Rows[index].Tag = kategori;
            }
        }

        private void TampilkanHasilCari()
        {
            string keyword = _txtCari.Text.Trim();

            List<Kategori> hasil = _daftar
                .Where(x =>
                    x.NamaKategori.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase) ||
                    x.Keterangan.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            TampilkanData(hasil);
        }

        private async Task SimpanAsync()
        {
            try
            {
                Kategori kategori = new()
                {
                    Id = _selectedId ?? 0,
                    NamaKategori = _txtNama.Text,
                    Keterangan = _txtKeterangan.Text
                };

                if (_selectedId.HasValue)
                {
                    await _service.UpdateAsync(kategori);

                    MessageBox.Show("Kategori berhasil diperbarui.");
                }
                else
                {
                    await _service.TambahAsync(kategori);

                    MessageBox.Show("Kategori berhasil ditambahkan.");
                }

                Bersihkan();
                await MuatDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Gagal menyimpan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private async Task NonaktifkanAsync()
        {
            if (!_selectedId.HasValue)
            {
                MessageBox.Show("Pilih kategori terlebih dahulu.");
                return;
            }

            DialogResult hasil = MessageBox.Show(
                "Nonaktifkan kategori yang dipilih?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await _service.NonaktifkanAsync(_selectedId.Value);

                MessageBox.Show("Kategori berhasil dinonaktifkan.");

                Bersihkan();
                await MuatDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kesalahan");
            }
        }

        private void Bersihkan()
        {
            _selectedId = null;
            _txtNama.Clear();
            _txtKeterangan.Clear();
            _btnSimpan.Text = "Simpan";
            _btnNonaktifkan.Enabled = false;
            _grid.ClearSelection();
        }
    }
}
