using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AplikasiPenjualan.Data;
using AplikasiPenjualan.Models;

namespace AplikasiPenjualan.Services
{
    public sealed class PenjualanService
    {
        private const string PenjualanFile = "penjualan.json";
        private const string BarangFile = "barang.json";
        private const string PelangganFile = "pelanggan.json";

        private static readonly SemaphoreSlim TransactionLock = new(1, 1);

        // Mengambil seluruh riwayat penjualan
        public async Task<List<Penjualan>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            List<Penjualan> daftar =
                await JsonDatabase.ReadListAsync<Penjualan>(
                    PenjualanFile,
                    cancellationToken);

            return daftar
                .OrderByDescending(x => x.Tanggal)
                .ThenByDescending(x => x.Id)
                .ToList();
        }

        // Mengambil transaksi berdasarkan ID
        public async Task<Penjualan?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            List<Penjualan> daftar =
                await JsonDatabase.ReadListAsync<Penjualan>(
                    PenjualanFile,
                    cancellationToken);

            return daftar.FirstOrDefault(x => x.Id == id);
        }

        // Mengambil transaksi berdasarkan nomor transaksi
        public async Task<Penjualan?> GetByNomorAsync(
            string nomor,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(nomor))
            {
                return null;
            }

            List<Penjualan> daftar =
                await JsonDatabase.ReadListAsync<Penjualan>(
                    PenjualanFile,
                    cancellationToken);

            return daftar.FirstOrDefault(x =>
                string.Equals(
                    x.NoTransaksi,
                    nomor.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        // Mencari transaksi
        public async Task<List<Penjualan>> CariAsync(
            string kataKunci,
            CancellationToken cancellationToken = default)
        {
            List<Penjualan> daftar = await GetAllAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(kataKunci))
            {
                return daftar;
            }

            string keyword = kataKunci.Trim();

            return daftar.Where(x =>
                x.NoTransaksi.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                x.NamaPelanggan.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                x.Status.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        // Menyimpan transaksi sekaligus memperbarui stok
        public async Task<Penjualan> SimpanAsync(
            Penjualan permintaan,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(permintaan);

            await TransactionLock.WaitAsync(cancellationToken);

            try
            {
                ValidasiPermintaan(permintaan);

                // Membaca kondisi barang terbaru
                List<Barang> daftarBarang =
                    await JsonDatabase.ReadListAsync<Barang>(
                        BarangFile,
                        cancellationToken);

                // Simpan salinan sebelum stok diubah
                List<Barang> stokSebelum =
                    daftarBarang.Select(x => new Barang
                    {
                        Id = x.Id,
                        KodeBarang = x.KodeBarang,
                        NamaBarang = x.NamaBarang,
                        KategoriId = x.KategoriId,
                        Satuan = x.Satuan,
                        HargaBeli = x.HargaBeli,
                        HargaJual = x.HargaJual,
                        Stok = x.Stok,
                        StokMinimum = x.StokMinimum,
                        Aktif = x.Aktif,
                        DibuatPada = x.DibuatPada,
                        DiubahPada = x.DiubahPada
                    }).ToList();

                // Membaca pelanggan jika dipilih
                string namaPelanggan = "Umum";

                if (permintaan.PelangganId.HasValue)
                {
                    List<Pelanggan> daftarPelanggan =
                        await JsonDatabase.ReadListAsync<Pelanggan>(
                            PelangganFile,
                            cancellationToken);

                    Pelanggan? pelanggan =
                        daftarPelanggan.FirstOrDefault(x =>
                            x.Id == permintaan.PelangganId.Value);

                    if (pelanggan is null || !pelanggan.Aktif)
                    {
                        throw new InvalidOperationException(
                            "Pelanggan tidak ditemukan atau sudah nonaktif.");
                    }

                    namaPelanggan = pelanggan.NamaPelanggan;
                }

                // Membaca transaksi lama
                List<Penjualan> daftarPenjualan =
                    await JsonDatabase.ReadListAsync<Penjualan>(
                        PenjualanFile,
                        cancellationToken);

                // Nomor transaksi otomatis
                DateTime tanggal = DateTime.Now;

                string prefix =
                    "TRX-" + tanggal.ToString("yyyyMMdd") + "-";

                int nomorUrut = daftarPenjualan
                    .Where(x => x.NoTransaksi.StartsWith(
                        prefix,
                        StringComparison.OrdinalIgnoreCase))
                    .Select(x =>
                    {
                        string nomor = x.NoTransaksi[prefix.Length..];

                        return int.TryParse(nomor, out int hasil)
                            ? hasil
                            : 0;
                    })
                    .DefaultIfEmpty(0)
                    .Max() + 1;

                string nomorTransaksi =
                    prefix + nomorUrut.ToString("D4");

                // Validasi barang dan hitung ulang menggunakan
                // harga jual terbaru dari Master Barang
                List<DetailPenjualan> detailFinal = new();

                decimal subtotal = 0;

                foreach (DetailPenjualan detailInput in permintaan.Detail)
                {
                    Barang? barang = daftarBarang.FirstOrDefault(
                        x => x.Id == detailInput.BarangId);

                    if (barang is null || !barang.Aktif)
                    {
                        throw new InvalidOperationException(
                            $"Barang ID {detailInput.BarangId} tidak ditemukan atau nonaktif.");
                    }

                    if (detailInput.Jumlah <= 0)
                    {
                        throw new InvalidOperationException(
                            $"Jumlah barang {barang.NamaBarang} harus lebih dari nol.");
                    }

                    if (barang.Stok < detailInput.Jumlah)
                    {
                        throw new InvalidOperationException(
                            $"Stok {barang.NamaBarang} tidak mencukupi. " +
                            $"Stok tersedia: {barang.Stok}.");
                    }

                    // Satu barang tidak boleh dimasukkan dua kali
                    if (detailFinal.Any(x => x.BarangId == barang.Id))
                    {
                        throw new InvalidOperationException(
                            $"Barang {barang.NamaBarang} tercatat lebih dari sekali.");
                    }

                    decimal nilaiSubtotal =
                        barang.HargaJual * detailInput.Jumlah;

                    DetailPenjualan detail = new()
                    {
                        Id = detailFinal.Count + 1,
                        BarangId = barang.Id,
                        KodeBarang = barang.KodeBarang,
                        NamaBarang = barang.NamaBarang,
                        Satuan = barang.Satuan,
                        Jumlah = detailInput.Jumlah,
                        Harga = barang.HargaJual,
                        Diskon = 0,
                        Subtotal = nilaiSubtotal
                    };

                    detailFinal.Add(detail);

                    subtotal += nilaiSubtotal;
                }

                decimal diskon = permintaan.Diskon;

                if (diskon < 0 || diskon > subtotal)
                {
                    throw new InvalidOperationException(
                        "Diskon tidak valid.");
                }

                decimal grandTotal = subtotal - diskon;

                if (permintaan.JumlahBayar < grandTotal)
                {
                    throw new InvalidOperationException(
                        "Jumlah pembayaran belum mencukupi.");
                }

                // Membuat transaksi final
                Penjualan transaksi = new()
                {
                    Id = daftarPenjualan.Count == 0
                        ? 1
                        : daftarPenjualan.Max(x => x.Id) + 1,

                    NoTransaksi = nomorTransaksi,
                    Tanggal = tanggal,
                    PelangganId = permintaan.PelangganId,
                    NamaPelanggan = namaPelanggan,
                    Detail = detailFinal,
                    Subtotal = subtotal,
                    Diskon = diskon,
                    GrandTotal = grandTotal,
                    MetodePembayaran =
                        permintaan.MetodePembayaran.Trim(),
                    JumlahBayar = permintaan.JumlahBayar,
                    Kembalian = permintaan.JumlahBayar - grandTotal,
                    Status = "Selesai",
                    DibuatPada = DateTime.Now
                };

                daftarPenjualan.Add(transaksi);

                // Kurangi stok sesuai barang yang terjual
                foreach (DetailPenjualan detail in detailFinal)
                {
                    Barang barang = daftarBarang.First(
                        x => x.Id == detail.BarangId);

                    barang.Stok -= detail.Jumlah;
                    barang.DiubahPada = DateTime.Now;
                }

                bool stokSudahDisimpan = false;

                try
                {
                    // Simpan perubahan stok terlebih dahulu
                    await JsonDatabase.WriteListAsync(
                        BarangFile,
                        daftarBarang,
                        cancellationToken);

                    stokSudahDisimpan = true;

                    // Kemudian simpan transaksi
                    await JsonDatabase.WriteListAsync(
                        PenjualanFile,
                        daftarPenjualan,
                        cancellationToken);

                    return transaksi;
                }
                catch (Exception ex)
                {
                    // Jika transaksi gagal disimpan setelah stok
                    // berubah, kembalikan stok ke kondisi semula.
                    if (stokSudahDisimpan)
                    {
                        try
                        {
                            await JsonDatabase.WriteListAsync(
                                BarangFile,
                                stokSebelum,
                                CancellationToken.None);
                        }
                        catch (Exception rollbackError)
                        {
                            throw new AggregateException(
                                "Penyimpanan transaksi gagal dan pemulihan stok juga gagal. " +
                                "Hentikan transaksi berikutnya dan periksa file JSON serta backup.",
                                ex,
                                rollbackError);
                        }
                    }

                    throw;
                }
            }
            finally
            {
                TransactionLock.Release();
            }
        }

        // Validasi awal permintaan transaksi
        private static void ValidasiPermintaan(Penjualan permintaan)
        {
            if (permintaan.Detail is null ||
                permintaan.Detail.Count == 0)
            {
                throw new ArgumentException(
                    "Transaksi harus memiliki minimal satu barang.");
            }

            if (string.IsNullOrWhiteSpace(
                permintaan.MetodePembayaran))
            {
                throw new ArgumentException(
                    "Metode pembayaran wajib dipilih.");
            }

            if (permintaan.JumlahBayar < 0)
            {
                throw new ArgumentException(
                    "Jumlah pembayaran tidak boleh negatif.");
            }

            string metode = permintaan.MetodePembayaran.Trim();

            if (metode is not "Tunai" and not "Transfer")
            {
                throw new ArgumentException(
                    "Metode pembayaran harus Tunai atau Transfer.");
            }
        }
    }
}
