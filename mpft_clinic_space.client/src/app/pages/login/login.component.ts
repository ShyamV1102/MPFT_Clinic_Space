import { Component, inject, OnInit, signal } from '@angular/core';
import { AuthService } from '../../core/auth.service';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-login',
  standalone: false,
  styleUrl: './login.component.css',
  templateUrl: './login.component.html',
})
export class Login implements OnInit {

  loginForm = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
  });

  errorMessage = signal('');

  private authService = inject(AuthService)
  private router = inject(Router)
  constructor() {}

  ngOnInit() {
    if (this.authService.isLoggedIn())
      this.router.navigate(['/requests']);
  }

  onSubmit() {
    if (this.loginForm.invalid)
      return;
    this.errorMessage.set('');
    this.authService.login(
      this.loginForm.value.email ?? '',
      this.loginForm.value.password ?? ''
    ).subscribe({
      next: (result) => {
        if (result.isSuccess)
          this.router.navigate(['requests'])
      },
      error: (err: HttpErrorResponse) => {
        this.errorMessage.set(err.error?.message ?? 'Unable to sign in. Please try again.');
      }

    });
  }
}
