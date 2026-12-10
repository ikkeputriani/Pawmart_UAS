import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from './api-base';
import { TransaksiInput, TransaksiPenjualan } from '../models/entities';

@Injectable({ providedIn: 'root' })
export class TransaksiPenjualanService {
  private readonly http = inject(HttpClient);
  private readonly url = `${API_URL}/TransaksiPenjualan`;

  getAll(): Observable<TransaksiPenjualan[]> {
    return this.http.get<TransaksiPenjualan[]>(this.url);
  }

  get(id: number): Observable<TransaksiPenjualan> {
    return this.http.get<TransaksiPenjualan>(`${this.url}/${id}`);
  }

  create(value: TransaksiInput): Observable<void> {
    return this.http.post<void>(this.url, value);
  }

  update(id: number, value: TransaksiInput): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, value);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  bulkDelete(ids: number[]): Observable<{ deleted: number }> {
    return this.http.post<{ deleted: number }>(`${this.url}/bulk-delete`, ids);
  }
}
