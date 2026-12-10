import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { CrudApi } from './api-base';
import { Users, JenisHewan, KategoriProduk, BrandSupplier, ProdukPetshop, Pelanggan } from '../models/entities';
import { Observable } from 'rxjs';
import { API_URL } from './api-base';

@Injectable({ providedIn: 'root' })
export class UsersService extends CrudApi<Users> {
  constructor() { super(inject(HttpClient), 'Users'); }
}

@Injectable({ providedIn: 'root' })
export class JenisHewanService extends CrudApi<JenisHewan> {
  constructor() { super(inject(HttpClient), 'JenisHewan'); }
}

@Injectable({ providedIn: 'root' })
export class KategoriProdukService extends CrudApi<KategoriProduk> {
  private readonly client = inject(HttpClient);
  constructor() { super(inject(HttpClient), 'KategoriProduk'); }

  byHewan(jenisHewanId: number): Observable<KategoriProduk[]> {
    return this.client.get<KategoriProduk[]>(`${API_URL}/KategoriProduk/by-hewan/${jenisHewanId}`);
  }
}

@Injectable({ providedIn: 'root' })
export class BrandSupplierService extends CrudApi<BrandSupplier> {
  constructor() { super(inject(HttpClient), 'BrandSupplier'); }
}

@Injectable({ providedIn: 'root' })
export class ProdukPetshopService extends CrudApi<ProdukPetshop> {
  private readonly client = inject(HttpClient);
  constructor() { super(inject(HttpClient), 'ProdukPetshop'); }

  byKategori(kategoriProdukId: number): Observable<ProdukPetshop[]> {
    return this.client.get<ProdukPetshop[]>(`${API_URL}/ProdukPetshop/by-kategori/${kategoriProdukId}`);
  }
}

@Injectable({ providedIn: 'root' })
export class PelangganService extends CrudApi<Pelanggan> {
  constructor() { super(inject(HttpClient), 'Pelanggan'); }
}
