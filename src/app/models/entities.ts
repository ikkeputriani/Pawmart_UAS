export interface Users {
  id: number;
  username: string;
  passwordHash: string;
  namaLengkap: string;
  role: string;
}

export interface JenisHewan {
  id: number;
  kodeHewan: string;
  namaHewan: string;
  deskripsi: string | null;
}

export interface KategoriProduk {
  id: number;
  jenisHewanId: number;
  namaKategori: string;
  keterangan: string | null;
}

export interface BrandSupplier {
  id: number;
  namaBrand: string;
  namaSupplier: string;
  kontakSupplier: string | null;
  asalNegara: string | null;
}

export interface ProdukPetshop {
  id: number;
  kodeProduk: string;
  kategoriProdukId: number;
  brandSupplierId: number;
  namaProduk: string;
  beratKemasan: number;
  hargaSatuan: number;
  stok: number;
  brandSupplier?: BrandSupplier | null;
}

export interface Pelanggan {
  id: number;
  kodePelanggan: string;
  namaPelanggan: string;
  noTelepon: string;
  tierMember: string;
  namaHewanPeliharaan: string | null;
}

export interface DetailTransaksi {
  id: number;
  transaksiPenjualanId: number;
  produkPetshopId: number;
  hargaSatuan: number;
  jumlahBeli: number;
  totalItem: number;
  produkPetshop?: ProdukPetshop | null;
}

export interface TransaksiPenjualan {
  id: number;
  noInvoice: string;
  tanggalTransaksi: string;
  pelangganId: number;
  userId: number;
  metodePembayaran: string;
  subtotal: number;
  ppn: number;
  grandTotal: number;
  stockDeducted?: boolean;
  pelanggan?: Pelanggan | null;
  detailTransaksis: DetailTransaksi[];
}

export interface DetailTransaksiInput {
  produkPetshopId: number;
  jumlahBeli: number;
}

export interface TransaksiInput {
  noInvoice: string | null;
  tanggalTransaksi: string;
  pelangganId: number;
  userId: number;
  metodePembayaran: string;
  detailTransaksis: DetailTransaksiInput[];
}
