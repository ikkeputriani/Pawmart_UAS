import { CurrencyPipe, DatePipe, NgFor, NgIf } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { TransaksiPenjualan } from '../../models/entities';
import { TransaksiPenjualanService } from '../../services/transaksi-penjualan.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, NgFor, NgIf],
  template: `
    <section class="content-header">
      <div class="container-fluid"><h1>Ringkasan PawMart</h1></div>
    </section>
    <section class="content">
      <div class="container-fluid">
        <div class="row">
          <div class="col-lg-4 col-12">
            <div class="info-box"><span class="info-box-icon bg-info"><i class="fas fa-receipt"></i></span>
              <div class="info-box-content"><span class="info-box-text">Total Transaksi</span><span class="info-box-number">{{ transactions().length }}</span></div>
            </div>
          </div>
          <div class="col-lg-4 col-12">
            <div class="info-box"><span class="info-box-icon bg-success"><i class="fas fa-money-bill-wave"></i></span>
              <div class="info-box-content"><span class="info-box-text">Total Pendapatan</span><span class="info-box-number">{{ revenue | currency:'IDR':'symbol':'1.0-0':'id-ID' }}</span></div>
            </div>
          </div>
          <div class="col-lg-4 col-12">
            <div class="info-box"><span class="info-box-icon bg-warning"><i class="fas fa-percent"></i></span>
              <div class="info-box-content"><span class="info-box-text">PPN 2,5% Terkumpul</span><span class="info-box-number">{{ tax | currency:'IDR':'symbol':'1.0-0':'id-ID' }}</span></div>
            </div>
          </div>
        </div>
        <div class="card"><div class="card-header"><h3 class="card-title">Transaksi Terbaru</h3></div>
          <div class="card-body table-responsive p-0"><table class="table table-hover">
            <thead><tr><th>Invoice</th><th>Tanggal</th><th>Pelanggan</th><th>Grand Total</th></tr></thead>
            <tbody><tr *ngFor="let tx of recent"><td>{{ tx.noInvoice }}</td><td>{{ tx.tanggalTransaksi | date:'medium' }}</td>
              <td>{{ tx.pelanggan?.namaPelanggan || '—' }}</td><td>{{ tx.grandTotal | currency:'IDR':'symbol':'1.0-0':'id-ID' }}</td></tr>
              <tr *ngIf="!transactions().length"><td colspan="4" class="text-center text-muted p-4">Belum ada transaksi.</td></tr>
            </tbody></table></div>
        </div>
        <div class="alert alert-danger" *ngIf="error()">{{ error() }}</div>
      </div>
    </section>
  `,
})
export class DashboardComponent implements OnInit {
  private readonly service = inject(TransaksiPenjualanService);
  readonly transactions = signal<TransaksiPenjualan[]>([]);
  readonly error = signal('');

  get revenue(): number { return this.transactions().reduce((sum, item) => sum + item.grandTotal, 0); }
  get tax(): number { return this.transactions().reduce((sum, item) => sum + item.ppn, 0); }
  get recent(): TransaksiPenjualan[] { return this.transactions().slice(0, 5); }

  ngOnInit(): void {
    this.service.getAll().subscribe({
      next: (data) => this.transactions.set(data),
      error: () => this.error.set('Ringkasan transaksi tidak dapat dimuat. Pastikan API sedang berjalan.'),
    });
  }
}
