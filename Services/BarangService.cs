using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AplikasiPenjualan.Data;
using AplikasiPenjualan.Models;

namespace AplikasiPenjualan.Services
{
    public sealed class BarangService
    {
        private const string FileName = "barang.json";

        // Mengambil seluruh barang
        public async Task<List<Barang>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            List<Barang> barang =
                await JsonDatabase.ReadListAsync<Barang>(
                    FileName,
                    cancellationToken);

            return barang
                .OrderBy(x => x.NamaBarang)
                .ToList();
        }

        // Mencari barang berdasarkan ID
        public async Task<Barang?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            List<Barang> barang = await GetAllAsync(cancellationToken);

            return barang.FirstOrDefault(x => x.Id == id);
        }

        // Mencari barang berdasarkan kode atau nama
        public async Task<List<Barang>> CariAsync(
            string kataKunci,
            CancellationToken cancellationToken = default)
        {
            List<Barang> barang = await GetAllAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(kataKunci))
            {
                return barang;
            }

            string keyword = kataKunci.Trim();

            return barang
                .Where(x =>
                    x.KodeBarang.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    x.NamaBarang.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Menambahkan barang baru
        public async Task<Barang> TambahAsync(
            Barang barangBaru,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(barangBaru);

            ValidasiBarang(barangBaru);

            List<Barang> daftar =
                await JsonDatabase.ReadListAsync<Barang>(
                    FileName,
                    cancellationToken);

            PastikanKodeUnik(
                daftar,
                barangBaru.KodeBarang,
                null);

            int idBaru = daftar.Count == 0
                ? 1
                : daftar.Max(x => x.Id) + 1;

            Barang barang = new()
            {
                Id = idBaru,
                KodeBarang = barangBaru.KodeBarang.Trim(),
                NamaBarang = barangBaru.NamaBarang.Trim(),
                KategoriId = barangBaru.KategoriId,
                Satuan = barangBaru.Satuan.Trim(),
                HargaBeli = barangBaru.HargaBeli,
                HargaJual = barangBaru.HargaJual,
                Stok = barangBaru.Stok,
                StokMinimum = barangBaru.StokMinimum,
                Aktif = true,
                DibuatPada = DateTime.Now,
                DiubahPada = DateTime.Now
            };

            daftar.Add(barang);

            await JsonDatabase.WriteListAsync(
                FileName,
                daftar,
                cancellationToken);

            return barang;
        }

        // Memperbarui barang
        public async Task UpdateAsync(
            Barang barangDiubah,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(barangDiubah);

            ValidasiBarang(barangDiubah);

            List<Barang> daftar =
                await JsonDatabase.ReadListAsync<Barang>(
                    FileName,
                    cancellationToken);

            Barang? barangLama =
                daftar.FirstOrDefault(x => x.Id == barangDiubah.Id);

            if (barangLama is null)
            {
                throw new InvalidOperationException(
                    "Barang yang akan diubah tidak ditemukan.");
            }

            PastikanKodeUnik(
                daftar,
                barangDiubah.KodeBarang,
                barangDiubah.Id);

            barangLama.KodeBarang = barangDiubah.KodeBarang.Trim();
            barangLama.NamaBarang = barangDiubah.NamaBarang.Trim();
            barangLama.KategoriId = barangDiubah.KategoriId;
            barangLama.Satuan = barangDiubah.Satuan.Trim();
            barangLama.HargaBeli = barangDiubah.HargaBeli;
            barangLama.HargaJual = barangDiubah.HargaJual;
            barangLama.Stok = barangDiubah.Stok;
            barangLama.StokMinimum = barangDiubah.StokMinimum;
            barangLama.DiubahPada = DateTime.Now;

            await JsonDatabase.WriteListAsync(
                FileName,
                daftar,
                cancellationToken);
        }

        // Menonaktifkan barang tanpa menghapus riwayat
        public async Task NonaktifkanAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            List<Barang> daftar =
                await JsonDatabase.ReadListAsync<Barang>(
                    FileName,
                    cancellationToken);

            Barang? barang =
                daftar.FirstOrDefault(x => x.Id == id);

            if (barang is null)
            {
                throw new InvalidOperationException(
                    "Barang tidak ditemukan.");
            }

            barang.Aktif = false;
            barang.DiubahPada = DateTime.Now;

            await JsonDatabase.WriteListAsync(
                FileName,
                daftar,
                cancellationToken);
        }

        // Validasi data barang
        private static void ValidasiBarang(Barang barang)
        {
            if (string.IsNullOrWhiteSpace(barang.KodeBarang))
            {
                throw new ArgumentException(
                    "Kode barang wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(barang.NamaBarang))
            {
                throw new ArgumentException(
                    "Nama barang wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(barang.Satuan))
            {
                throw new ArgumentException(
                    "Satuan barang wajib diisi.");
            }

            if (barang.HargaBeli < 0 || barang.HargaJual < 0)
            {
                throw new ArgumentException(
                    "Harga tidak boleh negatif.");
            }

            if (barang.Stok < 0 || barang.StokMinimum < 0)
            {
                throw new ArgumentException(
                    "Stok tidak boleh negatif.");
            }

            if (barang.HargaJual < barang.HargaBeli)
            {
                throw new ArgumentException(
                    "Harga jual tidak boleh lebih kecil dari harga beli.");
            }
        }

        // Memastikan kode barang tidak digunakan barang lain
        private static void PastikanKodeUnik(
            List<Barang> daftar,
            string kode,
            int? idDikecualikan)
        {
            bool sudahDigunakan = daftar.Any(x =>
                x.Id != idDikecualikan &&
                string.Equals(
                    x.KodeBarang.Trim(),
                    kode.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (sudahDigunakan)
            {
                throw new InvalidOperationException(
                    "Kode barang sudah digunakan.");
            }
        }
    }
}