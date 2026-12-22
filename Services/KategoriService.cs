using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AplikasiPenjualan.Data;
using AplikasiPenjualan.Models;

namespace AplikasiPenjualan.Services
{
    public sealed class KategoriService
    {
        private const string FileName = "kategori.json";

        public async Task<List<Kategori>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            List<Kategori> daftar =
                await JsonDatabase.ReadListAsync<Kategori>(
                    FileName,
                    cancellationToken);

            return daftar
                .OrderBy(x => x.NamaKategori)
                .ToList();
        }

        public async Task<List<Kategori>> GetAktifAsync(
            CancellationToken cancellationToken = default)
        {
            List<Kategori> daftar = await GetAllAsync(cancellationToken);

            return daftar
                .Where(x => x.Aktif)
                .ToList();
        }

        public async Task<Kategori> TambahAsync(
            Kategori kategoriBaru,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(kategoriBaru);

            Validasi(kategoriBaru);

            List<Kategori> daftar =
                await JsonDatabase.ReadListAsync<Kategori>(
                    FileName,
                    cancellationToken);

            PastikanNamaUnik(
                daftar,
                kategoriBaru.NamaKategori,
                null);

            int idBaru = daftar.Count == 0
                ? 1
                : daftar.Max(x => x.Id) + 1;

            Kategori kategori = new()
            {
                Id = idBaru,
                NamaKategori = kategoriBaru.NamaKategori.Trim(),
                Keterangan = kategoriBaru.Keterangan.Trim(),
                Aktif = true,
                DibuatPada = DateTime.Now,
                DiubahPada = DateTime.Now
            };

            daftar.Add(kategori);

            await JsonDatabase.WriteListAsync(
                FileName,
                daftar,
                cancellationToken);

            return kategori;
        }

        public async Task UpdateAsync(
            Kategori kategoriDiubah,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(kategoriDiubah);

            Validasi(kategoriDiubah);

            List<Kategori> daftar =
                await JsonDatabase.ReadListAsync<Kategori>(
                    FileName,
                    cancellationToken);

            Kategori? kategori =
                daftar.FirstOrDefault(x => x.Id == kategoriDiubah.Id);

            if (kategori is null)
            {
                throw new InvalidOperationException(
                    "Kategori tidak ditemukan.");
            }

            PastikanNamaUnik(
                daftar,
                kategoriDiubah.NamaKategori,
                kategoriDiubah.Id);

            kategori.NamaKategori = kategoriDiubah.NamaKategori.Trim();
            kategori.Keterangan = kategoriDiubah.Keterangan.Trim();
            kategori.DiubahPada = DateTime.Now;

            await JsonDatabase.WriteListAsync(
                FileName,
                daftar,
                cancellationToken);
        }

        public async Task NonaktifkanAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            List<Kategori> daftar =
                await JsonDatabase.ReadListAsync<Kategori>(
                    FileName,
                    cancellationToken);

            Kategori? kategori =
                daftar.FirstOrDefault(x => x.Id == id);

            if (kategori is null)
            {
                throw new InvalidOperationException(
                    "Kategori tidak ditemukan.");
            }

            kategori.Aktif = false;
            kategori.DiubahPada = DateTime.Now;

            await JsonDatabase.WriteListAsync(
                FileName,
                daftar,
                cancellationToken);
        }

        private static void Validasi(Kategori kategori)
        {
            if (string.IsNullOrWhiteSpace(kategori.NamaKategori))
            {
                throw new ArgumentException(
                    "Nama kategori wajib diisi.");
            }

            if (kategori.NamaKategori.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Nama kategori maksimal 100 karakter.");
            }
        }

        private static void PastikanNamaUnik(
            List<Kategori> daftar,
            string nama,
            int? idDikecualikan)
        {
            bool sudahAda = daftar.Any(x =>
                x.Id != idDikecualikan &&
                string.Equals(
                    x.NamaKategori.Trim(),
                    nama.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (sudahAda)
            {
                throw new InvalidOperationException(
                    "Nama kategori sudah digunakan.");
            }
        }
    }
}
