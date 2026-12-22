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
    public sealed class FrmPelanggan : Form
    {
        private readonly PelangganService _service = new();

        private readonly TextBox _txtKode = new();
        private readonly TextBox _txtNama = new();
        private readonly TextBox _txtTelepon = new();
        private readonly TextBox _txtEmail = new();
        private readonly TextBox _txtAlamat = new();
        private readonly TextBox _txtKota = new();
        private readonly TextBox _txtNpwp = new();
        private readonly TextBox _txtJenisIdentitas = new() { Text = "TIN" };
        private readonly TextBox _txtNomorDokumen = new();
        private readonly TextBox _txtBuyerIdTku = new();
        private readonly TextBox _txtCari = new();

        private readonly DataGridView _grid = new();

        private readonly Button _btnSimpan = new();
        private readonly Button _btnBaru = new();
        private readonly Button _btnNonaktifkan = new();
        private readonly Button _btnCari = new();
        private readonly Button _btnRefresh = new();

        private readonly Label _lblJumlah = new();

        private int? _selectedId;
        private bool _sedangMemuat;

        private readonly Color _navy =
            Color.FromArgb(23, 43, 77);

        private readonly Color _blue =
            Color.FromArgb(37, 99, 235);

        public FrmPelanggan()
        {
            Text = "Master Data Pelanggan";
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(850, 550);

            BuatTampilan();

            Shown += async (_, _) => await MuatDataAsync();
        }

        private void BuatTampilan()
        {
            var utama = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(6)
            };

            utama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            utama.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 330));

            utama.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            var judul = new Label
            {
                Text = "MASTER DATA PELANGGAN",
                Dock = DockStyle.Fill,
                Font = new Font(
                    "Segoe UI",
                    19F,
                    FontStyle.Bold),
                ForeColor = _navy,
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
                ColumnCount = 3,
                RowCount = 3
            };

            tabel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            tabel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            tabel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34F));

            tabel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 58));

            tabel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 58));

            tabel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            AturInput(
                _txtKode,
                "Kode Pelanggan",
                tabel,
                0,
                0);

            AturInput(
                _txtNama,
                "Nama Pelanggan",
                tabel,
                1,
                0);

            AturInput(
                _txtTelepon,
                "Nomor Telepon",
                tabel,
                2,
                0);

            AturInput(
                _txtEmail,
                "Email",
                tabel,
                0,
                1);

            AturInput(
                _txtKota,
                "Kota",
                tabel,
                1,
                1);

            AturInput(
                _txtAlamat,
                "Alamat",
                tabel,
                2,
                1);

            var tombol = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(2, 5, 0, 0)
            };

            _btnSimpan.Text = "Simpan";
            _btnBaru.Text = "Baru";
            _btnNonaktifkan.Text = "Nonaktifkan";

            AturTombol(
                _btnSimpan,
                Color.FromArgb(22, 163, 74));

            AturTombol(
                _btnBaru,
                Color.FromArgb(71, 85, 105));

            AturTombol(
                _btnNonaktifkan,
                Color.FromArgb(220, 38, 38));

            _btnNonaktifkan.Enabled = false;

            tombol.Controls.Add(_btnSimpan);
            tombol.Controls.Add(_btnBaru);
            tombol.Controls.Add(_btnNonaktifkan);

            tabel.Controls.Add(tombol, 0, 4);
            tabel.SetColumnSpan(tombol, 3);

            _btnSimpan.Click += async (_, _) =>
                await SimpanAsync();

            _btnBaru.Click += (_, _) => BersihkanForm();

            _btnNonaktifkan.Click += async (_, _) =>
                await NonaktifkanAsync();

            panel.Controls.Add(tabel);

            return panel;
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
                Padding = new Padding(5)
            };

            var lbl = new Label
            {
                Text = label,
                Dock = DockStyle.Top,
                Height = 22,
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            input.Dock = DockStyle.Top;
            input.Font = new Font("Segoe UI", 10F);
            input.Height = 30;

            panel.Controls.Add(input);
            panel.Controls.Add(lbl);

            parent.Controls.Add(panel, column, row);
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
                Height = 55,
                Padding = new Padding(8)
            };

            _txtCari.Width = 260;
            _txtCari.Location = new Point(8, 10);
            _txtCari.Font = new Font("Segoe UI", 10F);

            _btnCari.Text = "Cari";
            _btnRefresh.Text = "Refresh";

            AturTombol(_btnCari, _blue);
            AturTombol(
                _btnRefresh,
                Color.FromArgb(71, 85, 105));

            _btnCari.Location = new Point(280, 6);
            _btnRefresh.Location = new Point(395, 6);

            _lblJumlah.Text = "Jumlah pelanggan: 0";
            _lblJumlah.AutoSize = true;
            _lblJumlah.ForeColor = Color.FromArgb(71, 85, 105);
            _lblJumlah.Location = new Point(530, 15);

            atas.Controls.Add(_txtCari);
            atas.Controls.Add(_btnCari);
            atas.Controls.Add(_btnRefresh);
            atas.Controls.Add(_lblJumlah);

            _grid.Dock = DockStyle.Fill;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.ReadOnly = true;
            _grid.MultiSelect = false;
            _grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            _grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            _grid.RowHeadersVisible = false;
            _grid.RowTemplate.Height = 32;

            _grid.ColumnHeadersHeight = 38;
            _grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            _grid.ColumnHeadersDefaultCellStyle.BackColor = _navy;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            _grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            _grid.EnableHeadersVisualStyles = false;

            TambahKolom("Kode", "KodePelanggan");
            TambahKolom("Nama Pelanggan", "NamaPelanggan");
            TambahKolom("Telepon", "NoTelepon");
            TambahKolom("Email", "Email");
            TambahKolom("Kota", "Kota");
            TambahKolom("Status", "Aktif");

            _grid.SelectionChanged += Grid_SelectionChanged;

            _btnCari.Click += async (_, _) =>
                await CariAsync();

            _btnRefresh.Click += async (_, _) =>
            {
                _txtCari.Clear();
                await MuatDataAsync();
            };

            panel.Controls.Add(_grid);
            panel.Controls.Add(atas);

            return panel;
        }

        private void TambahKolom(
            string judul,
            string nama)
        {
            _grid.Columns.Add(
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
            tombol.Width = 110;
            tombol.Height = 32;
            tombol.FlatStyle = FlatStyle.Flat;
            tombol.FlatAppearance.BorderSize = 0;
            tombol.BackColor = warna;
            tombol.ForeColor = Color.White;
            tombol.Cursor = Cursors.Hand;
            tombol.Font = new Font("Segoe UI", 9F);
        }

        private async Task MuatDataAsync()
        {
            try
            {
                _sedangMemuat = true;

                List<Pelanggan> daftar =
                    await _service.GetAllAsync();

                TampilkanData(daftar);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal membaca data pelanggan:\n" +
                    ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _sedangMemuat = false;
            }
        }

        private async Task CariAsync()
        {
            try
            {
                _sedangMemuat = true;

                List<Pelanggan> daftar =
                    await _service.CariAsync(_txtCari.Text);

                TampilkanData(daftar);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _sedangMemuat = false;
            }
        }

        private void TampilkanData(List<Pelanggan> daftar)
        {
            _grid.Rows.Clear();

            foreach (Pelanggan pelanggan in daftar)
            {
                int index = _grid.Rows.Add(
                    pelanggan.KodePelanggan,
                    pelanggan.NamaPelanggan,
                    pelanggan.NoTelepon,
                    pelanggan.Email,
                    pelanggan.Kota,
                    pelanggan.Aktif ? "Aktif" : "Nonaktif");

                _grid.Rows[index].Tag = pelanggan;
            }

            _lblJumlah.Text =
                $"Jumlah pelanggan: {daftar.Count}";
        }

        private void Grid_SelectionChanged(
            object? sender,
            EventArgs e)
        {
            if (_sedangMemuat ||
                _grid.CurrentRow?.Tag is not Pelanggan pelanggan)
            {
                return;
            }

            _selectedId = pelanggan.Id;

            _txtKode.Text = pelanggan.KodePelanggan;
            _txtNama.Text = pelanggan.NamaPelanggan;
            _txtTelepon.Text = pelanggan.NoTelepon;
            _txtEmail.Text = pelanggan.Email;
            _txtAlamat.Text = pelanggan.Alamat;
            _txtKota.Text = pelanggan.Kota;

            _btnSimpan.Text = "Update";
            _btnNonaktifkan.Enabled = pelanggan.Aktif;
        }

        private async Task SimpanAsync()
        {
            try
            {
                Pelanggan pelanggan = new()
                {
                    Id = _selectedId ?? 0,
                    KodePelanggan = _txtKode.Text,
                    NamaPelanggan = _txtNama.Text,
                    NoTelepon = _txtTelepon.Text,
                    Email = _txtEmail.Text,
                    Alamat = _txtAlamat.Text,
                    Kota = _txtKota.Text
                };

                if (_selectedId.HasValue)
                {
                    await _service.UpdateAsync(pelanggan);

                    MessageBox.Show(
                        "Data pelanggan berhasil diperbarui.",
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    await _service.TambahAsync(pelanggan);

                    MessageBox.Show(
                        "Pelanggan berhasil ditambahkan.",
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                BersihkanForm();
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
                MessageBox.Show(
                    "Pilih pelanggan terlebih dahulu.");

                return;
            }

            DialogResult hasil = MessageBox.Show(
                "Apakah Anda yakin ingin menonaktifkan pelanggan ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await _service.NonaktifkanAsync(
                    _selectedId.Value);

                MessageBox.Show(
                    "Pelanggan berhasil dinonaktifkan.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                BersihkanForm();
                await MuatDataAsync();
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
            _selectedId = null;

            _txtKode.Clear();
            _txtNama.Clear();
            _txtTelepon.Clear();
            _txtEmail.Clear();
            _txtAlamat.Clear();
            _txtKota.Clear();

            _btnSimpan.Text = "Simpan";
            _btnNonaktifkan.Enabled = false;

            _grid.ClearSelection();
        }
    }
}
