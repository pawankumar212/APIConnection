import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthEndpointService {

  private apiUrl ="https://localhost:7119/Auth-endpoint"

  constructor(private http: HttpClient, private router: Router) { }

  getProfile() {
    return this.http.get(this.apiUrl).subscribe({ next: (res) => console.log('Response:', res), error: (err) => console.error('Error:', err) });
  
  }
}
