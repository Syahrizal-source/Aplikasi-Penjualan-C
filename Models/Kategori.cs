using System;

namespace AplikasiPenjualan.Models
{
    public sealed class Kategori
    {
        public int Id { get; set; }

        public string NamaKategori { get; set; } = string.Empty;

        public string Keterangan { get; set; } = string.Empty;

        public bool Aktif { get; set; } = true;

        public DateTime DibuatPada { get; set; } = DateTime.Now;

        public DateTime DiubahPada { get; set; } = DateTime.Now;
    }
}
