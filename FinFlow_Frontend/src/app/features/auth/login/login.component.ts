import { Component } from '@angular/core';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Router, RouterLink } from '@angular/router';

import { CommonModule } from '@angular/common';

import { AuthService }
from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router
  ) { }

  form = this.fb.group({
    
    email: ['', Validators.required],

    password: ['', Validators.required]
  });
message = '';
error = '';

 login() {

  if (this.form.invalid) return;

  this.auth.login(this.form.value)
    .subscribe({

      next: (res: any) => {

        this.auth.saveToken(res.token);

        this.message = 'Login Successfully';

        setTimeout(() => {

          this.router.navigate(['/add-income']);

        }, 1000);
      },

      error: () => {

        this.error = 'Invalid Email or Password';
      }
    });
}
}