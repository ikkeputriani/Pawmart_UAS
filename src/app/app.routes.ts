import { Routes } from '@angular/router';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { LoginComponent } from './components/login/login.component';
import { MasterDataComponent } from './components/master-data/master-data.component';
import { TransaksiPenjualanComponent } from './components/transaksi-penjualan/transaksi-penjualan.component';
import { adminGuard, authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: 'login', component: LoginComponent, title: 'Login | PawMart' },
  { path: 'dashboard', component: DashboardComponent, canActivate: [authGuard], title: 'Dashboard | PawMart' },
  { path: 'jenis-hewan', component: MasterDataComponent, canActivate: [adminGuard], data: { resource: 'jenis-hewan' }, title: 'Jenis Hewan | PawMart' },
  { path: 'kategori-produk', component: MasterDataComponent, canActivate: [adminGuard], data: { resource: 'kategori-produk' }, title: 'Kategori Produk | PawMart' },
  { path: 'brand-supplier', component: MasterDataComponent, canActivate: [adminGuard], data: { resource: 'brand-supplier' }, title: 'Brand & Supplier | PawMart' },
  { path: 'produk-petshop', component: MasterDataComponent, canActivate: [adminGuard], data: { resource: 'produk-petshop' }, title: 'Produk Petshop | PawMart' },
  { path: 'pelanggan', component: MasterDataComponent, canActivate: [adminGuard], data: { resource: 'pelanggan' }, title: 'Pelanggan | PawMart' },
  { path: 'transaksi-penjualan', component: TransaksiPenjualanComponent, canActivate: [authGuard], title: 'Transaksi Penjualan | PawMart' },
  { path: 'master/:resource', component: MasterDataComponent, canActivate: [adminGuard], title: 'Master Data | PawMart' },
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  { path: '**', redirectTo: 'login' },
];
