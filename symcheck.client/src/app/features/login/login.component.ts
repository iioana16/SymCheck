import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { addIcons } from 'ionicons';
import { eye, lockClosed } from 'ionicons/icons';
import { environment } from 'src/app/environment/environment';
import { GoogleLoginDTO, LoginDTO } from 'src/app/models/user.model';
import { AuthService } from 'src/app/services/auth/auth.service';
import { initializeApp } from 'firebase/app';
import { getAuth, GoogleAuthProvider, signInWithPopup, UserCredential } from 'firebase/auth';

const app = initializeApp(environment.firebase);
const auth = getAuth(app);
const provider = new GoogleAuthProvider();

@Component({ selector: 'app-login', 
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'] })

export class LoginComponent{
  form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });
  errorMsg = '';
  showPassword = false;

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    addIcons({ eye, lockClosed });
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }

  get passwordNotEmpty(): boolean {
    const control = this.form.get('password');
    if (!control || !control.value) return false;
    return control.value.length > 0;
  }

  onSubmit() {
    if (this.form.invalid) return;
    this.errorMsg = '';
    this.authService.login(this.form.value as LoginDTO).subscribe({
      next: () => this.router.navigate(['/home']),
      error: (err: { error: string }) => this.errorMsg = err.error
    });
  }

   signInWithGoogle(): void {
    signInWithPopup(auth, provider)
      .then((result: UserCredential) => result.user.getIdToken())
      .then((idToken: string) => {
        this.authService.loginWithGoogle({ idToken } as GoogleLoginDTO).subscribe({
          next: () => this.router.navigate(['/home']),
          error: (err) => {
            console.error('Login error:', err);
            this.errorMsg = err?.error || 'Google authentication error.';
          }
        });
      })
      .catch((error) => {
        console.error('Google login error:', error);
        this.errorMsg = 'Google authentication failed.';
      });
  }

}
