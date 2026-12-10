# PawMart Commerce - Sistem Transaksi Penjualan Petshop

Aplikasi full-stack untuk mengelola master data petshop dan transaksi penjualan.

## Tech Stack

- **Front-end:** Angular 21, TypeScript, AdminLTE 4 (Bootstrap 5), Reactive Forms
- **Back-end:** ASP.NET Core 8 Web API, Entity Framework Core 8
- **Database:** SQLite

## Akun demo

| Role | Username | Password |
|---|---|---|
| Admin | `admin` | `admin123` |
| Kasir | `kasir` | `kasir123` |

Aplikasi membuat hash password demo menggunakan ASP.NET Core PasswordHasher saat startup. Password tidak disimpan dalam bentuk teks biasa di database.

## Prasyarat

- .NET 8 SDK
- Node.js 20.19+ dan npm

## Menjalankan Back-End

Dari root proyek:

```powershell
cd backend\PawMart.Api
dotnet restore
dotnet run
```

API berjalan di `http://localhost:5080`. EF Core menerapkan migration dan seed database SQLite secara otomatis saat aplikasi dimulai.

Migration yang tersedia:

- `InitialCreate` — membuat skema dan sample data awal
- `ExpandPawMartCatalog` — menambahkan sample katalog untuk database yang sudah ada

Jika perlu menjalankan migration secara manual:

```powershell
cd backend\PawMart.Api
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update
dotnet run
```

## Menjalankan Front-End

Buka terminal baru dari root proyek:

```powershell
npm install
npx ng serve
```

Buka `http://localhost:4200`, lalu login dengan akun demo di atas. Pastikan API berjalan terlebih dahulu; Angular memanggil API pada `http://localhost:5080`.

Build produksi front-end:

```powershell
npm run build
```

## Fitur utama

- Login API dengan password hash, route guard untuk halaman admin, dan Logout.
- Dashboard berisi total transaksi, pendapatan, dan PPN.
- CRUD Jenis Hewan, Kategori Produk, Brand & Supplier, Produk Petshop, dan Pelanggan.
- Dropdown relasi berdasarkan data API pada form master.
- Transaksi dengan cascading dropdown, PPN otomatis 2,5%, pencarian, sorting, edit/hapus, dan bulk delete.
- Sample database: **12 jenis hewan, 24 kategori, 20 brand/supplier, 95 produk, 35 pelanggan, dan 5 transaksi**.
- Data tambahan meliputi Landak Mini, Ayam Hias, Merpati, dan Ferret, lengkap dengan kategori pakan, vitamin, perawatan, serta aksesori.

## Endpoint API

- Login: `POST /api/Auth/login`
- CRUD master: `/api/Users`, `/api/JenisHewan`, `/api/KategoriProduk`, `/api/BrandSupplier`, `/api/ProdukPetshop`, `/api/Pelanggan`
- CRUD transaksi: `/api/TransaksiPenjualan`
- Dropdown kategori berdasarkan hewan: `/api/KategoriProduk/by-hewan/{jenisHewanId}`
- Dropdown produk berdasarkan kategori: `/api/ProdukPetshop/by-kategori/{kategoriProdukId}`
- Bulk delete transaksi: `POST /api/TransaksiPenjualan/bulk-delete`, body contoh: `[1,2]`
