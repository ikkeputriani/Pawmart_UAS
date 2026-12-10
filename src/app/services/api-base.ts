import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export const API_URL = 'http://localhost:5080/api';

export class CrudApi<T extends { id: number }> {
  protected readonly url: string;

  constructor(protected readonly http: HttpClient, resource: string) {
    this.url = `${API_URL}/${resource}`;
  }

  getAll(): Observable<T[]> {
    return this.http.get<T[]>(this.url);
  }

  get(id: number): Observable<T> {
    return this.http.get<T>(`${this.url}/${id}`);
  }

  create(value: Omit<T, 'id'> | T): Observable<T> {
    return this.http.post<T>(this.url, value);
  }

  update(id: number, value: T): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, value);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
