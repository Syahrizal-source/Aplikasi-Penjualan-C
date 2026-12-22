namespace AplikasiPenjualan.Models
{
    public sealed class DetailPenjualan
    {
        public int Id { get; set; }

        public int BarangId { get; set; }

        public string KodeBarang { get; set; } = string.Empty;

        public string NamaBarang { get; set; } = string.Empty;

        public string Satuan { get; set; } = string.Empty;

        public int Jumlah { get; set; }

        public decimal Harga { get; set; }

        public decimal Diskon { get; set; }

        public decimal Subtotal { get; set; }
    }
}
