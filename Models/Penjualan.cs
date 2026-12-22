using System;
using System.Collections.Generic;

namespace AplikasiPenjualan.Models
{
    public sealed class Penjualan
    {
        public int Id { get; set; }

        public string NoTransaksi { get; set; } = string.Empty;

        public DateTime Tanggal { get; set; } = DateTime.Now;

        public int? PelangganId { get; set; }

        public string NamaPelanggan { get; set; } = "Umum";

        public List<DetailPenjualan> Detail { get; set; } = new();

        public decimal Subtotal { get; set; }

        public decimal Diskon { get; set; }

        public decimal GrandTotal { get; set; }

        public string MetodePembayaran { get; set; } = "Tunai";

        public decimal JumlahBayar { get; set; }

        public decimal Kembalian { get; set; }

        public string Status { get; set; } = "Selesai";

        public DateTime DibuatPada { get; set; } = DateTime.Now;
    }
}
