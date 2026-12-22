using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AplikasiPenjualan.Data;
using AplikasiPenjualan.Models;

namespace AplikasiPenjualan.Services
{
    public sealed class PelangganService
    {
        private const string FileName = "pelanggan.json";

        public async Task<List<Pelanggan>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            List<Pelanggan> daftar =
                await JsonDatabase.ReadListAsync<Pelanggan>(
                    FileName,
                    cancellationToken);

            return daftar
                .OrderBy(x => x.NamaPelanggan)
                .ToList();
        }

        public async Task<List<Pelanggan>> GetAktifAsync(
            CancellationToken cancellationToken = default)
        {
            List<Pelanggan> daftar = await GetAllAsync(cancellationToken);

            return daftar
                .Where(x => x.Aktif)
                .ToList();
        }

        public async Task<Pelanggan> TambahAsync(
            Pelanggan pelangganBaru,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(pelangganBaru);

            Validasi(pelangganBaru);

            List<Pelanggan> daftar =
                await JsonDatabase.ReadListAsync<Pelanggan>(
                    FileName,
                    cancellationToken);

            PastikanKodeUnik(
                daftar,
                pelangganBaru.KodePelanggan,
                null);

            int idBaru = daftar.Count == 0
                ? 1
                : daftar.Max(x => x.Id) + 1;

            Pelanggan pelanggan = new()
            {
                Id = idBaru,
                KodePelanggan = pelangganBaru.KodePelanggan.Trim(),
                NamaPelanggan = pelangganBaru.NamaPelanggan.Trim(),
                NoTelepon = pelangganBaru.NoTelepon.Trim(),
                Email = pelangganBaru.Email.Trim(),
                Alamat = pelangganBaru.Alamat.Trim(),
                Kota = pelangganBaru.Kota.Trim(),
                NPWP = pelangganBaru.NPWP.Trim(),
                JenisIdentitasPajak = pelangganBaru.JenisIdentitasPajak.Trim(),
                NomorDokumenPembeli = pelangganBaru.NomorDokumenPembeli.Trim(),
                BuyerIDTKU = pelangganBaru.BuyerIDTKU.Trim(),
                Aktif = true,
                DibuatPada = DateTime.Now,
                DiubahPada = DateTime.Now
            };

            daftar.Add(pelanggan);

            await JsonDatabase.WriteListAsync(
                FileName,
                daftar,
                cancellationToken);

            return pelanggan;
        }

        public async Task UpdateAsync(
            Pelanggan pelangganDiubah,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(pelangganDiubah);

            Validasi(pelangganDiubah);

            List<Pelanggan> daftar =
                await JsonDatabase.ReadListAsync<Pelanggan>(
                    FileName,
                    cancellationToken);

            Pelanggan? pelanggan =
                daftar.FirstOrDefault(
                    x => x.Id == pelangganDiubah.Id);

            if (pelanggan is null)
            {
                throw new InvalidOperationException(
                    "Data pelanggan tidak ditemukan.");
            }

            PastikanKodeUnik(
                daftar,
                pelangganDiubah.KodePelanggan,
                pelangganDiubah.Id);

            pelanggan.KodePelanggan =
                pelangganDiubah.KodePelanggan.Trim();

            pelanggan.NamaPelanggan =
                pelangganDiubah.NamaPelanggan.Trim();

            pelanggan.NoTelepon =
                pelangganDiubah.NoTelepon.Trim();

            pelanggan.Email =
                pelangganDiubah.Email.Trim();

            pelanggan.Alamat =
                pelangganDiubah.Alamat.Trim();

            pelanggan.Kota =
                pelangganDiubah.Kota.Trim();

            pelanggan.DiubahPada = DateTime.Now;

            await JsonDatabase.WriteListAsync(
                FileName,
                daftar,
                cancellationToken);
        }

        public async Task NonaktifkanAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            List<Pelanggan> daftar =
                await JsonDatabase.ReadListAsync<Pelanggan>(
                    FileName,
                    cancellationToken);

            Pelanggan? pelanggan =
                daftar.FirstOrDefault(x => x.Id == id);

            if (pelanggan is null)
            {
                throw new InvalidOperationException(
                    "Data pelanggan tidak ditemukan.");
            }

            pelanggan.Aktif = false;
            pelanggan.DiubahPada = DateTime.Now;

            await JsonDatabase.WriteListAsync(
                FileName,
                daftar,
                cancellationToken);
        }

        public async Task<List<Pelanggan>> CariAsync(
            string kataKunci,
            CancellationToken cancellationToken = default)
        {
            List<Pelanggan> daftar =
                await GetAllAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(kataKunci))
            {
                return daftar;
            }

            string keyword = kataKunci.Trim();

            return daftar.Where(x =>
                x.KodePelanggan.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                x.NamaPelanggan.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                x.NoTelepon.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                x.Kota.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        private static void Validasi(Pelanggan pelanggan)
        {
            if (string.IsNullOrWhiteSpace(
                pelanggan.KodePelanggan))
            {
                throw new ArgumentException(
                    "Kode pelanggan wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(
                pelanggan.NamaPelanggan))
            {
                throw new ArgumentException(
                    "Nama pelanggan wajib diisi.");
            }

            if (pelanggan.KodePelanggan.Trim().Length > 30)
            {
                throw new ArgumentException(
                    "Kode pelanggan maksimal 30 karakter.");
            }

            if (pelanggan.NamaPelanggan.Trim().Length > 150)
            {
                throw new ArgumentException(
                    "Nama pelanggan maksimal 150 karakter.");
            }

            if (!string.IsNullOrWhiteSpace(pelanggan.Email) &&
                !System.Net.Mail.MailAddress.TryCreate(
                    pelanggan.Email.Trim(),
                    out _))
            {
                throw new ArgumentException(
                    "Format email tidak valid.");
            }
        }

        private static void PastikanKodeUnik(
            List<Pelanggan> daftar,
            string kode,
            int? idDikecualikan)
        {
            bool sudahAda = daftar.Any(x =>
                x.Id != idDikecualikan &&
                string.Equals(
                    x.KodePelanggan.Trim(),
                    kode.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (sudahAda)
            {
                throw new InvalidOperationException(
                    "Kode pelanggan sudah digunakan.");
            }
        }
    }
}
