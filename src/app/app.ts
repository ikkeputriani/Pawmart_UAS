import { NgFor } from '@angular/common';
import { Component, inject } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-root',
  imports: [NgFor, RouterLink, RouterLinkActive, RouterOutlet],
  template: `
    @if (isLoginRoute) {
      <router-outlet />
    } @else {
      <div class="app-wrapper">
        <nav class="app-header navbar navbar-expand bg-body">
          <ul class="navbar-nav"><li class="nav-item"><span class="nav-link"><i class="fas fa-paw text-primary"></i> PawMart Commerce</span></li></ul>
          <ul class="navbar-nav ms-auto align-items-center">
            <li class="nav-item"><span class="nav-link">{{ auth.currentUser()?.namaLengkap }}</span></li>
            <li class="nav-item"><button type="button" class="btn btn-outline-danger btn-sm me-3" (click)="logout()">Logout</button></li>
          </ul>
        </nav>
        <aside class="app-sidebar bg-body-secondary shadow" data-bs-theme="dark">
          <div class="sidebar-brand">
            <a routerLink="/dashboard" class="brand-link"><i class="fas fa-paw me-2"></i><span class="brand-text fw-light">PawMart</span></a>
          </div>
          <div class="sidebar-wrapper">
            <nav class="mt-2">
              <ul class="nav sidebar-menu flex-column" role="menu">
                <li class="nav-item"><a routerLink="/dashboard" routerLinkActive="active" class="nav-link"><i class="nav-icon fas fa-chart-pie"></i><p>Dashboard</p></a></li>
                @if (auth.currentUser()?.role?.toLocaleLowerCase() === 'admin') {
                  <li class="nav-header">MASTER DATA</li>
                  <li class="nav-item" *ngFor="let item of masterMenu"><a [routerLink]="item.path" routerLinkActive="active" class="nav-link"><i [class]="item.icon + ' nav-icon'"></i><p>{{ item.label }}</p></a></li>
                }
                <li class="nav-header">TRANSAKSI</li>
                <li class="nav-item"><a routerLink="/transaksi-penjualan" routerLinkActive="active" class="nav-link"><i class="nav-icon fas fa-cash-register"></i><p>Transaksi Penjualan</p></a></li>
              </ul>
            </nav>
          </div>
        </aside>
        <main class="app-main"><router-outlet /></main>
        <footer class="app-footer">PawMart Commerce - Penjualan &amp; Kebutuhan Hewan Peliharaan</footer>
      </div>
    }
  `,
  styleUrl: './app.scss',
})
export class App {
  private readonly router = inject(Router);
  readonly auth = inject(AuthService);
  isLoginRoute = this.router.url.startsWith('/login');

  constructor() {
    this.router.events.pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe((event) => this.isLoginRoute = event.urlAfterRedirects.startsWith('/login'));
  }

  logout(): void {
    this.auth.logout();
    void this.router.navigateByUrl('/login');
  }

  readonly masterMenu = [
    { label: 'Jenis Hewan', path: '/jenis-hewan', icon: 'fas fa-paw' },
    { label: 'Kategori Produk', path: '/kategori-produk', icon: 'fas fa-tags' },
    { label: 'Brand & Supplier', path: '/brand-supplier', icon: 'fas fa-truck' },
    { label: 'Produk Petshop', path: '/produk-petshop', icon: 'fas fa-box' },
    { label: 'Pelanggan', path: '/pelanggan', icon: 'fas fa-users' },
  ];
}
