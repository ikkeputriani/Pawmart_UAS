using Microsoft.EntityFrameworkCore;
using PawMart.Api.Models;

namespace PawMart.Api.Data;

public sealed class PawMartDbContext(DbContextOptions<PawMartDbContext> options) : DbContext(options)
{
    public DbSet<Users> Users => Set<Users>();
    public DbSet<JenisHewan> JenisHewan => Set<JenisHewan>();
    public DbSet<KategoriProduk> KategoriProduk => Set<KategoriProduk>();
    public DbSet<BrandSupplier> BrandSupplier => Set<BrandSupplier>();
    public DbSet<ProdukPetshop> ProdukPetshop => Set<ProdukPetshop>();
    public DbSet<Pelanggan> Pelanggan => Set<Pelanggan>();
    public DbSet<TransaksiPenjualan> TransaksiPenjualan => Set<TransaksiPenjualan>();
    public DbSet<DetailTransaksi> DetailTransaksi => Set<DetailTransaksi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Users>().HasIndex(x => x.Username).IsUnique();
        modelBuilder.Entity<TransaksiPenjualan>().HasIndex(x => x.NoInvoice).IsUnique();
        modelBuilder.Entity<Pelanggan>().HasIndex(x => x.KodePelanggan).IsUnique();
        modelBuilder.Entity<ProdukPetshop>().HasIndex(x => x.KodeProduk).IsUnique();
        modelBuilder.Entity<ProdukPetshop>().Property(x => x.HargaSatuan).HasPrecision(18, 2);
        modelBuilder.Entity<ProdukPetshop>().Property(x => x.BeratKemasan).HasPrecision(10, 2);
        modelBuilder.Entity<TransaksiPenjualan>().Property(x => x.Subtotal).HasPrecision(18, 2);
        modelBuilder.Entity<TransaksiPenjualan>().Property(x => x.Ppn).HasPrecision(18, 2);
        modelBuilder.Entity<TransaksiPenjualan>().Property(x => x.GrandTotal).HasPrecision(18, 2);
        modelBuilder.Entity<DetailTransaksi>().Property(x => x.HargaSatuan).HasPrecision(18, 2);
        modelBuilder.Entity<DetailTransaksi>().Property(x => x.TotalItem).HasPrecision(18, 2);

        modelBuilder.Entity<KategoriProduk>()
            .HasOne(x => x.JenisHewan).WithMany(x => x.KategoriProduks)
            .HasForeignKey(x => x.JenisHewanId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProdukPetshop>()
            .HasOne(x => x.KategoriProduk).WithMany(x => x.ProdukPetshops)
            .HasForeignKey(x => x.KategoriProdukId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProdukPetshop>()
            .HasOne(x => x.BrandSupplier).WithMany(x => x.ProdukPetshops)
            .HasForeignKey(x => x.BrandSupplierId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TransaksiPenjualan>()
            .HasOne(x => x.Pelanggan).WithMany(x => x.TransaksiPenjualans)
            .HasForeignKey(x => x.PelangganId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TransaksiPenjualan>()
            .HasOne(x => x.User).WithMany(x => x.TransaksiPenjualans)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DetailTransaksi>()
            .HasOne(x => x.TransaksiPenjualan).WithMany(x => x.DetailTransaksis)
            .HasForeignKey(x => x.TransaksiPenjualanId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<DetailTransaksi>()
            .HasOne(x => x.ProdukPetshop).WithMany(x => x.DetailTransaksis)
            .HasForeignKey(x => x.ProdukPetshopId).OnDelete(DeleteBehavior.Restrict);

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Users>().HasData(
            new Users { Id = 1, Username = "admin", PasswordHash = "$2a$12$seeded.placeholder.hash", NamaLengkap = "Administrator PawMart", Role = "Admin" },
            new Users { Id = 2, Username = "kasir", PasswordHash = "$2a$12$seeded.placeholder.hash", NamaLengkap = "Kasir PawMart", Role = "Kasir" });
        modelBuilder.Entity<JenisHewan>().HasData(
            new JenisHewan { Id = 1, KodeHewan = "H-001", NamaHewan = "Kucing", Deskripsi = "Kucing rumahan" },
            new JenisHewan { Id = 2, KodeHewan = "H-002", NamaHewan = "Anjing", Deskripsi = "Anjing berbagai ukuran" },
            new JenisHewan { Id = 3, KodeHewan = "H-003", NamaHewan = "Hamster & Kelinci", Deskripsi = "Hewan kecil dan pengerat" },
            new JenisHewan { Id = 4, KodeHewan = "H-004", NamaHewan = "Burung", Deskripsi = "Burung peliharaan" },
            new JenisHewan { Id = 5, KodeHewan = "H-005", NamaHewan = "Ikan Hias", Deskripsi = "Ikan akuarium" },
            new JenisHewan { Id = 6, KodeHewan = "H-006", NamaHewan = "Reptil", Deskripsi = "Reptil peliharaan seperti gecko dan ular" },
            new JenisHewan { Id = 7, KodeHewan = "H-007", NamaHewan = "Kura-kura", Deskripsi = "Kura-kura air dan darat" },
            new JenisHewan { Id = 8, KodeHewan = "H-008", NamaHewan = "Sugar Glider", Deskripsi = "Mamalia kecil nokturnal" },
            new JenisHewan { Id = 9, KodeHewan = "H-009", NamaHewan = "Landak Mini", Deskripsi = "Landak mini peliharaan dan hewan eksotik" },
            new JenisHewan { Id = 10, KodeHewan = "H-010", NamaHewan = "Ayam Hias", Deskripsi = "Ayam hias dan unggas peliharaan" },
            new JenisHewan { Id = 11, KodeHewan = "H-011", NamaHewan = "Merpati", Deskripsi = "Merpati hias dan balap" },
            new JenisHewan { Id = 12, KodeHewan = "H-012", NamaHewan = "Ferret", Deskripsi = "Ferret peliharaan" });
        modelBuilder.Entity<KategoriProduk>().HasData(
            new KategoriProduk { Id = 1, JenisHewanId = 1, NamaKategori = "Makanan Kucing", Keterangan = "Pakan kering dan basah" },
            new KategoriProduk { Id = 2, JenisHewanId = 1, NamaKategori = "Pasir & Perawatan", Keterangan = "Pasir dan perlengkapan kebersihan" },
            new KategoriProduk { Id = 3, JenisHewanId = 2, NamaKategori = "Makanan Anjing", Keterangan = "Pakan anjing" },
            new KategoriProduk { Id = 4, JenisHewanId = 2, NamaKategori = "Snack Anjing", Keterangan = "Camilan dan treat" },
            new KategoriProduk { Id = 5, JenisHewanId = 3, NamaKategori = "Pakan Hewan Kecil", Keterangan = "Pakan hamster dan kelinci" },
            new KategoriProduk { Id = 6, JenisHewanId = 3, NamaKategori = "Kandang & Aksesori", Keterangan = "Perlengkapan kandang" },
            new KategoriProduk { Id = 7, JenisHewanId = 4, NamaKategori = "Pakan Burung", Keterangan = "Pakan harian burung" },
            new KategoriProduk { Id = 8, JenisHewanId = 4, NamaKategori = "Vitamin Burung", Keterangan = "Vitamin dan perawatan burung" },
            new KategoriProduk { Id = 9, JenisHewanId = 5, NamaKategori = "Pakan Ikan", Keterangan = "Pakan ikan hias" },
            new KategoriProduk { Id = 10, JenisHewanId = 5, NamaKategori = "Perawatan Akuarium", Keterangan = "Filter dan perawatan air" },
            new KategoriProduk { Id = 11, JenisHewanId = 6, NamaKategori = "Pakan Reptil", Keterangan = "Pakan gecko, ular, dan reptil kecil" },
            new KategoriProduk { Id = 12, JenisHewanId = 6, NamaKategori = "Habitat Reptil", Keterangan = "Lampu, substrat, dan perlengkapan terarium" },
            new KategoriProduk { Id = 13, JenisHewanId = 7, NamaKategori = "Pakan Kura-kura", Keterangan = "Pakan kura-kura air dan darat" },
            new KategoriProduk { Id = 14, JenisHewanId = 7, NamaKategori = "Kolam & Akuarium Kura-kura", Keterangan = "Filter dan dekorasi habitat kura-kura" },
            new KategoriProduk { Id = 15, JenisHewanId = 8, NamaKategori = "Pakan Sugar Glider", Keterangan = "Pakan dan suplemen sugar glider" },
            new KategoriProduk { Id = 16, JenisHewanId = 8, NamaKategori = "Kandang & Aksesori Sugar Glider", Keterangan = "Kandang, pouch, dan aksesori" },
            new KategoriProduk { Id = 17, JenisHewanId = 9, NamaKategori = "Pakan Landak Mini", Keterangan = "Pakan harian dan camilan landak mini" },
            new KategoriProduk { Id = 18, JenisHewanId = 9, NamaKategori = "Perawatan Landak Mini", Keterangan = "Alas kandang, roda, dan perlengkapan perawatan" },
            new KategoriProduk { Id = 19, JenisHewanId = 10, NamaKategori = "Pakan Ayam Hias", Keterangan = "Pakan biji-bijian dan pelet ayam hias" },
            new KategoriProduk { Id = 20, JenisHewanId = 10, NamaKategori = "Vitamin & Perawatan Ayam", Keterangan = "Vitamin, mineral, dan perawatan unggas" },
            new KategoriProduk { Id = 21, JenisHewanId = 11, NamaKategori = "Pakan Merpati", Keterangan = "Campuran biji dan pelet merpati" },
            new KategoriProduk { Id = 22, JenisHewanId = 11, NamaKategori = "Suplemen & Mineral Merpati", Keterangan = "Mineral grit dan suplemen merpati" },
            new KategoriProduk { Id = 23, JenisHewanId = 12, NamaKategori = "Pakan Ferret", Keterangan = "Pakan tinggi protein khusus ferret" },
            new KategoriProduk { Id = 24, JenisHewanId = 12, NamaKategori = "Perawatan & Aksesori Ferret", Keterangan = "Higiene, mainan, dan perlengkapan ferret" });
        modelBuilder.Entity<BrandSupplier>().HasData(
            new BrandSupplier { Id = 1, NamaBrand = "Royal Canin", NamaSupplier = "PT Royal Pet Indonesia", KontakSupplier = "021-555-0101", AsalNegara = "Prancis" },
            new BrandSupplier { Id = 2, NamaBrand = "Whiskas", NamaSupplier = "PT Mars Petcare", KontakSupplier = "021-555-0102", AsalNegara = "Amerika Serikat" },
            new BrandSupplier { Id = 3, NamaBrand = "Pro Plan", NamaSupplier = "PT Nestle Purina", KontakSupplier = "021-555-0103", AsalNegara = "Amerika Serikat" },
            new BrandSupplier { Id = 4, NamaBrand = "Bolt", NamaSupplier = "PT Central Proteina Prima", KontakSupplier = "021-555-0104", AsalNegara = "Indonesia" },
            new BrandSupplier { Id = 5, NamaBrand = "Pedigree", NamaSupplier = "PT Mars Petcare", KontakSupplier = "021-555-0105", AsalNegara = "Amerika Serikat" },
            new BrandSupplier { Id = 6, NamaBrand = "Vitakraft", NamaSupplier = "Vitakraft Indonesia", KontakSupplier = "021-555-0106", AsalNegara = "Jerman" });
        var extraBrands = new (string Brand, string Supplier, string Contact, string Country)[]
        {
            ("Me-O", "PT Perfect Companion Indonesia", "021-555-0107", "Thailand"),
            ("Equilibrio", "PT Central Proteina Prima", "021-555-0108", "Brasil"),
            ("Orijen", "Champion Petfoods Indonesia", "021-555-0109", "Kanada"),
            ("Acana", "Champion Petfoods Indonesia", "021-555-0110", "Kanada"),
            ("Hill's Science Diet", "PT Hill's Pet Nutrition", "021-555-0111", "Amerika Serikat"),
            ("SmartHeart", "PT Perfect Companion Indonesia", "021-555-0112", "Thailand"),
            ("Happy Cat", "Interquell Indonesia", "021-555-0113", "Jerman"),
            ("Happy Dog", "Interquell Indonesia", "021-555-0114", "Jerman"),
            ("Tetra", "Tetra Indonesia", "021-555-0115", "Jerman"),
            ("Sera", "Sera Indonesia", "021-555-0116", "Jerman"),
            ("Hikari", "Hikari Indonesia", "021-555-0117", "Jepang"),
            ("Tropical", "Tropical Indonesia", "021-555-0118", "Polandia"),
            ("JBL", "JBL Indonesia", "021-555-0119", "Jerman"),
            ("Marina", "Marina Indonesia", "021-555-0120", "Kanada")
        };
        modelBuilder.Entity<BrandSupplier>().HasData(extraBrands.Select((item, index) => new BrandSupplier
        {
            Id = index + 7,
            NamaBrand = item.Brand,
            NamaSupplier = item.Supplier,
            KontakSupplier = item.Contact,
            AsalNegara = item.Country
        }));
        modelBuilder.Entity<ProdukPetshop>().HasData(
            new ProdukPetshop { Id = 1, KodeProduk = "PRD-001", KategoriProdukId = 1, BrandSupplierId = 1, NamaProduk = "Royal Canin Indoor 2kg", BeratKemasan = 2, HargaSatuan = 285000, Stok = 24 },
            new ProdukPetshop { Id = 2, KodeProduk = "PRD-002", KategoriProdukId = 1, BrandSupplierId = 2, NamaProduk = "Whiskas Tuna 1.2kg", BeratKemasan = 1.2m, HargaSatuan = 89000, Stok = 38 },
            new ProdukPetshop { Id = 3, KodeProduk = "PRD-003", KategoriProdukId = 1, BrandSupplierId = 3, NamaProduk = "Pro Plan Adult Cat 1.5kg", BeratKemasan = 1.5m, HargaSatuan = 210000, Stok = 17 },
            new ProdukPetshop { Id = 4, KodeProduk = "PRD-004", KategoriProdukId = 2, BrandSupplierId = 6, NamaProduk = "Vitakraft Pasir Kucing 5kg", BeratKemasan = 5, HargaSatuan = 72000, Stok = 31 },
            new ProdukPetshop { Id = 5, KodeProduk = "PRD-005", KategoriProdukId = 3, BrandSupplierId = 5, NamaProduk = "Pedigree Adult Beef 1.5kg", BeratKemasan = 1.5m, HargaSatuan = 98000, Stok = 29 },
            new ProdukPetshop { Id = 6, KodeProduk = "PRD-006", KategoriProdukId = 3, BrandSupplierId = 3, NamaProduk = "Pro Plan Small Breed 2.5kg", BeratKemasan = 2.5m, HargaSatuan = 345000, Stok = 12 },
            new ProdukPetshop { Id = 7, KodeProduk = "PRD-007", KategoriProdukId = 4, BrandSupplierId = 5, NamaProduk = "Pedigree Dentastix 270g", BeratKemasan = 0.27m, HargaSatuan = 58000, Stok = 20 },
            new ProdukPetshop { Id = 8, KodeProduk = "PRD-008", KategoriProdukId = 5, BrandSupplierId = 6, NamaProduk = "Vitakraft Menu Vital 1kg", BeratKemasan = 1, HargaSatuan = 76000, Stok = 16 },
            new ProdukPetshop { Id = 9, KodeProduk = "PRD-009", KategoriProdukId = 5, BrandSupplierId = 4, NamaProduk = "Bolt Pakan Kelinci 1kg", BeratKemasan = 1, HargaSatuan = 42000, Stok = 22 },
            new ProdukPetshop { Id = 10, KodeProduk = "PRD-010", KategoriProdukId = 6, BrandSupplierId = 6, NamaProduk = "Vitakraft Hay Timothy 500g", BeratKemasan = 0.5m, HargaSatuan = 65000, Stok = 15 },
            new ProdukPetshop { Id = 11, KodeProduk = "PRD-011", KategoriProdukId = 7, BrandSupplierId = 4, NamaProduk = "Bolt Pakan Burung 500g", BeratKemasan = 0.5m, HargaSatuan = 28000, Stok = 42 },
            new ProdukPetshop { Id = 12, KodeProduk = "PRD-012", KategoriProdukId = 8, BrandSupplierId = 6, NamaProduk = "Vitakraft Vitamin Burung 30ml", BeratKemasan = 0.03m, HargaSatuan = 39000, Stok = 18 },
            new ProdukPetshop { Id = 13, KodeProduk = "PRD-013", KategoriProdukId = 9, BrandSupplierId = 4, NamaProduk = "Bolt Pakan Ikan 250g", BeratKemasan = 0.25m, HargaSatuan = 19000, Stok = 50 },
            new ProdukPetshop { Id = 14, KodeProduk = "PRD-014", KategoriProdukId = 9, BrandSupplierId = 6, NamaProduk = "Vitakraft Menu Vital Fish 100g", BeratKemasan = 0.1m, HargaSatuan = 35000, Stok = 26 },
            new ProdukPetshop { Id = 15, KodeProduk = "PRD-015", KategoriProdukId = 10, BrandSupplierId = 1, NamaProduk = "Royal Canin Aquarium Care 250ml", BeratKemasan = 0.25m, HargaSatuan = 55000, Stok = 14 });
        var extraProducts = new (int CategoryId, int BrandId, string Name, decimal Weight, decimal Price, int Stock)[]
        {
            (1, 7, "Me-O Tuna Adult Cat 1.2kg", 1.2m, 78000, 32),
            (1, 8, "Equilibrio Adult Cat 1.5kg", 1.5m, 168000, 18),
            (1, 9, "Orijen Original Cat 1.8kg", 1.8m, 425000, 9),
            (2, 10, "Acana Cat Litter Natural 5kg", 5, 125000, 21),
            (2, 11, "Hill's Cat Care Hairball 1.5kg", 1.5m, 238000, 14),
            (2, 12, "SmartHeart Cat Shampoo 400ml", 0.4m, 47000, 25),
            (3, 8, "Equilibrio Adult Dog 2kg", 2, 145000, 20),
            (3, 9, "Orijen Original Dog 2kg", 2, 465000, 8),
            (3, 11, "Hill's Science Diet Adult Dog 2kg", 2, 298000, 12),
            (4, 12, "SmartHeart Creamy Dog Treat 4x15g", 0.06m, 29000, 30),
            (4, 5, "Pedigree Rodeo Beef 70g", 0.07m, 22000, 35),
            (4, 13, "Happy Dog Soft Snack 100g", 0.1m, 52000, 17),
            (5, 6, "Vitakraft Hamster Crispy Muesli 400g", 0.4m, 49000, 22),
            (5, 14, "Acana Rabbit & Small Pet Hay 1kg", 1, 85000, 16),
            (5, 7, "Me-O Small Pet Food 500g", 0.5m, 39000, 28),
            (6, 15, "Tetra Natural Bedding 1kg", 1, 62000, 11),
            (6, 6, "Vitakraft Rodent Wooden House", 0.35m, 115000, 7),
            (6, 12, "SmartHeart Small Pet Water Bottle 250ml", 0.25m, 32000, 19),
            (7, 16, "Sera Vipan Nature Bird Food 500g", 0.5m, 68000, 15),
            (7, 7, "Me-O Canary Seed Mix 500g", 0.5m, 36000, 26),
            (7, 12, "SmartHeart Bird Daily Feed 500g", 0.5m, 42000, 21),
            (8, 6, "Vitakraft Bird Pro Vita 25ml", 0.025m, 44000, 13),
            (8, 16, "Sera Vitamin Plus Bird 50ml", 0.05m, 71000, 10),
            (8, 7, "Me-O Bird Calcium Block 80g", 0.08m, 18000, 33),
            (9, 17, "Hikari Tropical Micro Pellets 45g", 0.045m, 39000, 24),
            (9, 15, "TetraMin Flakes 52g", 0.052m, 52000, 18),
            (9, 18, "Tropical Supervit Granulat 100ml", 0.1m, 47000, 16),
            (10, 19, "JBL Biotopol Water Conditioner 100ml", 0.1m, 58000, 14),
            (10, 20, "Marina Internal Filter i25", 0.3m, 165000, 6),
            (10, 17, "Hikari Aquarium Algae Wafers 25g", 0.025m, 33000, 29),
            (11, 17, "Hikari Reptile Food Sticks 50g", 0.05m, 85000, 11),
            (11, 19, "JBL Iguana Food 250ml", 0.25m, 112000, 8),
            (11, 18, "Tropical Gecko Cricket Food 100g", 0.1m, 52000, 15),
            (12, 19, "JBL ReptilHeat Lamp 50W", 0.2m, 185000, 5),
            (12, 20, "Marina Reptile Terrarium Substrate 4L", 4, 97000, 12),
            (12, 16, "Sera Reptil Professional Herbivor 100g", 0.1m, 76000, 9),
            (13, 17, "Hikari Turtle Sticks 120g", 0.12m, 64000, 18),
            (13, 18, "Tropical Biorept W 250ml", 0.25m, 79000, 13),
            (13, 4, "Bolt Pakan Kura-kura 100g", 0.1m, 24000, 31),
            (14, 20, "Marina Turtle Clean Filter", 0.45m, 148000, 7),
            (14, 19, "JBL Turtle Calcium Block", 0.04m, 37000, 20),
            (14, 15, "Tetra Turtle Habitat Basking Platform", 0.5m, 89000, 10),
            (15, 8, "Equilibrio Sugar Glider Complete 500g", 0.5m, 95000, 17),
            (15, 6, "Vitakraft Sugar Glider Nectar 250g", 0.25m, 78000, 14),
            (15, 16, "Sera Sugar Glider Vitamin Drops 30ml", 0.03m, 49000, 12),
            (16, 12, "SmartHeart Sugar Glider Cage 60cm", 3.8m, 485000, 4),
            (16, 6, "Vitakraft Cozy Sleeping Pouch", 0.2m, 69000, 15),
            (16, 20, "Marina Sugar Glider Exercise Wheel", 0.4m, 125000, 8),
            (17, 6, "Vitakraft Hedgehog Daily Food 600g", 0.6m, 98000, 14),
            (17, 8, "Equilibrio Hedgehog Adult 500g", 0.5m, 87000, 11),
            (17, 12, "SmartHeart Hedgehog Treats 100g", 0.1m, 39000, 19),
            (17, 7, "Me-O Hedgehog Insect Mix 250g", 0.25m, 52000, 16),
            (18, 15, "Tetra Small Pet Paper Bedding 1kg", 1, 68000, 12),
            (18, 6, "Vitakraft Hedgehog Exercise Wheel 28cm", 0.9m, 175000, 5),
            (18, 20, "Marina Hedgehog Hideout House", 0.45m, 92000, 8),
            (18, 12, "SmartHeart Small Animal Shampoo 250ml", 0.25m, 46000, 13),
            (19, 4, "Bolt Poultry Layer Pellets 1kg", 1, 32000, 30),
            (19, 16, "Sera Country Chicken Feed 1kg", 1, 45000, 22),
            (19, 18, "Tropical Backyard Poultry Grain 1kg", 1, 39000, 18),
            (19, 7, "Me-O Chicken Treat Corn Mix 500g", 0.5m, 28000, 25),
            (20, 6, "Vitakraft Poultry Multivitamin 30ml", 0.03m, 41000, 16),
            (20, 16, "Sera Calcium Plus Poultry 250g", 0.25m, 54000, 12),
            (20, 19, "JBL Coop Care Disinfectant 500ml", 0.5m, 67000, 9),
            (20, 12, "SmartHeart Poultry Electrolyte 100g", 0.1m, 29000, 20),
            (21, 4, "Bolt Pigeon Grain Mix 1kg", 1, 35000, 28),
            (21, 18, "Tropical Pigeon Performance Mix 1kg", 1, 48000, 17),
            (21, 16, "Sera Pigeon Breeding Pellets 750g", 0.75m, 62000, 13),
            (21, 7, "Me-O Pigeon Seed Blend 500g", 0.5m, 27000, 24),
            (22, 19, "JBL Pigeon Mineral Grit 500g", 0.5m, 38000, 16),
            (22, 6, "Vitakraft Bird & Pigeon Vitamin 30ml", 0.03m, 43000, 14),
            (22, 16, "Sera Pigeon Calcium Block 100g", 0.1m, 25000, 22),
            (22, 12, "SmartHeart Pigeon Recovery Electrolyte 100g", 0.1m, 31000, 11),
            (23, 9, "Orijen Ferret Complete 1kg", 1, 225000, 8),
            (23, 11, "Hill's Ferret Nutrition 1kg", 1, 198000, 7),
            (23, 8, "Equilibrio Ferret High Protein 800g", 0.8m, 156000, 10),
            (23, 14, "Acana Ferret Treat Bites 100g", 0.1m, 58000, 15),
            (24, 6, "Vitakraft Ferret Shampoo 250ml", 0.25m, 64000, 12),
            (24, 20, "Marina Ferret Hammock Bed", 0.35m, 112000, 6),
            (24, 12, "SmartHeart Ferret Litter 2kg", 2, 59000, 14),
            (24, 15, "Tetra Ferret Tunnel Toy", 0.3m, 78000, 9)
        };
        modelBuilder.Entity<ProdukPetshop>().HasData(extraProducts.Select((item, index) => new ProdukPetshop
        {
            Id = index + 16,
            KodeProduk = $"PRD-{index + 16:000}",
            KategoriProdukId = item.CategoryId,
            BrandSupplierId = item.BrandId,
            NamaProduk = item.Name,
            BeratKemasan = item.Weight,
            HargaSatuan = item.Price,
            Stok = item.Stock
        }));
        modelBuilder.Entity<Pelanggan>().HasData(
            new Pelanggan { Id = 1, KodePelanggan = "PLG-001", NamaPelanggan = "Nadia Putri", NoTelepon = "081234567801", TierMember = "Gold", NamaHewanPeliharaan = "Milo" },
            new Pelanggan { Id = 2, KodePelanggan = "PLG-002", NamaPelanggan = "Rizky Pratama", NoTelepon = "081234567802", TierMember = "Silver", NamaHewanPeliharaan = "Bruno" },
            new Pelanggan { Id = 3, KodePelanggan = "PLG-003", NamaPelanggan = "Siti Rahma", NoTelepon = "081234567803", TierMember = "Bronze", NamaHewanPeliharaan = "Bubu" },
            new Pelanggan { Id = 4, KodePelanggan = "PLG-004", NamaPelanggan = "Andi Wijaya", NoTelepon = "081234567804", TierMember = "Gold", NamaHewanPeliharaan = "Ciko" },
            new Pelanggan { Id = 5, KodePelanggan = "PLG-005", NamaPelanggan = "Dewi Lestari", NoTelepon = "081234567805", TierMember = "Silver", NamaHewanPeliharaan = "Nemo" });
        var extraCustomers = new (string Name, string Tier, string Pet)[]
        {
            ("Alya Maharani", "Silver", "Mochi"), ("Bima Saputra", "Bronze", "Rocky"),
            ("Citra Wulandari", "Gold", "Luna"), ("Dimas Kurniawan", "Silver", "Oyen"),
            ("Eka Pratiwi", "Bronze", "Snowy"), ("Farhan Akbar", "Silver", "Choco"),
            ("Gita Permata", "Gold", "Mimi"), ("Hendra Gunawan", "Bronze", "Kiko"),
            ("Intan Puspita", "Silver", "Puffy"), ("Joko Santoso", "Bronze", "Jojo"),
            ("Kartika Sari", "Gold", "Momo"), ("Lukman Hakim", "Silver", "Bolu"),
            ("Maya Anggraini", "Bronze", "Kiwi"), ("Nanda Firmansyah", "Silver", "Coco"),
            ("Olivia Tan", "Gold", "Bintang"), ("Putri Amelia", "Bronze", "Loli"),
            ("Qori Azzahra", "Silver", "Taro"), ("Raka Pradana", "Bronze", "Benny"),
            ("Salma Nabila", "Gold", "Piko"), ("Taufik Hidayat", "Silver", "Cici"),
            ("Umi Kalsum", "Bronze", "Dodo"), ("Vina Oktavia", "Silver", "Milo Jr"),
            ("Wahyu Nugroho", "Gold", "Biscuit"), ("Xavier Wijaya", "Bronze", "Kuro"),
            ("Yuni Kartika", "Silver", "Tutu"), ("Zahra Fitriani", "Gold", "Nana"),
            ("Agus Setiawan", "Bronze", "Rio"), ("Bella Anindya", "Silver", "Panda"),
            ("Cahyo Prakoso", "Bronze", "Ginger"), ("Dian Safitri", "Gold", "Mawar")
        };
        modelBuilder.Entity<Pelanggan>().HasData(extraCustomers.Select((item, index) => new Pelanggan
        {
            Id = index + 6,
            KodePelanggan = $"PLG-{index + 6:000}",
            NamaPelanggan = item.Name,
            NoTelepon = $"081234568{index + 1:000}",
            TierMember = item.Tier,
            NamaHewanPeliharaan = item.Pet
        }));
        modelBuilder.Entity<TransaksiPenjualan>().HasData(
            new TransaksiPenjualan { Id = 1, NoInvoice = "INV-20260601-001", TanggalTransaksi = new DateTime(2026, 6, 1, 10, 0, 0), PelangganId = 1, UserId = 2, MetodePembayaran = "QRIS", Subtotal = 285000, Ppn = 7125, GrandTotal = 292125 },
            new TransaksiPenjualan { Id = 2, NoInvoice = "INV-20260602-001", TanggalTransaksi = new DateTime(2026, 6, 2, 11, 30, 0), PelangganId = 2, UserId = 2, MetodePembayaran = "Tunai", Subtotal = 196000, Ppn = 4900, GrandTotal = 200900 },
            new TransaksiPenjualan { Id = 3, NoInvoice = "INV-20260603-001", TanggalTransaksi = new DateTime(2026, 6, 3, 13, 15, 0), PelangganId = 3, UserId = 1, MetodePembayaran = "Kartu Debit", Subtotal = 76000, Ppn = 1900, GrandTotal = 77900 },
            new TransaksiPenjualan { Id = 4, NoInvoice = "INV-20260604-001", TanggalTransaksi = new DateTime(2026, 6, 4, 9, 45, 0), PelangganId = 4, UserId = 2, MetodePembayaran = "QRIS", Subtotal = 116000, Ppn = 2900, GrandTotal = 118900 },
            new TransaksiPenjualan { Id = 5, NoInvoice = "INV-20260605-001", TanggalTransaksi = new DateTime(2026, 6, 5, 16, 20, 0), PelangganId = 5, UserId = 1, MetodePembayaran = "Tunai", Subtotal = 35000, Ppn = 875, GrandTotal = 35875 });
        modelBuilder.Entity<DetailTransaksi>().HasData(
            new DetailTransaksi { Id = 1, TransaksiPenjualanId = 1, ProdukPetshopId = 1, HargaSatuan = 285000, JumlahBeli = 1, TotalItem = 285000 },
            new DetailTransaksi { Id = 2, TransaksiPenjualanId = 2, ProdukPetshopId = 5, HargaSatuan = 98000, JumlahBeli = 2, TotalItem = 196000 },
            new DetailTransaksi { Id = 3, TransaksiPenjualanId = 3, ProdukPetshopId = 8, HargaSatuan = 76000, JumlahBeli = 1, TotalItem = 76000 },
            new DetailTransaksi { Id = 4, TransaksiPenjualanId = 4, ProdukPetshopId = 7, HargaSatuan = 58000, JumlahBeli = 2, TotalItem = 116000 },
            new DetailTransaksi { Id = 5, TransaksiPenjualanId = 5, ProdukPetshopId = 14, HargaSatuan = 35000, JumlahBeli = 1, TotalItem = 35000 });
    }
}
