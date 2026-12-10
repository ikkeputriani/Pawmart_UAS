import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from './api-base';

export type MasterResource =
  | 'JenisHewan'
  | 'KategoriProduk'
  | 'BrandSupplier'
  | 'ProdukPetshop'
  | 'Pelanggan'
  | 'Users';

export type MasterRecord = Record<string, string | number | null>;

@Injectable({ providedIn: 'root' })
export class MasterDataService {
  private readonly http = inject(HttpClient);

  getAll(resource: MasterResource): Observable<MasterRecord[]> {
    return this.http.get<MasterRecord[]>(`${API_URL}/${resource}`);
  }

  create(resource: MasterResource, value: MasterRecord): Observable<void> {
    return this.http.post<void>(`${API_URL}/${resource}`, value);
  }

  update(resource: MasterResource, id: number, value: MasterRecord): Observable<void> {
    return this.http.put<void>(`${API_URL}/${resource}/${id}`, value);
  }

  delete(resource: MasterResource, id: number): Observable<void> {
    return this.http.delete<void>(`${API_URL}/${resource}/${id}`);
  }
}
