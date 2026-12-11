import { CurrencyPipe, DatePipe, NgFor, NgIf } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { DetailTransaksiInput, JenisHewan, KategoriProduk, Pelanggan, ProdukPetshop, TransaksiInput, TransaksiPenjualan } from '../../models/entities';
import { JenisHewanService, KategoriProdukService, PelangganService, ProdukPetshopService } from '../../services/entities.service';
import { TransaksiPenjualanService } from '../../services/transaksi-penjualan.service';

type SortKey = 'noInvoice' | 'tanggalTransaksi' | 'pelanggan' | 'produk' | 'subtotal' | 'ppn' | 'grandTotal';

@Component({
  selector: 'app-transaksi-penjualan',
  standalone: true,
  imports: [ReactiveFormsModule, NgFor, NgIf, CurrencyPipe, DatePipe],
  template: `
    <section class="content-header"><div class="container-fluid"><h1>Transaksi Penjualan</h1></div></section>
    <section class="content"><div class="container-fluid">
      <div class="alert alert-danger" *ngIf="error">{{ error }}</div>
      <div class="card card-primary">
        <div class="card-header"><h3 class="card-title">{{ editingId ? 'Edit Transaksi' : 'Transaksi Baru' }}</h3></div>
        <form [formGroup]="form" (ngSubmit)="save()">
          <div class="card-body">
            <div class="row">
              <div class="form-group col-lg-4 col-md-6">
                <label for="customer">Pelanggan</label>
                <select id="customer" class="form-control" formControlName="pelangganId">
                  <option [ngValue]="0" disabled>Pilih pelanggan</option>
                  <option *ngFor="let customer of customers" [ngValue]="customer.id">{{ customer.namaPelanggan }} ({{ customer.kodePelanggan }})</option>
                </select>
              </div>
              <div class="form-group col-lg-4 col-md-6">
                <label for="animal">Jenis Hewan</label>
                <select id="animal" class="form-control" formControlName="jenisHewanId">
                  <option [ngValue]="0">Pilih jenis hewan</option>
                  <option *ngFor="let animal of animals" [ngValue]="animal.id">{{ animal.namaHewan }}</option>
                </select>
              </div>
              <div class="form-group col-lg-4 col-md-6">
                <label for="category">Kategori Produk</label>
                <select id="category" class="form-control" formControlName="kategoriProdukId">
                  <option [ngValue]="0">Pilih kategori</option>
                  <option *ngFor="let category of categories" [ngValue]="category.id">{{ category.namaKategori }}</option>
                </select>
              </div>
              <div class="form-group col-lg-4 col-md-6">
                <label for="product">Produk Petshop</label>
                <input id="product" class="form-control" type="text" list="product-options"
                  placeholder="Ketik nama atau kode produk" [value]="productSearchText"
                  [disabled]="form.controls.produkPetshopId.disabled"
                  (input)="setProductSearch($event)" autocomplete="off">
                <datalist id="product-options">
                  <option *ngFor="let product of products" [value]="productOptionLabel(product)"></option>
                </datalist>
                <small class="text-danger" *ngIf="productSelectionError">{{ productSelectionError }}</small>
              </div>
              <div class="form-group col-lg-4 col-md-6">
                <label for="unitPrice">Harga Satuan</label>
                <input id="unitPrice" class="form-control" [value]="rupiah(unitPrice)" readonly>
              </div>
              <div class="form-group col-lg-4 col-md-6">
                <label for="qty">Jumlah Beli (Qty)</label>
                <input id="qty" class="form-control" type="number" min="1" formControlName="qty">
                <small class="text-danger" *ngIf="hasInsufficientStock">
                  Stok tidak mencukupi. Tersedia {{ selectedProduct ? availableStock(selectedProduct) : 0 }}.
                </small>
              </div>
            </div>
            <div class="product-meta" *ngIf="selectedProduct">
              <span><strong>Brand:</strong> {{ selectedProduct.brandSupplier?.namaBrand || '—' }}</span>
              <span><strong>Sisa stok:</strong> {{ availableStock(selectedProduct) }}</span>
              <span><strong>Kemasan:</strong> {{ selectedProduct.beratKemasan }} kg</span>
            </div>
            <div class="row mt-2">
              <div class="form-group col-md-4"><label>Subtotal</label><input class="form-control" [value]="rupiah(subtotal)" readonly></div>
              <div class="form-group col-md-4"><label>PPN (2,5%)</label><input class="form-control" [value]="rupiah(ppn)" readonly></div>
              <div class="form-group col-md-4"><label>Grand Total</label><input class="form-control font-weight-bold" [value]="rupiah(grandTotal)" readonly></div>
              <div class="form-group col-md-6">
                <label for="payment">Metode Pembayaran</label>
                <select id="payment" class="form-control" formControlName="metodePembayaran">
                  <option value="Tunai">Tunai</option><option value="QRIS">QRIS</option>
                  <option value="Kartu Debit">Kartu Debit</option><option value="Transfer Bank">Transfer Bank</option>
                </select>
              </div>
              <div class="form-group col-md-6"><label for="date">Tanggal Transaksi</label><input id="date" type="datetime-local" class="form-control" formControlName="tanggalTransaksi"></div>
            </div>
          </div>
          <div class="card-footer">
            <button type="submit" class="btn btn-primary" [disabled]="saving || form.invalid || !selectedProduct || hasInsufficientStock">
              {{ saving ? 'Menyimpan...' : editingId ? 'Simpan Perubahan' : 'Simpan Transaksi' }}
            </button>
            <button type="button" class="btn btn-secondary ms-2" (click)="resetForm()">Batal</button>
          </div>
        </form>
      </div>

      <div class="card">
        <div class="card-header d-flex align-items-center flex-wrap">
          <h3 class="card-title me-auto">Daftar Transaksi</h3>
          <div class="card-tools d-flex">
            <select class="form-control form-control-sm filter-select" aria-label="Filter berdasarkan kolom"
              [value]="searchField" (change)="setSearchField($event)">
              <option value="all">Semua kolom</option>
              <option value="noInvoice">No. Invoice</option>
              <option value="tanggalTransaksi">Tanggal Transaksi</option>
              <option value="pelanggan">Pelanggan</option>
              <option value="produk">Produk</option>
              <option value="subtotal">Subtotal</option>
              <option value="ppn">PPN</option>
              <option value="grandTotal">Grand Total</option>
            </select>
            <input #transactionSearch class="form-control form-control-sm search-input" type="search"
              placeholder="Cari data transaksi..." [value]="search" (input)="setSearch($event)">
            <button *ngIf="selectedIds.size" class="btn btn-danger btn-sm ms-2 text-nowrap" (click)="bulkDelete()">Hapus Terpilih ({{ selectedIds.size }})</button>
          </div>
        </div>
        <div class="card-body table-responsive p-0">
          <table class="table table-hover text-nowrap">
            <thead><tr>
              <th><input type="checkbox" aria-label="Pilih semua transaksi" [checked]="allVisibleSelected" (change)="toggleAll($event)"></th>
                <th><button type="button" class="filter-button" [class.active]="searchField === 'noInvoice'" (click)="selectSearchField('noInvoice', transactionSearch)">No. Invoice</button> <button class="sort-button" (click)="sortBy('noInvoice')">{{ sortIndicator('noInvoice') }}</button></th>
                <th><button type="button" class="filter-button" [class.active]="searchField === 'tanggalTransaksi'" (click)="selectSearchField('tanggalTransaksi', transactionSearch)">Tanggal Transaksi</button> <button class="sort-button" (click)="sortBy('tanggalTransaksi')">{{ sortIndicator('tanggalTransaksi') }}</button></th>
                <th><button type="button" class="filter-button" [class.active]="searchField === 'pelanggan'" (click)="selectSearchField('pelanggan', transactionSearch)">Pelanggan</button> <button class="sort-button" (click)="sortBy('pelanggan')">{{ sortIndicator('pelanggan') }}</button></th>
                <th><button type="button" class="filter-button" [class.active]="searchField === 'produk'" (click)="selectSearchField('produk', transactionSearch)">Produk</button> <button class="sort-button" (click)="sortBy('produk')">{{ sortIndicator('produk') }}</button></th>
                <th><button type="button" class="filter-button" [class.active]="searchField === 'subtotal'" (click)="selectSearchField('subtotal', transactionSearch)">Subtotal</button> <button class="sort-button" (click)="sortBy('subtotal')">{{ sortIndicator('subtotal') }}</button></th>
                <th><button type="button" class="filter-button" [class.active]="searchField === 'ppn'" (click)="selectSearchField('ppn', transactionSearch)">PPN</button> <button class="sort-button" (click)="sortBy('ppn')">{{ sortIndicator('ppn') }}</button></th>
                <th><button type="button" class="filter-button" [class.active]="searchField === 'grandTotal'" (click)="selectSearchField('grandTotal', transactionSearch)">Grand Total</button> <button class="sort-button" (click)="sortBy('grandTotal')">{{ sortIndicator('grandTotal') }}</button></th><th>Aksi</th>
            </tr></thead>
            <tbody>
              <tr *ngFor="let transaction of filteredTransactions">
                <td><input type="checkbox" [attr.aria-label]="'Pilih ' + transaction.noInvoice" [checked]="selectedIds.has(transaction.id)" (change)="toggleOne(transaction.id, $event)"></td>
                <td>{{ transaction.noInvoice }}</td><td>{{ transaction.tanggalTransaksi | date:'dd MMM yyyy, HH:mm' }}</td>
                <td>{{ transaction.pelanggan?.namaPelanggan || '—' }}</td>
                <td>{{ productSummary(transaction) }}</td>
                <td>{{ transaction.subtotal | currency:'IDR':'symbol':'1.0-0':'id-ID' }}</td>
                <td>{{ transaction.ppn | currency:'IDR':'symbol':'1.0-0':'id-ID' }}</td>
                <td class="font-weight-bold">{{ transaction.grandTotal | currency:'IDR':'symbol':'1.0-0':'id-ID' }}</td>
                <td class="text-nowrap"><button class="btn btn-info btn-sm me-1" (click)="edit(transaction)">Edit</button><button class="btn btn-danger btn-sm" (click)="remove(transaction)">Hapus</button></td>
              </tr>
              <tr *ngIf="filteredTransactions.length === 0"><td colspan="9" class="text-center text-muted p-4">Tidak ada transaksi yang cocok.</td></tr>
            </tbody>
          </table>
        </div>
      </div>
    </div></section>
  `,
  styles: [`
    .product-meta { display: flex; gap: 1.5rem; flex-wrap: wrap; padding: .65rem .8rem; background: #f4f6f9; border-radius: .25rem; }
    .search-input { min-width: 220px; }
    .filter-select { width: 185px; margin-right: .5rem; }
    .sort-button { border: 0; background: transparent; color: inherit; cursor: pointer; }
    .filter-button { border: 0; padding: 0; background: transparent; color: inherit; font: inherit; cursor: pointer; }
    .filter-button.active { color: #0d6efd; }
    @media (max-width: 575px) {
      .search-input { min-width: 180px; }
      .filter-select { width: 150px; }
    }
  `],
})
export class TransaksiPenjualanComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);
  private readonly changeDetector = inject(ChangeDetectorRef);
  private readonly animalApi = inject(JenisHewanService);
  private readonly categoryApi = inject(KategoriProdukService);
  private readonly productApi = inject(ProdukPetshopService);
  private readonly customerApi = inject(PelangganService);
  private readonly transactionApi = inject(TransaksiPenjualanService);

  readonly form = this.fb.nonNullable.group({
    pelangganId: [0, [Validators.required, Validators.min(1)]],
    jenisHewanId: [0],
    kategoriProdukId: [{ value: 0, disabled: true }],
    produkPetshopId: [{ value: 0, disabled: true }],
    qty: [1, [Validators.required, Validators.min(1)]],
    metodePembayaran: ['Tunai', Validators.required],
    tanggalTransaksi: [this.localDateTime(), Validators.required],
  });
  animals: JenisHewan[] = [];
  categories: KategoriProduk[] = [];
  products: ProdukPetshop[] = [];
  customers: Pelanggan[] = [];
  transactions: TransaksiPenjualan[] = [];
  productSearchText = '';
  productSelectionError = '';
  editingStockAdjustments = new Map<number, number>();
  selectedProduct?: ProdukPetshop;
  unitPrice = 0;
  subtotal = 0;
  ppn = 0;
  grandTotal = 0;
  editingId = 0;
  currentInvoice = '';
  additionalDetails: DetailTransaksiInput[] = [];
  saving = false;
  error = '';
  search = '';
  searchField: 'all' | SortKey = 'all';
  sortKey: SortKey = 'tanggalTransaksi';
  sortAscending = false;
  selectedIds = new Set<number>();

  get filteredTransactions(): TransaksiPenjualan[] {
    const query = this.search.trim().toLocaleLowerCase();
    const filtered = this.transactions.filter((transaction) => {
      if (!query) return true;
      const keys: SortKey[] = this.searchField === 'all'
        ? ['noInvoice', 'tanggalTransaksi', 'pelanggan', 'produk', 'subtotal', 'ppn', 'grandTotal']
        : [this.searchField];
      return keys.some((key) => this.transactionSearchValues(transaction, key)
        .some((value) => value.toLocaleLowerCase().includes(query)));
    });
    return filtered.sort((a, b) => {
      const left = this.transactionSortValue(a, this.sortKey);
      const right = this.transactionSortValue(b, this.sortKey);
      const result = typeof left === 'number' && typeof right === 'number'
        ? left - right
        : String(left).localeCompare(String(right), undefined, { numeric: true, sensitivity: 'base' });
      return this.sortAscending ? result : -result;
    });
  }

  get allVisibleSelected(): boolean {
    return this.filteredTransactions.length > 0
      && this.filteredTransactions.every((transaction) => this.selectedIds.has(transaction.id));
  }

  get hasInsufficientStock(): boolean {
    return !!this.selectedProduct
      && this.form.controls.qty.value > this.availableStock(this.selectedProduct);
  }

  ngOnInit(): void {
    this.animalApi.getAll().subscribe({
      next: (data) => { this.animals = data; this.changeDetector.markForCheck(); },
      error: () => { this.error = 'Jenis hewan gagal dimuat.'; this.changeDetector.markForCheck(); },
    });
    this.customerApi.getAll().subscribe({
      next: (data) => { this.customers = data; this.changeDetector.markForCheck(); },
      error: () => { this.error = 'Pelanggan gagal dimuat.'; this.changeDetector.markForCheck(); },
    });
    this.loadTransactions();

    this.form.controls.jenisHewanId.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((id) => this.onAnimalChanged(id));
    this.form.controls.kategoriProdukId.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((id) => this.onCategoryChanged(id));
    this.form.controls.produkPetshopId.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((id) => this.onProductChanged(id));
    this.form.controls.qty.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.calculate());
  }

  private onAnimalChanged(id: number): void {
    this.categories = [];
    this.products = [];
    this.productSearchText = '';
    this.productSelectionError = '';
    this.selectedProduct = undefined;
    this.unitPrice = 0;
    this.clearTotals();
    this.form.controls.kategoriProdukId.reset(0, { emitEvent: false });
    this.form.controls.produkPetshopId.reset(0, { emitEvent: false });
    this.form.controls.kategoriProdukId.disable({ emitEvent: false });
    this.form.controls.produkPetshopId.disable({ emitEvent: false });
    if (!id) return;
    this.form.controls.kategoriProdukId.enable({ emitEvent: false });
    this.categoryApi.byHewan(id).subscribe({
      next: (data) => { this.categories = data; this.changeDetector.markForCheck(); },
      error: () => { this.error = 'Kategori produk gagal dimuat.'; this.changeDetector.markForCheck(); },
    });
  }

  private onCategoryChanged(id: number): void {
    this.products = [];
    this.productSearchText = '';
    this.productSelectionError = '';
    this.selectedProduct = undefined;
    this.unitPrice = 0;
    this.clearTotals();
    this.form.controls.produkPetshopId.reset(0, { emitEvent: false });
    this.form.controls.produkPetshopId.disable({ emitEvent: false });
    if (!id) return;
    this.form.controls.produkPetshopId.enable({ emitEvent: false });
    this.productApi.byKategori(id).subscribe({
      next: (data) => { this.products = data; this.changeDetector.markForCheck(); },
      error: () => { this.error = 'Produk petshop gagal dimuat.'; this.changeDetector.markForCheck(); },
    });
  }

  private onProductChanged(id: number): void {
    const product = this.products.find((item) => item.id === id);
    if (product && this.availableStock(product) < 1) {
      this.selectedProduct = undefined;
      this.productSearchText = this.productOptionLabel(product);
      this.productSelectionError = `Stok ${product.namaProduk} habis dan tidak bisa digunakan.`;
    } else {
      this.selectedProduct = product;
      this.productSelectionError = '';
      if (product) this.productSearchText = this.productOptionLabel(product);
    }
    this.unitPrice = this.selectedProduct?.hargaSatuan || 0;
    this.calculate();
  }

  productOptionLabel(product: ProdukPetshop): string {
    return `${product.namaProduk} (${product.kodeProduk}) - sisa stok: ${this.availableStock(product)}`;
  }

  availableStock(product: ProdukPetshop): number {
    return product.stok + (this.editingStockAdjustments.get(product.id) || 0);
  }

  setProductSearch(event: Event): void {
    const query = (event.target as HTMLInputElement).value.trim().toLocaleLowerCase();
    this.productSearchText = (event.target as HTMLInputElement).value;
    const matches = this.products.filter((product) => {
      const name = product.namaProduk.toLocaleLowerCase();
      const code = product.kodeProduk.toLocaleLowerCase();
      return this.productOptionLabel(product).toLocaleLowerCase() === query
        || name === query
        || code === query;
    });
    const product = matches.length === 1 ? matches[0] : undefined;
    if (product && this.availableStock(product) < 1) {
      this.form.controls.produkPetshopId.setValue(0);
      this.productSelectionError = `Stok ${product.namaProduk} habis dan tidak bisa digunakan.`;
      return;
    }
    this.productSelectionError = '';
    this.form.controls.produkPetshopId.setValue(product?.id || 0);
  }

  private calculate(): void {
    const quantity = Math.max(0, Number(this.form.controls.qty.value) || 0);
    this.subtotal = this.unitPrice * quantity;
    this.ppn = Math.round((this.subtotal * 0.025 + Number.EPSILON) * 100) / 100;
    this.grandTotal = this.subtotal + this.ppn;
  }

  private clearTotals(): void {
    this.subtotal = 0;
    this.ppn = 0;
    this.grandTotal = 0;
  }

  private loadTransactions(): void {
    this.transactionApi.getAll().subscribe({
      next: (data) => { this.transactions = data; this.selectedIds.clear(); this.changeDetector.markForCheck(); },
      error: () => { this.error = 'Daftar transaksi gagal dimuat. Pastikan API sedang berjalan.'; this.changeDetector.markForCheck(); },
    });
  }

  async edit(transaction: TransaksiPenjualan): Promise<void> {
    const detail = transaction.detailTransaksis[0];
    if (!detail?.produkPetshop) {
      this.error = 'Detail produk untuk transaksi ini tidak tersedia untuk diedit.';
      return;
    }
    this.error = '';
    try {
      const categories = await firstValueFrom(this.categoryApi.getAll());
      const category = categories.find((item) => item.id === detail.produkPetshop?.kategoriProdukId);
      if (!category) throw new Error('Kategori produk tidak ditemukan.');
      const products = await firstValueFrom(this.productApi.byKategori(category.id));
      const animalId = category.jenisHewanId;
      const animalCategories = await firstValueFrom(this.categoryApi.byHewan(animalId));
      this.categories = animalCategories;
      this.products = products;
      this.productSearchText = '';
      this.productSelectionError = '';
      this.editingStockAdjustments.clear();
      if (transaction.stockDeducted) {
        for (const item of transaction.detailTransaksis) {
          this.editingStockAdjustments.set(
            item.produkPetshopId,
            (this.editingStockAdjustments.get(item.produkPetshopId) || 0) + item.jumlahBeli,
          );
        }
      }
      this.form.controls.jenisHewanId.setValue(animalId, { emitEvent: false });
      this.form.controls.kategoriProdukId.enable({ emitEvent: false });
      this.form.controls.kategoriProdukId.setValue(category.id, { emitEvent: false });
      this.form.controls.produkPetshopId.enable({ emitEvent: false });
      this.form.controls.produkPetshopId.setValue(detail.produkPetshopId, { emitEvent: false });
      this.form.patchValue({
        pelangganId: transaction.pelangganId,
        qty: detail.jumlahBeli,
        metodePembayaran: transaction.metodePembayaran,
        tanggalTransaksi: this.localDateTime(transaction.tanggalTransaksi),
      });
      this.editingId = transaction.id;
      this.currentInvoice = transaction.noInvoice;
      this.additionalDetails = transaction.detailTransaksis.slice(1).map((item) => ({
        produkPetshopId: item.produkPetshopId,
        jumlahBeli: item.jumlahBeli,
      }));
      this.onProductChanged(detail.produkPetshopId);
      this.changeDetector.markForCheck();
      window.scrollTo({ top: 0, behavior: 'smooth' });
    } catch (error) {
      this.error = error instanceof Error ? error.message : 'Transaksi gagal dimuat untuk diedit.';
      this.changeDetector.markForCheck();
    }
  }

  save(): void {
    if (this.form.invalid || !this.selectedProduct || this.saving) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    if (value.qty > this.availableStock(this.selectedProduct)) {
      this.error = `Stok ${this.selectedProduct.namaProduk} tidak mencukupi. Tersedia ${this.availableStock(this.selectedProduct)}.`;
      return;
    }
    const request: TransaksiInput = {
      noInvoice: this.currentInvoice || null,
      tanggalTransaksi: new Date(value.tanggalTransaksi).toISOString(),
      pelangganId: value.pelangganId,
      userId: 1,
      metodePembayaran: value.metodePembayaran,
      detailTransaksis: [
        { produkPetshopId: this.selectedProduct.id, jumlahBeli: value.qty },
        ...this.additionalDetails,
      ],
    };
    this.saving = true;
    this.error = '';
    const result = this.editingId
      ? this.transactionApi.update(this.editingId, request)
      : this.transactionApi.create(request);
    result.subscribe({
      next: () => { this.saving = false; this.resetForm(); this.loadTransactions(); this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.saving = false; this.error = this.getErrorMessage(error, 'Transaksi gagal disimpan.'); this.changeDetector.markForCheck(); },
    });
  }

  remove(transaction: TransaksiPenjualan): void {
    if (!window.confirm(`Hapus transaksi ${transaction.noInvoice}?`)) return;
    this.transactionApi.delete(transaction.id).subscribe({
      next: () => this.loadTransactions(),
      error: (error: unknown) => { this.error = this.getErrorMessage(error, 'Transaksi gagal dihapus.'); this.changeDetector.markForCheck(); },
    });
  }

  bulkDelete(): void {
    const ids = [...this.selectedIds];
    if (!ids.length || !window.confirm(`Hapus ${ids.length} transaksi terpilih?`)) return;
    this.transactionApi.bulkDelete(ids).subscribe({
      next: () => { this.selectedIds.clear(); this.loadTransactions(); this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.error = this.getErrorMessage(error, 'Transaksi terpilih gagal dihapus.'); this.changeDetector.markForCheck(); },
    });
  }

  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    for (const transaction of this.filteredTransactions) {
      if (checked) this.selectedIds.add(transaction.id);
      else this.selectedIds.delete(transaction.id);
    }
  }

  toggleOne(id: number, event: Event): void {
    if ((event.target as HTMLInputElement).checked) this.selectedIds.add(id);
    else this.selectedIds.delete(id);
  }

  setSearch(event: Event): void {
    this.search = (event.target as HTMLInputElement).value;
  }

  setSearchField(event: Event): void {
    this.searchField = (event.target as HTMLSelectElement).value as 'all' | SortKey;
  }

  selectSearchField(key: SortKey, searchInput: HTMLInputElement): void {
    this.searchField = key;
    searchInput.focus();
  }

  sortBy(key: SortKey): void {
    if (this.sortKey === key) this.sortAscending = !this.sortAscending;
    else { this.sortKey = key; this.sortAscending = true; }
  }

  sortIndicator(key: SortKey): string {
    return this.sortKey === key ? this.sortAscending ? '▲' : '▼' : '↕';
  }

  private transactionSearchValues(transaction: TransaksiPenjualan, key: SortKey): string[] {
    switch (key) {
      case 'noInvoice': return [transaction.noInvoice];
      case 'tanggalTransaksi': return [
        transaction.tanggalTransaksi,
        new Date(transaction.tanggalTransaksi).toLocaleString('id-ID'),
      ];
      case 'pelanggan': return [transaction.pelanggan?.namaPelanggan || ''];
      case 'produk': return [this.productSummary(transaction)];
      case 'subtotal': return [String(transaction.subtotal), this.rupiah(transaction.subtotal)];
      case 'ppn': return [String(transaction.ppn), this.rupiah(transaction.ppn)];
      case 'grandTotal': return [String(transaction.grandTotal), this.rupiah(transaction.grandTotal)];
    }
  }

  private transactionSortValue(transaction: TransaksiPenjualan, key: SortKey): number | string {
    switch (key) {
      case 'noInvoice': return transaction.noInvoice;
      case 'tanggalTransaksi': return new Date(transaction.tanggalTransaksi).getTime();
      case 'pelanggan': return transaction.pelanggan?.namaPelanggan || '';
      case 'produk': return this.productSummary(transaction);
      case 'subtotal': return transaction.subtotal;
      case 'ppn': return transaction.ppn;
      case 'grandTotal': return transaction.grandTotal;
    }
  }

  productSummary(transaction: TransaksiPenjualan): string {
    return transaction.detailTransaksis.map((detail) => detail.produkPetshop?.namaProduk || 'Produk')
      .join(', ') || '—';
  }

  rupiah(value: number): string {
    return new Intl.NumberFormat('id-ID', { style: 'currency', currency: 'IDR', maximumFractionDigits: 0 }).format(value);
  }

  resetForm(): void {
    this.form.reset({
      pelangganId: 0, jenisHewanId: 0, kategoriProdukId: 0, produkPetshopId: 0,
      qty: 1, metodePembayaran: 'Tunai', tanggalTransaksi: this.localDateTime(),
    });
    this.form.controls.kategoriProdukId.disable({ emitEvent: false });
    this.form.controls.produkPetshopId.disable({ emitEvent: false });
    this.categories = [];
    this.products = [];
    this.productSearchText = '';
    this.productSelectionError = '';
    this.editingStockAdjustments.clear();
    this.selectedProduct = undefined;
    this.unitPrice = 0;
    this.clearTotals();
    this.editingId = 0;
    this.currentInvoice = '';
    this.additionalDetails = [];
  }

  private localDateTime(value?: string): string {
    const date = value ? new Date(value) : new Date();
    const local = new Date(date.getTime() - date.getTimezoneOffset() * 60000);
    return local.toISOString().slice(0, 16);
  }

  private getErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse && typeof error.error?.message === 'string') return error.error.message;
    return fallback;
  }
}
