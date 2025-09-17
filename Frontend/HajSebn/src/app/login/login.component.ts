import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { FormateurService } from '../services/formateur.service';
import { LoginModel, LoginResponse } from '../Models/models';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  loginForm: FormGroup;
  submitted = false;
  loginError = '';
  isPasswordVisible = false;
  isLoading = false;

  constructor(
    private fb: FormBuilder, 
    private router: Router,
    private formateurService: FormateurService
  ) {
    this.loginForm = this.fb.group({
      username: [
        '',
        [
          Validators.required,
          Validators.minLength(3),
          Validators.pattern(/^[A-Za-z0-9._-]{3,}$/)
        ]
      ],
      password: [
        '',
        [
          Validators.required,
          Validators.minLength(6),
          Validators.pattern(/^(?=.*[A-Za-z])(?=.*\d).+$/)
        ]
      ],
      rememberMe: [false]
    });
  }

  get f() { return this.loginForm.controls; }

  onSubmit() {
    this.submitted = true;
    this.loginError = '';
    
    if (this.loginForm.invalid) {
      return;
    }

    this.isLoading = true;

    const loginModel: LoginModel = {
      login: this.loginForm.value.username.trim(),
      password: this.loginForm.value.password.trim()
    };

    this.formateurService.login(loginModel).subscribe({
      next: (response: LoginResponse) => {
        this.isLoading = false;
        
        // Le token est déjà stocké dans le localStorage par le service
        // Redirection selon le rôle
        if (response.role === 'Admin') {
          this.router.navigate(['/dashboard']);
        } else if (response.role === 'Formateur') {
          this.router.navigate(['/formateur-dashboard']);
        } else {
          this.router.navigate(['/home']);
        }
      },
      error: (error) => {
        this.isLoading = false;
        console.error('Erreur de connexion:', error);
        
        if (error.status === 401) {
          this.loginError = '❌ Identifiant ou mot de passe incorrect.';
        } else if (error.status === 0) {
          this.loginError = '❌ Impossible de se connecter au serveur. Vérifiez votre connexion.';
        } else {
          this.loginError = '❌ Une erreur est survenue lors de la connexion.';
        }
      }
    });
  }

  togglePasswordVisibility(): void {
    this.isPasswordVisible = !this.isPasswordVisible;
  }

  // Méthode pour démo rapide (à enlever en production)
  fillDemoCredentials(role: 'admin' | 'formateur'): void {
    if (role === 'admin') {
      this.loginForm.patchValue({
        username: 'houssem',
        password: 'houssemhoussem1'
      });
    } else {
      this.loginForm.patchValue({
        username: 'formateurA',
        password: 'formateur123'
      });
    }
  }
}