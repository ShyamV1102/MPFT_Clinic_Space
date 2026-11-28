import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { CurrentUser, ResultModel } from './models';

const CLAIMS = {
  id: 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier',
  name: 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name',
  email: 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress',
  role: 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role',
};

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly tokenKey = 'clinicspace_token';

  constructor(private http: HttpClient, private router: Router) {}

  login(email: string, password: string): Observable<ResultModel<string>> {
    return this.http
      .post<ResultModel<string>>('/api/Auth/login', { email, password })
      .pipe(
        tap((res) => {
          if (res.isSuccess && res.data) {
            sessionStorage.setItem(this.tokenKey, res.data);
          }
        })
      );
  }

  logout(): void {
    sessionStorage.removeItem(this.tokenKey);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return sessionStorage.getItem(this.tokenKey);
  }

  getCurrentUser(): CurrentUser | null {
    const token = this.getToken();
    if (!token) return null;

    try {
      const payloadPart = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
      const payload = JSON.parse(atob(payloadPart));

      if (payload.exp * 1000 < Date.now()) return null;

      return {
        id: Number(payload[CLAIMS.id]),
        name: payload[CLAIMS.name],
        email: payload[CLAIMS.email],
        role: payload[CLAIMS.role],
      };
    } catch {
      return null;
    }
  }

  isLoggedIn(): boolean {
    return this.getCurrentUser() !== null;
  }
}