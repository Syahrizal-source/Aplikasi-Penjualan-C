using System;
using System.Collections.Generic;

namespace AplikasiPenjualan.Models
{
    public sealed class FakturPajak
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public int PenjualanId { get; set; }
        public string NomorTransaksi { get; set; } = string.Empty;
        public DateTime TanggalFaktur { get; set; } = DateTime.Today;
        public string TaxInvoiceOpt { get; set; } = "Normal";
        public string TrxCode { get; set; } = string.Empty;
        public string AddInfo { get; set; } = string.Empty;
        public string CustomDoc { get; set; } = string.Empty;
        public string CustomDocMonthYear { get; set; } = string.Empty;
        public string RefDesc { get; set; } = string.Empty;
        public string FacilityStamp { get; set; } = string.Empty;
        public string SellerTIN { get; set; } = string.Empty;
        public string SellerIDTKU { get; set; } = string.Empty;
        public string BuyerTin { get; set; } = string.Empty;
        public string BuyerDocument { get; set; } = "TIN";
        public string BuyerCountry { get; set; } = "IND";
        public string BuyerDocumentNumber { get; set; } = string.Empty;
        public string BuyerName { get; set; } = string.Empty;
        public string BuyerAddress { get; set; } = string.Empty;
        public string BuyerEmail { get; set; } = string.Empty;
        public string BuyerIDTKU { get; set; } = string.Empty;
        public decimal VATRate { get; set; }
        public decimal STLGRate { get; set; }
        public List<FakturPajakItem> Items { get; set; } = new();
        public string Status { get; set; } = "Draft";
        public DateTime DibuatPada { get; set; } = DateTime.Now;
        public string? LokasiXml { get; set; }
    }

    public sealed class FakturPajakItem
    {
        public string Opt { get; set; } = "A";
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Qty { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TaxBase { get; set; }
        public decimal OtherTaxBase { get; set; }
        public decimal VATRate { get; set; }
        public decimal VAT { get; set; }
        public decimal STLGRate { get; set; }
        public decimal STLG { get; set; }
    }
}
