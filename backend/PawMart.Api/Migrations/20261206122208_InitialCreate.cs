using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PawMart.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BrandSupplier",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NamaBrand = table.Column<string>(type: "TEXT", nullable: false),
                    NamaSupplier = table.Column<string>(type: "TEXT", nullable: false),
                    KontakSupplier = table.Column<string>(type: "TEXT", nullable: true),
                    AsalNegara = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrandSupplier", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JenisHewan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KodeHewan = table.Column<string>(type: "TEXT", nullable: false),
                    NamaHewan = table.Column<string>(type: "TEXT", nullable: false),
                    Deskripsi = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JenisHewan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pelanggan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KodePelanggan = table.Column<string>(type: "TEXT", nullable: false),
                    NamaPelanggan = table.Column<string>(type: "TEXT", nullable: false),
                    NoTelepon = table.Column<string>(type: "TEXT", nullable: false),
                    TierMember = table.Column<string>(type: "TEXT", nullable: false),
                    NamaHewanPeliharaan = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pelanggan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    NamaLengkap = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KategoriProduk",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    JenisHewanId = table.Column<int>(type: "INTEGER", nullable: false),
                    NamaKategori = table.Column<string>(type: "TEXT", nullable: false),
                    Keterangan = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KategoriProduk", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KategoriProduk_JenisHewan_JenisHewanId",
                        column: x => x.JenisHewanId,
                        principalTable: "JenisHewan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransaksiPenjualan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NoInvoice = table.Column<string>(type: "TEXT", nullable: false),
                    TanggalTransaksi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PelangganId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    MetodePembayaran = table.Column<string>(type: "TEXT", nullable: false),
                    Subtotal = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Ppn = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    GrandTotal = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransaksiPenjualan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransaksiPenjualan_Pelanggan_PelangganId",
                        column: x => x.PelangganId,
                        principalTable: "Pelanggan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransaksiPenjualan_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProdukPetshop",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KodeProduk = table.Column<string>(type: "TEXT", nullable: false),
                    KategoriProdukId = table.Column<int>(type: "INTEGER", nullable: false),
                    BrandSupplierId = table.Column<int>(type: "INTEGER", nullable: false),
                    NamaProduk = table.Column<string>(type: "TEXT", nullable: false),
                    BeratKemasan = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    HargaSatuan = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Stok = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProdukPetshop", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProdukPetshop_BrandSupplier_BrandSupplierId",
                        column: x => x.BrandSupplierId,
                        principalTable: "BrandSupplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProdukPetshop_KategoriProduk_KategoriProdukId",
                        column: x => x.KategoriProdukId,
                        principalTable: "KategoriProduk",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetailTransaksi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TransaksiPenjualanId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProdukPetshopId = table.Column<int>(type: "INTEGER", nullable: false),
                    HargaSatuan = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    JumlahBeli = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalItem = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetailTransaksi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetailTransaksi_ProdukPetshop_ProdukPetshopId",
                        column: x => x.ProdukPetshopId,
                        principalTable: "ProdukPetshop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetailTransaksi_TransaksiPenjualan_TransaksiPenjualanId",
                        column: x => x.TransaksiPenjualanId,
                        principalTable: "TransaksiPenjualan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "BrandSupplier",
                columns: new[] { "Id", "AsalNegara", "KontakSupplier", "NamaBrand", "NamaSupplier" },
                values: new object[,]
                {
                    { 1, "Prancis", "021-555-0101", "Royal Canin", "PT Royal Pet Indonesia" },
                    { 2, "Amerika Serikat", "021-555-0102", "Whiskas", "PT Mars Petcare" },
                    { 3, "Amerika Serikat", "021-555-0103", "Pro Plan", "PT Nestle Purina" },
                    { 4, "Indonesia", "021-555-0104", "Bolt", "PT Central Proteina Prima" },
                    { 5, "Amerika Serikat", "021-555-0105", "Pedigree", "PT Mars Petcare" },
                    { 6, "Jerman", "021-555-0106", "Vitakraft", "Vitakraft Indonesia" }
                });

            migrationBuilder.InsertData(
                table: "JenisHewan",
                columns: new[] { "Id", "Deskripsi", "KodeHewan", "NamaHewan" },
                values: new object[,]
                {
                    { 1, "Kucing rumahan", "H-001", "Kucing" },
                    { 2, "Anjing berbagai ukuran", "H-002", "Anjing" },
                    { 3, "Hewan kecil dan pengerat", "H-003", "Hamster & Kelinci" },
                    { 4, "Burung peliharaan", "H-004", "Burung" },
                    { 5, "Ikan akuarium", "H-005", "Ikan Hias" }
                });

            migrationBuilder.InsertData(
                table: "Pelanggan",
                columns: new[] { "Id", "KodePelanggan", "NamaHewanPeliharaan", "NamaPelanggan", "NoTelepon", "TierMember" },
                values: new object[,]
                {
                    { 1, "PLG-001", "Milo", "Nadia Putri", "081234567801", "Gold" },
                    { 2, "PLG-002", "Bruno", "Rizky Pratama", "081234567802", "Silver" },
                    { 3, "PLG-003", "Bubu", "Siti Rahma", "081234567803", "Bronze" },
                    { 4, "PLG-004", "Ciko", "Andi Wijaya", "081234567804", "Gold" },
                    { 5, "PLG-005", "Nemo", "Dewi Lestari", "081234567805", "Silver" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "NamaLengkap", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Administrator PawMart", "$2a$12$seeded.placeholder.hash", "Admin", "admin" },
                    { 2, "Kasir PawMart", "$2a$12$seeded.placeholder.hash", "Kasir", "kasir" }
                });

            migrationBuilder.InsertData(
                table: "KategoriProduk",
                columns: new[] { "Id", "JenisHewanId", "Keterangan", "NamaKategori" },
                values: new object[,]
                {
                    { 1, 1, "Pakan kering dan basah", "Makanan Kucing" },
                    { 2, 1, "Pasir dan perlengkapan kebersihan", "Pasir & Perawatan" },
                    { 3, 2, "Pakan anjing", "Makanan Anjing" },
                    { 4, 2, "Camilan dan treat", "Snack Anjing" },
                    { 5, 3, "Pakan hamster dan kelinci", "Pakan Hewan Kecil" },
                    { 6, 3, "Perlengkapan kandang", "Kandang & Aksesori" },
                    { 7, 4, "Pakan harian burung", "Pakan Burung" },
                    { 8, 4, "Vitamin dan perawatan burung", "Vitamin Burung" },
                    { 9, 5, "Pakan ikan hias", "Pakan Ikan" },
                    { 10, 5, "Filter dan perawatan air", "Perawatan Akuarium" }
                });

            migrationBuilder.InsertData(
                table: "TransaksiPenjualan",
                columns: new[] { "Id", "GrandTotal", "MetodePembayaran", "NoInvoice", "PelangganId", "Ppn", "Subtotal", "TanggalTransaksi", "UserId" },
                values: new object[,]
                {
                    { 1, 292125m, "QRIS", "INV-20260601-001", 1, 7125m, 285000m, new DateTime(2026, 6, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 2, 200900m, "Tunai", "INV-20260602-001", 2, 4900m, 196000m, new DateTime(2026, 6, 2, 11, 30, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, 77900m, "Kartu Debit", "INV-20260603-001", 3, 1900m, 76000m, new DateTime(2026, 6, 3, 13, 15, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 4, 118900m, "QRIS", "INV-20260604-001", 4, 2900m, 116000m, new DateTime(2026, 6, 4, 9, 45, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 5, 35875m, "Tunai", "INV-20260605-001", 5, 875m, 35000m, new DateTime(2026, 6, 5, 16, 20, 0, 0, DateTimeKind.Unspecified), 1 }
                });

            migrationBuilder.InsertData(
                table: "ProdukPetshop",
                columns: new[] { "Id", "BeratKemasan", "BrandSupplierId", "HargaSatuan", "KategoriProdukId", "KodeProduk", "NamaProduk", "Stok" },
                values: new object[,]
                {
                    { 1, 2m, 1, 285000m, 1, "PRD-001", "Royal Canin Indoor 2kg", 24 },
                    { 2, 1.2m, 2, 89000m, 1, "PRD-002", "Whiskas Tuna 1.2kg", 38 },
                    { 3, 1.5m, 3, 210000m, 1, "PRD-003", "Pro Plan Adult Cat 1.5kg", 17 },
                    { 4, 5m, 6, 72000m, 2, "PRD-004", "Vitakraft Pasir Kucing 5kg", 31 },
                    { 5, 1.5m, 5, 98000m, 3, "PRD-005", "Pedigree Adult Beef 1.5kg", 29 },
                    { 6, 2.5m, 3, 345000m, 3, "PRD-006", "Pro Plan Small Breed 2.5kg", 12 },
                    { 7, 0.27m, 5, 58000m, 4, "PRD-007", "Pedigree Dentastix 270g", 20 },
                    { 8, 1m, 6, 76000m, 5, "PRD-008", "Vitakraft Menu Vital 1kg", 16 },
                    { 9, 1m, 4, 42000m, 5, "PRD-009", "Bolt Pakan Kelinci 1kg", 22 },
                    { 10, 0.5m, 6, 65000m, 6, "PRD-010", "Vitakraft Hay Timothy 500g", 15 },
                    { 11, 0.5m, 4, 28000m, 7, "PRD-011", "Bolt Pakan Burung 500g", 42 },
                    { 12, 0.03m, 6, 39000m, 8, "PRD-012", "Vitakraft Vitamin Burung 30ml", 18 },
                    { 13, 0.25m, 4, 19000m, 9, "PRD-013", "Bolt Pakan Ikan 250g", 50 },
                    { 14, 0.1m, 6, 35000m, 9, "PRD-014", "Vitakraft Menu Vital Fish 100g", 26 },
                    { 15, 0.25m, 1, 55000m, 10, "PRD-015", "Royal Canin Aquarium Care 250ml", 14 }
                });

            migrationBuilder.InsertData(
                table: "DetailTransaksi",
                columns: new[] { "Id", "HargaSatuan", "JumlahBeli", "ProdukPetshopId", "TotalItem", "TransaksiPenjualanId" },
                values: new object[,]
                {
                    { 1, 285000m, 1, 1, 285000m, 1 },
                    { 2, 98000m, 2, 5, 196000m, 2 },
                    { 3, 76000m, 1, 8, 76000m, 3 },
                    { 4, 58000m, 2, 7, 116000m, 4 },
                    { 5, 35000m, 1, 14, 35000m, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetailTransaksi_ProdukPetshopId",
                table: "DetailTransaksi",
                column: "ProdukPetshopId");

            migrationBuilder.CreateIndex(
                name: "IX_DetailTransaksi_TransaksiPenjualanId",
                table: "DetailTransaksi",
                column: "TransaksiPenjualanId");

            migrationBuilder.CreateIndex(
                name: "IX_KategoriProduk_JenisHewanId",
                table: "KategoriProduk",
                column: "JenisHewanId");

            migrationBuilder.CreateIndex(
                name: "IX_Pelanggan_KodePelanggan",
                table: "Pelanggan",
                column: "KodePelanggan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProdukPetshop_BrandSupplierId",
                table: "ProdukPetshop",
                column: "BrandSupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_ProdukPetshop_KategoriProdukId",
                table: "ProdukPetshop",
                column: "KategoriProdukId");

            migrationBuilder.CreateIndex(
                name: "IX_ProdukPetshop_KodeProduk",
                table: "ProdukPetshop",
                column: "KodeProduk",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransaksiPenjualan_NoInvoice",
                table: "TransaksiPenjualan",
                column: "NoInvoice",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransaksiPenjualan_PelangganId",
                table: "TransaksiPenjualan",
                column: "PelangganId");

            migrationBuilder.CreateIndex(
                name: "IX_TransaksiPenjualan_UserId",
                table: "TransaksiPenjualan",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetailTransaksi");

            migrationBuilder.DropTable(
                name: "ProdukPetshop");

            migrationBuilder.DropTable(
                name: "TransaksiPenjualan");

            migrationBuilder.DropTable(
                name: "BrandSupplier");

            migrationBuilder.DropTable(
                name: "KategoriProduk");

            migrationBuilder.DropTable(
                name: "Pelanggan");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "JenisHewan");
        }
    }
}
