import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { LoginDto, RegisterUserDto, AuthResponse } from '../models/user';
import { tap } from 'rxjs/operators';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private api = environment.apiUrl + '/auth';

  constructor(private http: HttpClient) {}

  login(dto: LoginDto) {
    return this.http.post<AuthResponse>(`${this.api}/login`, dto).pipe(
      tap(res => {
        localStorage.setItem('token', res.token);
      })
    );
  }

  register(dto: RegisterUserDto) {
    return this.http.post(`${this.api}/register`, dto);
  }

  logout() {
    localStorage.removeItem('token');
  }

  get token(): string | null {
    return localStorage.getItem('token');
  }

  get isLoggedIn(): boolean {
    return !!this.token;
  }
}
