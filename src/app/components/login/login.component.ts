import { NgIf } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [NgIf, ReactiveFormsModule, RouterLink],
  template: `
    <div class="login-page">
      <div class="login-box">
        <div class="card card-outline card-primary">
          <div class="card-header text-center">
            <a routerLink="/login" class="h1 text-decoration-none"><b>PawMart</b> Commerce</a>
          </div>
          <div class="card-body">
            <p class="login-box-msg">Masuk untuk memulai sesi Anda</p>
            <div class="alert alert-danger" role="alert" *ngIf="error">{{ error }}</div>
            <form [formGroup]="form" (ngSubmit)="submit()">
              <div class="input-group mb-3">
                <input type="text" class="form-control" placeholder="Username" autocomplete="username" formControlName="username">
                <span class="input-group-text"><i class="fas fa-user"></i></span>
              </div>
              <div class="input-group mb-3">
                <input type="password" class="form-control" placeholder="Password" autocomplete="current-password" formControlName="password">
                <span class="input-group-text"><i class="fas fa-lock"></i></span>
              </div>
              <button type="submit" class="btn btn-primary w-100" [disabled]="form.invalid || busy">
                {{ busy ? 'Memeriksa...' : 'Login' }}
              </button>
            </form>
            <div class="demo-hint mt-4">
              <strong>Akun demo</strong>
              <div>Admin: <code>admin</code> / <code>admin123</code></div>
              <div>Kasir: <code>kasir</code> / <code>kasir123</code></div>
            </div>
          </div>
        </div>
        <p class="text-center text-muted">PawMart Commerce - Penjualan &amp; Kebutuhan Hewan Peliharaan</p>
      </div>
    </div>
  `,
  styles: [`
    .login-page { min-height: 100vh; display: grid; place-items: center; padding: 1.5rem; background: #f4f6f9; }
    .login-box { width: min(100%, 400px); }
    .demo-hint { padding: .85rem 1rem; border-radius: .35rem; background: #f4f6f9; line-height: 1.7; }
  `],
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly changeDetector = inject(ChangeDetectorRef);
  readonly form = this.fb.nonNullable.group({
    username: ['', Validators.required],
    password: ['', Validators.required],
  });
  busy = false;
  error = '';

  submit(): void {
    if (this.form.invalid || this.busy) return;
    this.busy = true;
    this.error = '';
    this.auth.login(this.form.getRawValue()).subscribe({
      next: () => {
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        const destination = returnUrl?.startsWith('/') && !returnUrl.startsWith('//')
          ? returnUrl
          : '/dashboard';
        void this.router.navigateByUrl(destination);
      },
      error: (error: unknown) => {
        this.busy = false;
        this.error = error instanceof HttpErrorResponse && error.status === 401
          ? 'Username atau password salah.'
          : 'Tidak dapat terhubung ke server. Pastikan API sudah berjalan.';
        this.changeDetector.markForCheck();
      },
    });
  }
}
