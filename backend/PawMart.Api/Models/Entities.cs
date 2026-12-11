using System.Text.Json.Serialization;

namespace PawMart.Api.Models;

public interface IEntity
{
    int Id { get; set; }
}

public sealed class Users : IEntity
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    [JsonIgnore] public string PasswordHash { get; set; } = "";
    public string NamaLengkap { get; set; } = "";
    public string Role { get; set; } = "";
    [JsonIgnore] public ICollection<TransaksiPenjualan> TransaksiPenjualans { get; set; } = new List<TransaksiPenjualan>();
}

public sealed class JenisHewan : IEntity
{
    public int Id { get; set; }
    public string KodeHewan { get; set; } = "";
    public string NamaHewan { get; set; } = "";
    public string? Deskripsi { get; set; }
    [JsonIgnore] public ICollection<KategoriProduk> KategoriProduks { get; set; } = new List<KategoriProduk>();
}

public sealed class KategoriProduk : IEntity
{
    public int Id { get; set; }
    public int JenisHewanId { get; set; }
    public string NamaKategori { get; set; } = "";
    public string? Keterangan { get; set; }
    [JsonIgnore] public JenisHewan? JenisHewan { get; set; }
    [JsonIgnore] public ICollection<ProdukPetshop> ProdukPetshops { get; set; } = new List<ProdukPetshop>();
}

public sealed class BrandSupplier : IEntity
{
    public int Id { get; set; }
    public string NamaBrand { get; set; } = "";
    public string NamaSupplier { get; set; } = "";
    public string? KontakSupplier { get; set; }
    public string? AsalNegara { get; set; }
    [JsonIgnore] public ICollection<ProdukPetshop> ProdukPetshops { get; set; } = new List<ProdukPetshop>();
}

public sealed class ProdukPetshop : IEntity
{
    public int Id { get; set; }
    public string KodeProduk { get; set; } = "";
    public int KategoriProdukId { get; set; }
    public int BrandSupplierId { get; set; }
    public string NamaProduk { get; set; } = "";
    public decimal BeratKemasan { get; set; }
    public decimal HargaSatuan { get; set; }
    public int Stok { get; set; }
    [JsonIgnore] public KategoriProduk? KategoriProduk { get; set; }
    public BrandSupplier? BrandSupplier { get; set; }
    [JsonIgnore] public ICollection<DetailTransaksi> DetailTransaksis { get; set; } = new List<DetailTransaksi>();
}

public sealed class Pelanggan : IEntity
{
    public int Id { get; set; }
    public string KodePelanggan { get; set; } = "";
    public string NamaPelanggan { get; set; } = "";
    public string NoTelepon { get; set; } = "";
    public string TierMember { get; set; } = "";
    public string? NamaHewanPeliharaan { get; set; }
    [JsonIgnore] public ICollection<TransaksiPenjualan> TransaksiPenjualans { get; set; } = new List<TransaksiPenjualan>();
}

public sealed class TransaksiPenjualan : IEntity
{
    public int Id { get; set; }
    public string NoInvoice { get; set; } = "";
    public DateTime TanggalTransaksi { get; set; }
    public int PelangganId { get; set; }
    public int UserId { get; set; }
    public string MetodePembayaran { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Ppn { get; set; }
    public decimal GrandTotal { get; set; }
    public bool StockDeducted { get; set; }
    public Pelanggan? Pelanggan { get; set; }
    [JsonIgnore] public Users? User { get; set; }
    public ICollection<DetailTransaksi> DetailTransaksis { get; set; } = new List<DetailTransaksi>();
}

public sealed class DetailTransaksi : IEntity
{
    public int Id { get; set; }
    public int TransaksiPenjualanId { get; set; }
    public int ProdukPetshopId { get; set; }
    public decimal HargaSatuan { get; set; }
    public int JumlahBeli { get; set; }
    public decimal TotalItem { get; set; }
    [JsonIgnore] public TransaksiPenjualan? TransaksiPenjualan { get; set; }
    public ProdukPetshop? ProdukPetshop { get; set; }
}
