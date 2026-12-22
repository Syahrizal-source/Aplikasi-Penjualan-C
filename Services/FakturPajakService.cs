using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using AplikasiPenjualan.Data;
using AplikasiPenjualan.Models;

namespace AplikasiPenjualan.Services
{
    public sealed class FakturPajakService
    {
        private const string FileName = "faktur_pajak.json";
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        public Task<List<FakturPajak>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return JsonDatabase.ReadListAsync<FakturPajak>(
                FileName,
                cancellationToken);
        }

        public async Task SimpanDraftAsync(
            FakturPajak faktur,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(faktur);
            Validasi(faktur);

            List<FakturPajak> daftar = await GetAllAsync(cancellationToken);
            int index = daftar.FindIndex(item => item.Id == faktur.Id);

            if (index >= 0)
            {
                daftar[index] = faktur;
            }
            else
            {
                daftar.Add(faktur);
            }

            await JsonDatabase.WriteListAsync(
                FileName,
                daftar,
                cancellationToken);
        }

        public async Task<string> EksporXmlAsync(
            FakturPajak faktur,
            string lokasiFile,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(faktur);

            if (string.IsNullOrWhiteSpace(lokasiFile))
            {
                throw new ArgumentException(
                    "Lokasi file XML wajib diisi.",
                    nameof(lokasiFile));
            }

            Validasi(faktur);

            XElement daftarBarang = new(
                "ListOfGoodService",
                faktur.Items.Select(BuatElemenBarang));

            XElement dataFaktur = new(
                "TaxInvoice",
                new XElement("TaxInvoiceDate",
                    faktur.TanggalFaktur.ToString("yyyy-MM-dd", Invariant)),
                new XElement("TaxInvoiceOpt", faktur.TaxInvoiceOpt),
                new XElement("TrxCode", faktur.TrxCode),
                new XElement("AddInfo", faktur.AddInfo),
                new XElement("CustomDoc", faktur.CustomDoc),
                new XElement("CustomDocMonthYear", faktur.CustomDocMonthYear),
                new XElement("RefDesc", faktur.RefDesc),
                new XElement("FacilityStamp", faktur.FacilityStamp),
                new XElement("SellerIDTKU", faktur.SellerIDTKU.Trim()),
                new XElement("BuyerTin", faktur.BuyerTin.Trim()),
                new XElement("BuyerDocument", faktur.BuyerDocument),
                new XElement("BuyerCountry", faktur.BuyerCountry),
                new XElement("BuyerDocumentNumber", faktur.BuyerDocumentNumber),
                new XElement("BuyerName", faktur.BuyerName.Trim()),
                new XElement("BuyerAdress", faktur.BuyerAddress.Trim()),
                new XElement("BuyerEmail", faktur.BuyerEmail),
                new XElement("BuyerIDTKU", faktur.BuyerIDTKU),
                daftarBarang);

            XElement root = new(
                "TaxInvoiceBulk",
                new XAttribute(
                    XNamespace.Xmlns + "xsi",
                    "http://www.w3.org/2001/XMLSchema-instance"),
                new XAttribute(
                    XNamespace.Get("http://www.w3.org/2001/XMLSchema-instance")
                        + "noNamespaceSchemaLocation",
                    "TaxInvoice.xsd"),
                new XElement("TIN", faktur.SellerTIN.Trim()),
                new XElement("ListOfTaxInvoice", dataFaktur));

            string fullPath = Path.GetFullPath(lokasiFile);
            string? directory = Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            XmlWriterSettings settings = new()
            {
                Encoding = new System.Text.UTF8Encoding(false),
                Indent = true,
                NewLineChars = "\r\n",
                Async = true
            };

            // XmlWriter menggunakan IDisposable, bukan IAsyncDisposable.
            using (XmlWriter writer = XmlWriter.Create(fullPath, settings))
            {
                await root.SaveAsync(writer, cancellationToken);
                await writer.FlushAsync();
            }

            faktur.LokasiXml = fullPath;
            faktur.Status = "XML Diekspor - Belum diterbitkan DJP";

            await SimpanDraftAsync(faktur, cancellationToken);
            return fullPath;
        }

        private static XElement BuatElemenBarang(FakturPajakItem item)
        {
            return new XElement(
                "GoodService",
                new XElement("Opt", item.Opt),
                new XElement("Code", item.Code),
                new XElement("Name", item.Name),
                new XElement("Unit", item.Unit),
                new XElement("Price", Format(item.Price)),
                new XElement("Qty", Format(item.Qty)),
                new XElement("TotalDiscount", Format(item.TotalDiscount)),
                new XElement("TaxBase", Format(item.TaxBase)),
                new XElement("OtherTaxBase", Format(item.OtherTaxBase)),
                new XElement("VATRate", Format(item.VATRate)),
                new XElement("VAT", Format(item.VAT)),
                new XElement("STLGRate", Format(item.STLGRate)),
                new XElement("STLG", Format(item.STLG)));
        }

        private static string Format(decimal value)
        {
            return value.ToString("0.################", Invariant);
        }

        private static void Validasi(FakturPajak faktur)
        {
            if (faktur.PenjualanId <= 0)
            {
                throw new InvalidOperationException(
                    "Transaksi penjualan belum dipilih.");
            }

            if (string.IsNullOrWhiteSpace(faktur.SellerTIN))
            {
                throw new InvalidOperationException(
                    "TIN/NPWP penjual wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(faktur.SellerIDTKU))
            {
                throw new InvalidOperationException(
                    "SellerIDTKU/NITKU wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(faktur.BuyerTin))
            {
                throw new InvalidOperationException(
                    "TIN/NPWP/NIK pembeli wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(faktur.BuyerName))
            {
                throw new InvalidOperationException(
                    "Nama pembeli wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(faktur.BuyerAddress))
            {
                throw new InvalidOperationException(
                    "Alamat pembeli wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(faktur.BuyerIDTKU))
            {
                throw new InvalidOperationException(
                    "BuyerIDTKU wajib diisi sesuai ketentuan Coretax.");
            }

            if (string.IsNullOrWhiteSpace(faktur.TrxCode))
            {
                throw new InvalidOperationException(
                    "Kode transaksi pajak wajib diisi.");
            }

            if (faktur.Items is null || faktur.Items.Count == 0)
            {
                throw new InvalidOperationException(
                    "Rincian barang/jasa wajib tersedia.");
            }

            if (faktur.VATRate < 0 || faktur.STLGRate < 0)
            {
                throw new InvalidOperationException(
                    "Tarif pajak tidak boleh negatif.");
            }
        }
    }
}
