import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth';
import { TokenService } from '../../services/token';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html'
})
export class Login {
  email = '';
  password = '';
  message = '';

  constructor(
    private authService: AuthService,
    private tokenService: TokenService,
    private router: Router
  ) {}

  login(): void {
    this.authService.login({
      email: this.email,
      password: this.password
    }).subscribe({
      next: response => {
        this.tokenService.saveAuthData(
          response.token,
          response.role,
          response.name
        );
        this.router.navigate(['/categories']);
      },
      error: error => {
        this.message = error.error?.message || 'Login failed.';
      }
    });
  }
}
