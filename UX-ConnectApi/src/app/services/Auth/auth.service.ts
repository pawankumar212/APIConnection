import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { JwtHelperService } from '@auth0/angular-jwt';
import { jwtDecode, JwtPayload } from 'jwt-decode';
import { Observable } from 'rxjs';

export interface NormalizedJwt { aud: string; exp: number; iss: string; role: string; name: string; userId: string; }

@Injectable({
  providedIn: 'root'
})

export class AuthService {
  private apiUrl = "https://localhost:7119/";
  constructor(private http: HttpClient, private router: Router) { }

  private jwtHelper = new JwtHelperService();
  private accesstokenKey = 'accesstokenKey';
  private refreshtoken = 'refreshtoken';

  private expiryTimer: any;
  Login(credentials: { UserName: string; Password: string }): any {
    debugger;
    console.log(credentials);
    var URL = this.apiUrl + 'Login';
    return this.http.post<any>(
      URL, credentials
    ).subscribe(res => {     
      localStorage.setItem(this.accesstokenKey, res.accessToken);
      localStorage.setItem(this.refreshtoken, res.refreshToken);
      this.router.navigate(['/dashboard']);
    });
  }


  getRole(): string | null {
    const decoded = this.getDecodedToken();
    return decoded?.role || null;
  }

  getDecodedToken(): NormalizedJwt | null {
    const token = localStorage.getItem('accesstokenKey');
    if (!token) return null;
    const decoded: any = jwtDecode(token);
    return {
      aud: decoded.aud,
      exp: decoded.exp,
      iss: decoded.iss,
      role: decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"],
      name: decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"],
      userId: decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"]
    };
  }

  isAuthenticated(): boolean {
    const token = localStorage.getItem('accesstokenKey');
    return token != null && !this.jwtHelper.isTokenExpired(token);
  }

  clearToken() {
    localStorage.removeItem(this.accesstokenKey);
  }
  logout() {
    this.clearToken();
    this.router.navigate(['/login']);
  }


  GetToken(): string | null {
    const token = localStorage.getItem('accesstokenKey');
    return token;
  }

  getTokenExpiration(token: string): number {
    const payload = JSON.parse(atob(token.split('.')[1]));
    return payload.exp * 1000;
  }

}