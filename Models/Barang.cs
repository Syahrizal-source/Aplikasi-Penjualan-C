using System;

namespace AplikasiPenjualan.Models
{
    public sealed class Barang
    {
        public int Id { get; set; }

        public string KodeBarang { get; set; } = string.Empty;

        public string NamaBarang { get; set; } = string.Empty;

        public int KategoriId { get; set; }

        public string Satuan { get; set; } = "PCS";

        public decimal HargaBeli { get; set; }

        public decimal HargaJual { get; set; }

        public int Stok { get; set; }

        public int StokMinimum { get; set; }

        public bool Aktif { get; set; } = true;

        public DateTime DibuatPada { get; set; } = DateTime.Now;

        public DateTime DiubahPada { get; set; } = DateTime.Now;
    }
}
