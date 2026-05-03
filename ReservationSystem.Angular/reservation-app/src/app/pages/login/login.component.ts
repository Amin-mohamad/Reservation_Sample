import { Component } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.component.html'
})
export class LoginComponent {

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router
  ) {}

  form = this.fb.group({
    userName: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });

  submit() {
    this.auth.login(this.form.value as any).subscribe({
      next: () => this.router.navigate(['/dashboard'])
    });
  }
}
