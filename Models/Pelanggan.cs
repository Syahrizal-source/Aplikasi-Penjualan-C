using System;
namespace AplikasiPenjualan.Models
{
    public sealed class Pelanggan
    {
        public int Id { get; set; }
        public string KodePelanggan { get; set; } = string.Empty;
        public string NamaPelanggan { get; set; } = string.Empty;
        public string NoTelepon { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Alamat { get; set; } = string.Empty;
        public string Kota { get; set; } = string.Empty;
        public string NPWP { get; set; } = string.Empty;
        public string JenisIdentitasPajak { get; set; } = "TIN";
        public string NomorDokumenPembeli { get; set; } = string.Empty;
        public string BuyerIDTKU { get; set; } = string.Empty;
        public bool Aktif { get; set; } = true;
        public DateTime DibuatPada { get; set; } = DateTime.Now;
        public DateTime DiubahPada { get; set; } = DateTime.Now;
    }
}
