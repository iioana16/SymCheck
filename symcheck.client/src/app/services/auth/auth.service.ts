import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { BehaviorSubject, Observable, throwError, tap } from 'rxjs';
import { catchError } from 'rxjs/operators';
import {
  RegisterDTO,
  LoginDTO,
  GoogleLoginDTO,
  AuthResponseDTO,
  ErrorResponse
} from 'src/app/models/user.model';
import { environment } from 'src/app/environment/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiBase = environment.apiBaseUrl + '/api/auth';

  private userSubject = new BehaviorSubject<AuthResponseDTO | null>(this.loadUserFromStorage());
  public user$ = this.userSubject.asObservable();

  constructor(private http: HttpClient) {}

  private loadUserFromStorage(): AuthResponseDTO | null {
    const user = localStorage.getItem('user');
    return user ? JSON.parse(user) : null;
  }

  register(dto: RegisterDTO): Observable<AuthResponseDTO> {
    return this.http.post<AuthResponseDTO>(`${this.apiBase}/register`, dto)
      .pipe(catchError(this.handleError), tap(this.saveAuth));
  }

  login(dto: LoginDTO): Observable<AuthResponseDTO> {
    return this.http.post<AuthResponseDTO>(`${this.apiBase}/login`, dto)
      .pipe(catchError(this.handleError), tap(this.saveAuth));
  }

  loginWithGoogle(dto: GoogleLoginDTO): Observable<AuthResponseDTO> {
    return this.http.post<AuthResponseDTO>(`${this.apiBase}/login-google`, dto)
      .pipe(catchError(this.handleError), tap(this.saveAuth));
  }

  logout(): Observable<void> {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    this.userSubject.next(null);
    return new Observable(obs => { obs.next(); obs.complete(); });
  }

  getLoggedInUser(): Observable<AuthResponseDTO | null> {
    return this.user$;
  }

  getUserId(): string | null {
    return this.userSubject.value?.id || null;
  }

  private saveAuth = (res: AuthResponseDTO) => {
    localStorage.setItem('token', res.token);
    localStorage.setItem('user', JSON.stringify(res));
    this.userSubject.next(res);
  }

  private handleError(err: HttpErrorResponse) {
    let message = 'An unknown error occurred.';
    if (err.error?.error) {
      message = err.error.error;
    } else if (err.message) {
      message = err.message;
    }
    return throwError(() => ({ error: message, status: err.status } as ErrorResponse));
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }
}
