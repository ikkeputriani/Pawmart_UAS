import { NgFor, NgIf } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { MasterDataService, MasterRecord, MasterResource } from '../../services/master-data.service';

interface FieldDefinition {
  key: string;
  label: string;
  type?: 'text' | 'number' | 'password' | 'select';
  optionSource?: 'animals' | 'categories' | 'brands';
}

interface SelectOption {
  id: number;
  label: string;
}

interface ResourceDefinition {
  resource: MasterResource;
  title: string;
  fields: FieldDefinition[];
}

const RESOURCES: Record<string, ResourceDefinition> = {
  'jenis-hewan': { resource: 'JenisHewan', title: 'Jenis Hewan', fields: [
    { key: 'kodeHewan', label: 'Kode Hewan' }, { key: 'namaHewan', label: 'Nama Hewan' }, { key: 'deskripsi', label: 'Deskripsi' },
  ] },
  'kategori-produk': { resource: 'KategoriProduk', title: 'Kategori Produk', fields: [
    { key: 'jenisHewanId', label: 'Jenis Hewan', type: 'select', optionSource: 'animals' }, { key: 'namaKategori', label: 'Nama Kategori' }, { key: 'keterangan', label: 'Keterangan' },
  ] },
  'brand-supplier': { resource: 'BrandSupplier', title: 'Brand & Supplier', fields: [
    { key: 'namaBrand', label: 'Nama Brand' }, { key: 'namaSupplier', label: 'Nama Supplier' }, { key: 'kontakSupplier', label: 'Kontak Supplier' }, { key: 'asalNegara', label: 'Asal Negara' },
  ] },
  'produk-petshop': { resource: 'ProdukPetshop', title: 'Produk Petshop', fields: [
    { key: 'kodeProduk', label: 'Kode Produk' },
    { key: 'kategoriProdukId', label: 'Kategori Produk', type: 'select', optionSource: 'categories' },
    { key: 'brandSupplierId', label: 'Brand & Supplier', type: 'select', optionSource: 'brands' },
    { key: 'namaProduk', label: 'Nama Produk' },
    { key: 'beratKemasan', label: 'Berat Kemasan (kg)', type: 'number' }, { key: 'hargaSatuan', label: 'Harga Satuan (Rp)', type: 'number' }, { key: 'stok', label: 'Stok', type: 'number' },
  ] },
  pelanggan: { resource: 'Pelanggan', title: 'Pelanggan', fields: [
    { key: 'kodePelanggan', label: 'Kode Pelanggan' }, { key: 'namaPelanggan', label: 'Nama Pelanggan' },
    { key: 'noTelepon', label: 'No. Telepon' }, { key: 'tierMember', label: 'Tier Member' }, { key: 'namaHewanPeliharaan', label: 'Nama Hewan' },
  ] },
  users: { resource: 'Users', title: 'Pengguna', fields: [
    { key: 'username', label: 'Username' }, { key: 'passwordHash', label: 'Password Hash', type: 'password' }, { key: 'namaLengkap', label: 'Nama Lengkap' }, { key: 'role', label: 'Role' },
  ] },
};

@Component({
  selector: 'app-master-data',
  standalone: true,
  imports: [NgFor, NgIf, FormsModule],
  template: `
    <section class="content-header"><div class="container-fluid"><h1>{{ definition?.title || 'Master Data' }}</h1></div></section>
    <section class="content"><div class="container-fluid">
      <div class="card card-primary">
        <div class="card-header"><h3 class="card-title">{{ editingId ? 'Edit' : 'Tambah' }} {{ definition?.title }}</h3></div>
        <form (ngSubmit)="save()">
          <div class="card-body"><div class="row">
            <div class="form-group col-md-6" *ngFor="let field of definition?.fields">
              <label [for]="field.key">{{ field.label }}</label>
              <ng-container *ngIf="field.type === 'select'; else inputField">
                <select class="form-control" [id]="field.key" [name]="field.key" [(ngModel)]="draft[field.key]" required>
                  <option [ngValue]="null" disabled>Pilih {{ field.label.toLowerCase() }}</option>
                  <option *ngFor="let option of optionsFor(field)" [ngValue]="option.id">{{ option.label }}</option>
                </select>
              </ng-container>
              <ng-template #inputField>
                <input class="form-control" [id]="field.key" [name]="field.key"
                  [type]="field.type === 'number' || field.type === 'password' ? field.type : 'text'"
                  [(ngModel)]="draft[field.key]" [required]="isRequired(field.key)">
              </ng-template>
            </div>
          </div></div>
          <div class="card-footer">
            <button class="btn btn-primary" type="submit" [disabled]="busy">{{ editingId ? 'Simpan Perubahan' : 'Tambah Data' }}</button>
            <button class="btn btn-secondary ms-2" type="button" (click)="reset()">Batal</button>
          </div>
        </form>
      </div>
      <div class="alert alert-danger" *ngIf="error">{{ error }}</div>
      <div class="card">
        <div class="card-header d-flex align-items-center flex-wrap">
          <h3 class="card-title me-auto">Daftar {{ definition?.title }}</h3>
          <select class="form-control form-control-sm master-search-field" aria-label="Filter berdasarkan kolom"
            [value]="searchField" (change)="setSearchField($event)">
            <option value="all">Semua kolom</option>
            <option *ngFor="let field of definition?.fields" [value]="field.key">{{ field.label }}</option>
          </select>
          <input #masterSearch class="form-control form-control-sm master-search" type="search" aria-label="Cari data"
            placeholder="Cari data..." [value]="search" (input)="setSearch($event)">
        </div>
        <div class="card-body table-responsive p-0"><table class="table table-hover text-nowrap">
          <thead><tr><th *ngFor="let field of definition?.fields">
            <button type="button" class="filter-button" [class.active]="searchField === field.key"
              (click)="selectSearchField(field.key, masterSearch)">{{ field.label }}</button>
            <button type="button" class="sort-button" [attr.aria-label]="'Urutkan berdasarkan ' + field.label"
              [title]="'Urutkan berdasarkan ' + field.label" (click)="sortBy(field)">
              {{ sortKey === field.key ? sortAscending ? '▲' : '▼' : '↕' }}
            </button>
          </th><th>Aksi</th></tr></thead>
          <tbody><tr *ngFor="let row of filteredRows">
            <td *ngFor="let field of definition?.fields">{{ displayValue(row, field) }}</td>
            <td><button class="btn btn-sm btn-info me-1" (click)="edit(row)">Edit</button><button class="btn btn-sm btn-danger" (click)="remove(row)">Hapus</button></td>
          </tr><tr *ngIf="filteredRows.length === 0"><td [attr.colspan]="(definition?.fields?.length || 0) + 1" class="text-center text-muted p-4">
            {{ rows.length === 0 ? 'Tidak ada data.' : 'Data tidak ditemukan.' }}
          </td></tr></tbody>
        </table></div>
      </div>
    </div></section>
  `,
  styles: [`
    .master-search { width: min(100%, 280px); }
    .master-search-field { width: min(100%, 190px); margin-right: .5rem; }
    .sort-button { border: 0; background: transparent; color: inherit; cursor: pointer; }
    .filter-button { border: 0; padding: 0; background: transparent; color: inherit; font: inherit; cursor: pointer; }
    .filter-button.active { color: #0d6efd; }
  `],
})
export class MasterDataComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly service = inject(MasterDataService);
  private readonly changeDetector = inject(ChangeDetectorRef);
  definition?: ResourceDefinition;
  rows: MasterRecord[] = [];
  draft: MasterRecord = {};
  animals: SelectOption[] = [];
  categories: SelectOption[] = [];
  brands: SelectOption[] = [];
  editingId = 0;
  busy = false;
  error = '';
  search = '';
  searchField = 'all';
  sortKey = '';
  sortAscending = true;

  get filteredRows(): MasterRecord[] {
    const query = this.search.trim().toLocaleLowerCase();
    const fields = this.definition?.fields || [];
    const rows = this.rows.filter((row) => {
      if (!query) return true;
      const searchableFields = this.searchField === 'all'
        ? fields
        : fields.filter((field) => field.key === this.searchField);
      return searchableFields.some((field) =>
        String(this.displayValue(row, field)).toLocaleLowerCase().includes(query));
    });
    const sortField = fields.find((field) => field.key === this.sortKey);
    if (!sortField) return rows;
    return rows.sort((a, b) => {
      const left = this.displayValue(a, sortField);
      const right = this.displayValue(b, sortField);
      const comparison = sortField.type === 'number'
        ? Number(left) - Number(right)
        : String(left).localeCompare(String(right), undefined, { numeric: true, sensitivity: 'base' });
      return this.sortAscending ? comparison : -comparison;
    });
  }

  ngOnInit(): void {
    this.loadOptions();
    this.route.data.subscribe((data) => {
      const key = typeof data['resource'] === 'string'
        ? data['resource']
        : this.route.snapshot.paramMap.get('resource') || '';
      this.activateResource(key);
    });
    this.route.paramMap.subscribe((params) => {
      if (!this.route.snapshot.data['resource']) this.activateResource(params.get('resource') || '');
    });
  }

  private activateResource(key: string): void {
    const definition = RESOURCES[key];
    if (this.definition?.resource === definition?.resource) return;
    this.definition = definition;
    this.search = '';
    this.searchField = 'all';
    this.sortKey = '';
    this.sortAscending = true;
    this.reset();
    if (definition) this.load();
  }

  private loadOptions(): void {
    this.service.getAll('JenisHewan').subscribe({
      next: (items) => {
        this.animals = items.map((item) => ({ id: Number(item['id']), label: String(item['namaHewan']) }));
        this.changeDetector.markForCheck();
      },
      error: () => { this.error = 'Daftar jenis hewan gagal dimuat.'; this.changeDetector.markForCheck(); },
    });
    this.service.getAll('KategoriProduk').subscribe({
      next: (items) => {
        this.categories = items.map((item) => ({ id: Number(item['id']), label: String(item['namaKategori']) }));
        this.changeDetector.markForCheck();
      },
      error: () => { this.error = 'Daftar kategori produk gagal dimuat.'; this.changeDetector.markForCheck(); },
    });
    this.service.getAll('BrandSupplier').subscribe({
      next: (items) => {
        this.brands = items.map((item) => ({
          id: Number(item['id']),
          label: `${String(item['namaBrand'])} — ${String(item['namaSupplier'])}`,
        }));
        this.changeDetector.markForCheck();
      },
      error: () => { this.error = 'Daftar brand dan supplier gagal dimuat.'; this.changeDetector.markForCheck(); },
    });
  }

  optionsFor(field: FieldDefinition): SelectOption[] {
    switch (field.optionSource) {
      case 'animals': return this.animals;
      case 'categories': return this.categories;
      case 'brands': return this.brands;
      default: return [];
    }
  }

  displayValue(row: MasterRecord, field: FieldDefinition): string | number {
    const value = row[field.key];
    if (value === null || value === undefined) return '—';
    if (field.type === 'select') {
      return this.optionsFor(field).find((option) => option.id === Number(value))?.label || String(value);
    }
    return value;
  }

  setSearch(event: Event): void {
    this.search = (event.target as HTMLInputElement).value;
  }

  setSearchField(event: Event): void {
    this.searchField = (event.target as HTMLSelectElement).value;
  }

  selectSearchField(key: string, searchInput: HTMLInputElement): void {
    this.searchField = key;
    searchInput.focus();
  }

  sortBy(field: FieldDefinition): void {
    if (this.sortKey === field.key) this.sortAscending = !this.sortAscending;
    else {
      this.sortKey = field.key;
      this.sortAscending = true;
    }
  }

  isRequired(key: string): boolean {
    return !['deskripsi', 'keterangan', 'namaHewanPeliharaan', 'kontakSupplier', 'asalNegara'].includes(key);
  }

  load(): void {
    if (!this.definition) return;
    this.service.getAll(this.definition.resource).subscribe({
      next: (items) => { this.rows = items; this.error = ''; this.changeDetector.markForCheck(); },
      error: () => { this.error = 'Data gagal dimuat dari API.'; this.changeDetector.markForCheck(); },
    });
  }

  edit(row: MasterRecord): void {
    this.editingId = Number(row['id']);
    this.draft = { ...row };
  }

  save(): void {
    if (!this.definition || this.busy) return;
    this.busy = true;
    this.error = '';
    const request = this.editingId
      ? this.service.update(this.definition.resource, this.editingId, { ...this.draft, id: this.editingId })
      : this.service.create(this.definition.resource, this.draft);
    request.subscribe({
      next: () => { this.busy = false; this.reset(); this.load(); this.changeDetector.markForCheck(); },
      error: () => { this.busy = false; this.error = 'Data tidak dapat disimpan. Periksa input dan relasi ID yang digunakan.'; this.changeDetector.markForCheck(); },
    });
  }

  remove(row: MasterRecord): void {
    if (!this.definition || !window.confirm('Hapus data ini? Data yang masih dipakai transaksi mungkin tidak dapat dihapus.')) return;
    this.service.delete(this.definition.resource, Number(row['id'])).subscribe({
      next: () => this.load(),
      error: () => { this.error = 'Data gagal dihapus. Pastikan data tidak sedang digunakan.'; this.changeDetector.markForCheck(); },
    });
  }

  reset(): void {
    this.editingId = 0;
    this.draft = {};
    for (const field of this.definition?.fields || []) {
      this.draft[field.key] = field.type === 'select' ? null : field.type === 'number' ? 0 : '';
    }
  }
}
