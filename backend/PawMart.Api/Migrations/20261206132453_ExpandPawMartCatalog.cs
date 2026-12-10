using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PawMart.Api.Migrations
{
    /// <inheritdoc />
    public partial class ExpandPawMartCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BrandSupplier",
                columns: new[] { "Id", "AsalNegara", "KontakSupplier", "NamaBrand", "NamaSupplier" },
                values: new object[,]
                {
                    { 7, "Thailand", "021-555-0107", "Me-O", "PT Perfect Companion Indonesia" },
                    { 8, "Brasil", "021-555-0108", "Equilibrio", "PT Central Proteina Prima" },
                    { 9, "Kanada", "021-555-0109", "Orijen", "Champion Petfoods Indonesia" },
                    { 10, "Kanada", "021-555-0110", "Acana", "Champion Petfoods Indonesia" },
                    { 11, "Amerika Serikat", "021-555-0111", "Hill's Science Diet", "PT Hill's Pet Nutrition" },
                    { 12, "Thailand", "021-555-0112", "SmartHeart", "PT Perfect Companion Indonesia" },
                    { 13, "Jerman", "021-555-0113", "Happy Cat", "Interquell Indonesia" },
                    { 14, "Jerman", "021-555-0114", "Happy Dog", "Interquell Indonesia" },
                    { 15, "Jerman", "021-555-0115", "Tetra", "Tetra Indonesia" },
                    { 16, "Jerman", "021-555-0116", "Sera", "Sera Indonesia" },
                    { 17, "Jepang", "021-555-0117", "Hikari", "Hikari Indonesia" },
                    { 18, "Polandia", "021-555-0118", "Tropical", "Tropical Indonesia" },
                    { 19, "Jerman", "021-555-0119", "JBL", "JBL Indonesia" },
                    { 20, "Kanada", "021-555-0120", "Marina", "Marina Indonesia" }
                });

            migrationBuilder.InsertData(
                table: "JenisHewan",
                columns: new[] { "Id", "Deskripsi", "KodeHewan", "NamaHewan" },
                values: new object[,]
                {
                    { 6, "Reptil peliharaan seperti gecko dan ular", "H-006", "Reptil" },
                    { 7, "Kura-kura air dan darat", "H-007", "Kura-kura" },
                    { 8, "Mamalia kecil nokturnal", "H-008", "Sugar Glider" }
                });

            migrationBuilder.InsertData(
                table: "Pelanggan",
                columns: new[] { "Id", "KodePelanggan", "NamaHewanPeliharaan", "NamaPelanggan", "NoTelepon", "TierMember" },
                values: new object[,]
                {
                    { 6, "PLG-006", "Mochi", "Alya Maharani", "081234568001", "Silver" },
                    { 7, "PLG-007", "Rocky", "Bima Saputra", "081234568002", "Bronze" },
                    { 8, "PLG-008", "Luna", "Citra Wulandari", "081234568003", "Gold" },
                    { 9, "PLG-009", "Oyen", "Dimas Kurniawan", "081234568004", "Silver" },
                    { 10, "PLG-010", "Snowy", "Eka Pratiwi", "081234568005", "Bronze" },
                    { 11, "PLG-011", "Choco", "Farhan Akbar", "081234568006", "Silver" },
                    { 12, "PLG-012", "Mimi", "Gita Permata", "081234568007", "Gold" },
                    { 13, "PLG-013", "Kiko", "Hendra Gunawan", "081234568008", "Bronze" },
                    { 14, "PLG-014", "Puffy", "Intan Puspita", "081234568009", "Silver" },
                    { 15, "PLG-015", "Jojo", "Joko Santoso", "081234568010", "Bronze" },
                    { 16, "PLG-016", "Momo", "Kartika Sari", "081234568011", "Gold" },
                    { 17, "PLG-017", "Bolu", "Lukman Hakim", "081234568012", "Silver" },
                    { 18, "PLG-018", "Kiwi", "Maya Anggraini", "081234568013", "Bronze" },
                    { 19, "PLG-019", "Coco", "Nanda Firmansyah", "081234568014", "Silver" },
                    { 20, "PLG-020", "Bintang", "Olivia Tan", "081234568015", "Gold" },
                    { 21, "PLG-021", "Loli", "Putri Amelia", "081234568016", "Bronze" },
                    { 22, "PLG-022", "Taro", "Qori Azzahra", "081234568017", "Silver" },
                    { 23, "PLG-023", "Benny", "Raka Pradana", "081234568018", "Bronze" },
                    { 24, "PLG-024", "Piko", "Salma Nabila", "081234568019", "Gold" },
                    { 25, "PLG-025", "Cici", "Taufik Hidayat", "081234568020", "Silver" },
                    { 26, "PLG-026", "Dodo", "Umi Kalsum", "081234568021", "Bronze" },
                    { 27, "PLG-027", "Milo Jr", "Vina Oktavia", "081234568022", "Silver" },
                    { 28, "PLG-028", "Biscuit", "Wahyu Nugroho", "081234568023", "Gold" },
                    { 29, "PLG-029", "Kuro", "Xavier Wijaya", "081234568024", "Bronze" },
                    { 30, "PLG-030", "Tutu", "Yuni Kartika", "081234568025", "Silver" },
                    { 31, "PLG-031", "Nana", "Zahra Fitriani", "081234568026", "Gold" },
                    { 32, "PLG-032", "Rio", "Agus Setiawan", "081234568027", "Bronze" },
                    { 33, "PLG-033", "Panda", "Bella Anindya", "081234568028", "Silver" },
                    { 34, "PLG-034", "Ginger", "Cahyo Prakoso", "081234568029", "Bronze" },
                    { 35, "PLG-035", "Mawar", "Dian Safitri", "081234568030", "Gold" }
                });

            migrationBuilder.InsertData(
                table: "ProdukPetshop",
                columns: new[] { "Id", "BeratKemasan", "BrandSupplierId", "HargaSatuan", "KategoriProdukId", "KodeProduk", "NamaProduk", "Stok" },
                values: new object[,]
                {
                    { 26, 0.07m, 5, 22000m, 4, "PRD-026", "Pedigree Rodeo Beef 70g", 35 },
                    { 28, 0.4m, 6, 49000m, 5, "PRD-028", "Vitakraft Hamster Crispy Muesli 400g", 22 },
                    { 32, 0.35m, 6, 115000m, 6, "PRD-032", "Vitakraft Rodent Wooden House", 7 },
                    { 37, 0.025m, 6, 44000m, 8, "PRD-037", "Vitakraft Bird Pro Vita 25ml", 13 }
                });

            migrationBuilder.InsertData(
                table: "KategoriProduk",
                columns: new[] { "Id", "JenisHewanId", "Keterangan", "NamaKategori" },
                values: new object[,]
                {
                    { 11, 6, "Pakan gecko, ular, dan reptil kecil", "Pakan Reptil" },
                    { 12, 6, "Lampu, substrat, dan perlengkapan terarium", "Habitat Reptil" },
                    { 13, 7, "Pakan kura-kura air dan darat", "Pakan Kura-kura" },
                    { 14, 7, "Filter dan dekorasi habitat kura-kura", "Kolam & Akuarium Kura-kura" },
                    { 15, 8, "Pakan dan suplemen sugar glider", "Pakan Sugar Glider" },
                    { 16, 8, "Kandang, pouch, dan aksesori", "Kandang & Aksesori Sugar Glider" }
                });

            migrationBuilder.InsertData(
                table: "ProdukPetshop",
                columns: new[] { "Id", "BeratKemasan", "BrandSupplierId", "HargaSatuan", "KategoriProdukId", "KodeProduk", "NamaProduk", "Stok" },
                values: new object[,]
                {
                    { 16, 1.2m, 7, 78000m, 1, "PRD-016", "Me-O Tuna Adult Cat 1.2kg", 32 },
                    { 17, 1.5m, 8, 168000m, 1, "PRD-017", "Equilibrio Adult Cat 1.5kg", 18 },
                    { 18, 1.8m, 9, 425000m, 1, "PRD-018", "Orijen Original Cat 1.8kg", 9 },
                    { 19, 5m, 10, 125000m, 2, "PRD-019", "Acana Cat Litter Natural 5kg", 21 },
                    { 20, 1.5m, 11, 238000m, 2, "PRD-020", "Hill's Cat Care Hairball 1.5kg", 14 },
                    { 21, 0.4m, 12, 47000m, 2, "PRD-021", "SmartHeart Cat Shampoo 400ml", 25 },
                    { 22, 2m, 8, 145000m, 3, "PRD-022", "Equilibrio Adult Dog 2kg", 20 },
                    { 23, 2m, 9, 465000m, 3, "PRD-023", "Orijen Original Dog 2kg", 8 },
                    { 24, 2m, 11, 298000m, 3, "PRD-024", "Hill's Science Diet Adult Dog 2kg", 12 },
                    { 25, 0.06m, 12, 29000m, 4, "PRD-025", "SmartHeart Creamy Dog Treat 4x15g", 30 },
                    { 27, 0.1m, 13, 52000m, 4, "PRD-027", "Happy Dog Soft Snack 100g", 17 },
                    { 29, 1m, 14, 85000m, 5, "PRD-029", "Acana Rabbit & Small Pet Hay 1kg", 16 },
                    { 30, 0.5m, 7, 39000m, 5, "PRD-030", "Me-O Small Pet Food 500g", 28 },
                    { 31, 1m, 15, 62000m, 6, "PRD-031", "Tetra Natural Bedding 1kg", 11 },
                    { 33, 0.25m, 12, 32000m, 6, "PRD-033", "SmartHeart Small Pet Water Bottle 250ml", 19 },
                    { 34, 0.5m, 16, 68000m, 7, "PRD-034", "Sera Vipan Nature Bird Food 500g", 15 },
                    { 35, 0.5m, 7, 36000m, 7, "PRD-035", "Me-O Canary Seed Mix 500g", 26 },
                    { 36, 0.5m, 12, 42000m, 7, "PRD-036", "SmartHeart Bird Daily Feed 500g", 21 },
                    { 38, 0.05m, 16, 71000m, 8, "PRD-038", "Sera Vitamin Plus Bird 50ml", 10 },
                    { 39, 0.08m, 7, 18000m, 8, "PRD-039", "Me-O Bird Calcium Block 80g", 33 },
                    { 40, 0.045m, 17, 39000m, 9, "PRD-040", "Hikari Tropical Micro Pellets 45g", 24 },
                    { 41, 0.052m, 15, 52000m, 9, "PRD-041", "TetraMin Flakes 52g", 18 },
                    { 42, 0.1m, 18, 47000m, 9, "PRD-042", "Tropical Supervit Granulat 100ml", 16 },
                    { 43, 0.1m, 19, 58000m, 10, "PRD-043", "JBL Biotopol Water Conditioner 100ml", 14 },
                    { 44, 0.3m, 20, 165000m, 10, "PRD-044", "Marina Internal Filter i25", 6 },
                    { 45, 0.025m, 17, 33000m, 10, "PRD-045", "Hikari Aquarium Algae Wafers 25g", 29 },
                    { 46, 0.05m, 17, 85000m, 11, "PRD-046", "Hikari Reptile Food Sticks 50g", 11 },
                    { 47, 0.25m, 19, 112000m, 11, "PRD-047", "JBL Iguana Food 250ml", 8 },
                    { 48, 0.1m, 18, 52000m, 11, "PRD-048", "Tropical Gecko Cricket Food 100g", 15 },
                    { 49, 0.2m, 19, 185000m, 12, "PRD-049", "JBL ReptilHeat Lamp 50W", 5 },
                    { 50, 4m, 20, 97000m, 12, "PRD-050", "Marina Reptile Terrarium Substrate 4L", 12 },
                    { 51, 0.1m, 16, 76000m, 12, "PRD-051", "Sera Reptil Professional Herbivor 100g", 9 },
                    { 52, 0.12m, 17, 64000m, 13, "PRD-052", "Hikari Turtle Sticks 120g", 18 },
                    { 53, 0.25m, 18, 79000m, 13, "PRD-053", "Tropical Biorept W 250ml", 13 },
                    { 54, 0.1m, 4, 24000m, 13, "PRD-054", "Bolt Pakan Kura-kura 100g", 31 },
                    { 55, 0.45m, 20, 148000m, 14, "PRD-055", "Marina Turtle Clean Filter", 7 },
                    { 56, 0.04m, 19, 37000m, 14, "PRD-056", "JBL Turtle Calcium Block", 20 },
                    { 57, 0.5m, 15, 89000m, 14, "PRD-057", "Tetra Turtle Habitat Basking Platform", 10 },
                    { 58, 0.5m, 8, 95000m, 15, "PRD-058", "Equilibrio Sugar Glider Complete 500g", 17 },
                    { 59, 0.25m, 6, 78000m, 15, "PRD-059", "Vitakraft Sugar Glider Nectar 250g", 14 },
                    { 60, 0.03m, 16, 49000m, 15, "PRD-060", "Sera Sugar Glider Vitamin Drops 30ml", 12 },
                    { 61, 3.8m, 12, 485000m, 16, "PRD-061", "SmartHeart Sugar Glider Cage 60cm", 4 },
                    { 62, 0.2m, 6, 69000m, 16, "PRD-062", "Vitakraft Cozy Sleeping Pouch", 15 },
                    { 63, 0.4m, 20, 125000m, 16, "PRD-063", "Marina Sugar Glider Exercise Wheel", 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Pelanggan",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "BrandSupplier",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "JenisHewan",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "JenisHewan",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "JenisHewan",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
