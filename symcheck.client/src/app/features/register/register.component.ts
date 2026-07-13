import { Component } from '@angular/core';
import { FormBuilder, Validators, AbstractControl, ValidatorFn } from '@angular/forms';
import { Router } from '@angular/router';
import { addIcons } from 'ionicons';
import { eye, eyeOff } from 'ionicons/icons';
import { AuthService } from 'src/app/services/auth/auth.service';
import { RegisterDTO } from 'src/app/models/user.model';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  showPassword = false;
  showRepeatPassword = false;
  errorMsg = '';

  form = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [
      Validators.required,
      Validators.minLength(8),
      this.passwordComplexityValidator()
    ]],
    repeatPassword: ['', Validators.required]
  }, { validators: this.passwordsMatchValidator });

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    addIcons({ eye, eyeOff });
  }

  togglePasswordVisibility(field: 'password' | 'repeatPassword') {
    if (field === 'password') this.showPassword = !this.showPassword;
    else this.showRepeatPassword = !this.showRepeatPassword;
  }

  getPasswordNotEmpty(field: 'password' | 'repeatPassword'): boolean {
    const control = this.form.get(field);
    return !!control?.value?.length;
  }

  passwordComplexityValidator(): ValidatorFn {
    return (control: AbstractControl) => {
      const value = control.value || '';
      if (!value) return null;
      const hasUpperCase = /[A-Z]/.test(value);
      const hasLowerCase = /[a-z]/.test(value);
      const hasDigit = /\d/.test(value);
      const hasSpecialChar = /[!@#$%^&*(),.?":{}|<>]/.test(value);
      const valid = hasUpperCase && hasLowerCase && hasDigit && hasSpecialChar;
      return valid ? null : { passwordComplexity: true };
    };
  }

  passwordsMatchValidator(group: AbstractControl) {
    const pass = group.get('password')?.value;
    const repeatPass = group.get('repeatPassword')?.value;
    return pass === repeatPass ? null : { passwordsMismatch: true };
  }

  onSubmit() {
    if (this.form.invalid) return;

    const name: string = this.form.get('name')!.value!;
    const email: string = this.form.get('email')!.value!;
    const password: string = this.form.get('password')!.value!;

    const dto: RegisterDTO = { name, email, password };
    
    this.errorMsg = '';

    this.authService.register(dto).subscribe({
      next: () => this.router.navigate(['/home']),
      error: (err) => this.errorMsg = err?.error || 'Failed to register. Please try again.'
    });
  }
}
