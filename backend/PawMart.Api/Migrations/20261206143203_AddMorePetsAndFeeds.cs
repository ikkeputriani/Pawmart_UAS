using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PawMart.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddMorePetsAndFeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "JenisHewan",
                columns: new[] { "Id", "Deskripsi", "KodeHewan", "NamaHewan" },
                values: new object[,]
                {
                    { 9, "Landak mini peliharaan dan hewan eksotik", "H-009", "Landak Mini" },
                    { 10, "Ayam hias dan unggas peliharaan", "H-010", "Ayam Hias" },
                    { 11, "Merpati hias dan balap", "H-011", "Merpati" },
                    { 12, "Ferret peliharaan", "H-012", "Ferret" }
                });

            migrationBuilder.InsertData(
                table: "KategoriProduk",
                columns: new[] { "Id", "JenisHewanId", "Keterangan", "NamaKategori" },
                values: new object[,]
                {
                    { 17, 9, "Pakan harian dan camilan landak mini", "Pakan Landak Mini" },
                    { 18, 9, "Alas kandang, roda, dan perlengkapan perawatan", "Perawatan Landak Mini" },
                    { 19, 10, "Pakan biji-bijian dan pelet ayam hias", "Pakan Ayam Hias" },
                    { 20, 10, "Vitamin, mineral, dan perawatan unggas", "Vitamin & Perawatan Ayam" },
                    { 21, 11, "Campuran biji dan pelet merpati", "Pakan Merpati" },
                    { 22, 11, "Mineral grit dan suplemen merpati", "Suplemen & Mineral Merpati" },
                    { 23, 12, "Pakan tinggi protein khusus ferret", "Pakan Ferret" },
                    { 24, 12, "Higiene, mainan, dan perlengkapan ferret", "Perawatan & Aksesori Ferret" }
                });

            migrationBuilder.InsertData(
                table: "ProdukPetshop",
                columns: new[] { "Id", "BeratKemasan", "BrandSupplierId", "HargaSatuan", "KategoriProdukId", "KodeProduk", "NamaProduk", "Stok" },
                values: new object[,]
                {
                    { 64, 0.6m, 6, 98000m, 17, "PRD-064", "Vitakraft Hedgehog Daily Food 600g", 14 },
                    { 65, 0.5m, 8, 87000m, 17, "PRD-065", "Equilibrio Hedgehog Adult 500g", 11 },
                    { 66, 0.1m, 12, 39000m, 17, "PRD-066", "SmartHeart Hedgehog Treats 100g", 19 },
                    { 67, 0.25m, 7, 52000m, 17, "PRD-067", "Me-O Hedgehog Insect Mix 250g", 16 },
                    { 68, 1m, 15, 68000m, 18, "PRD-068", "Tetra Small Pet Paper Bedding 1kg", 12 },
                    { 69, 0.9m, 6, 175000m, 18, "PRD-069", "Vitakraft Hedgehog Exercise Wheel 28cm", 5 },
                    { 70, 0.45m, 20, 92000m, 18, "PRD-070", "Marina Hedgehog Hideout House", 8 },
                    { 71, 0.25m, 12, 46000m, 18, "PRD-071", "SmartHeart Small Animal Shampoo 250ml", 13 },
                    { 72, 1m, 4, 32000m, 19, "PRD-072", "Bolt Poultry Layer Pellets 1kg", 30 },
                    { 73, 1m, 16, 45000m, 19, "PRD-073", "Sera Country Chicken Feed 1kg", 22 },
                    { 74, 1m, 18, 39000m, 19, "PRD-074", "Tropical Backyard Poultry Grain 1kg", 18 },
                    { 75, 0.5m, 7, 28000m, 19, "PRD-075", "Me-O Chicken Treat Corn Mix 500g", 25 },
                    { 76, 0.03m, 6, 41000m, 20, "PRD-076", "Vitakraft Poultry Multivitamin 30ml", 16 },
                    { 77, 0.25m, 16, 54000m, 20, "PRD-077", "Sera Calcium Plus Poultry 250g", 12 },
                    { 78, 0.5m, 19, 67000m, 20, "PRD-078", "JBL Coop Care Disinfectant 500ml", 9 },
                    { 79, 0.1m, 12, 29000m, 20, "PRD-079", "SmartHeart Poultry Electrolyte 100g", 20 },
                    { 80, 1m, 4, 35000m, 21, "PRD-080", "Bolt Pigeon Grain Mix 1kg", 28 },
                    { 81, 1m, 18, 48000m, 21, "PRD-081", "Tropical Pigeon Performance Mix 1kg", 17 },
                    { 82, 0.75m, 16, 62000m, 21, "PRD-082", "Sera Pigeon Breeding Pellets 750g", 13 },
                    { 83, 0.5m, 7, 27000m, 21, "PRD-083", "Me-O Pigeon Seed Blend 500g", 24 },
                    { 84, 0.5m, 19, 38000m, 22, "PRD-084", "JBL Pigeon Mineral Grit 500g", 16 },
                    { 85, 0.03m, 6, 43000m, 22, "PRD-085", "Vitakraft Bird & Pigeon Vitamin 30ml", 14 },
                    { 86, 0.1m, 16, 25000m, 22, "PRD-086", "Sera Pigeon Calcium Block 100g", 22 },
                    { 87, 0.1m, 12, 31000m, 22, "PRD-087", "SmartHeart Pigeon Recovery Electrolyte 100g", 11 },
                    { 88, 1m, 9, 225000m, 23, "PRD-088", "Orijen Ferret Complete 1kg", 8 },
                    { 89, 1m, 11, 198000m, 23, "PRD-089", "Hill's Ferret Nutrition 1kg", 7 },
                    { 90, 0.8m, 8, 156000m, 23, "PRD-090", "Equilibrio Ferret High Protein 800g", 10 },
                    { 91, 0.1m, 14, 58000m, 23, "PRD-091", "Acana Ferret Treat Bites 100g", 15 },
                    { 92, 0.25m, 6, 64000m, 24, "PRD-092", "Vitakraft Ferret Shampoo 250ml", 12 },
                    { 93, 0.35m, 20, 112000m, 24, "PRD-093", "Marina Ferret Hammock Bed", 6 },
                    { 94, 2m, 12, 59000m, 24, "PRD-094", "SmartHeart Ferret Litter 2kg", 14 },
                    { 95, 0.3m, 15, 78000m, 24, "PRD-095", "Tetra Ferret Tunnel Toy", 9 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "ProdukPetshop",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "KategoriProduk",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "JenisHewan",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "JenisHewan",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "JenisHewan",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "JenisHewan",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}
