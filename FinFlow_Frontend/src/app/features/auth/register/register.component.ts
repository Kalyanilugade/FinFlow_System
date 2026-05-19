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
  selector: 'app-register',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router
  ) { }

  form = this.fb.group({

    name: ['', Validators.required],

    email: ['', Validators.required],

    password: ['', Validators.required]
  });

 message = '';

register() {

  if (this.form.invalid) return;

  this.auth.register(this.form.value)
    .subscribe({

      next: () => {

        this.message = 'Registration Successful';

        setTimeout(() => {

          this.router.navigate(['/login']);

        }, 1000);
      }
    });
}
}