import { Component, HostListener, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FormateurService } from '../services/formateur.service';

interface NavItem {
  path: string;
  title: string;
  icon: string;
}

@Component({
  selector: 'app-nav-bar',
  templateUrl: './nav-bar.component.html',
  styleUrls: ['./nav-bar.component.css']
})
export class NavBarComponent implements OnInit {
  isDropdownOpen = false;
  isMobileMenuOpen = false;
  currentUser = {
    username: 'Utilisateur',
    nom: '',
    prenom: '',
    role: '',
    matricule: 0
  };

  // Seulement les 4 liens demandés - suppression du champ roles
  navItems: NavItem[] = [
    { path: '/home', title: 'Accueil', icon: 'home' },
    { path: '/preuves', title: 'Preuves', icon: 'list_alt' },
    { path: '/list-formateurs', title: 'Formateurs', icon: 'groups' },
    { path: '/operateurs', title: 'Opérateurs', icon: 'engineering' }
  ];

  constructor(
    private router: Router,
    private formateurService: FormateurService
  ) {}

  ngOnInit(): void {
    this.loadCurrentUser();
  }

  loadCurrentUser(): void {
    const userData = localStorage.getItem('currentUser');
    if (userData) {
      try {
        const user = JSON.parse(userData);
        this.currentUser = {
          username: user.login || 'Utilisateur',
          nom: user.nom || '',
          prenom: user.prenom || '',
          role: user.role || '',
          matricule: user.matricule || 0
        };
      } catch (error) {
        console.error('Erreur lors du parsing des données utilisateur:', error);
        this.currentUser.username = 'Utilisateur';
      }
    } else {
      const serviceUser = this.formateurService.getCurrentUser();
      if (serviceUser) {
        this.currentUser = {
          username: serviceUser.login || 'Utilisateur',
          nom: serviceUser.nom || '',
          prenom: serviceUser.prenom || '',
          role: serviceUser.role || '',
          matricule: serviceUser.matricule || 0
        };
      }
    }
  }

  toggleDropdown(): void {
    this.isDropdownOpen = !this.isDropdownOpen;
  }

  toggleMobileMenu(): void {
    this.isMobileMenuOpen = !this.isMobileMenuOpen;
    if (this.isMobileMenuOpen) {
      this.isDropdownOpen = false;
    }
  }

  logout(): void {
    this.formateurService.logout().subscribe({
      next: () => {
        this.router.navigate(['/login']);
        this.isDropdownOpen = false;
        this.isMobileMenuOpen = false;
      },
      error: (error) => {
        console.error('Erreur lors de la déconnexion:', error);
        localStorage.removeItem('token');
        localStorage.removeItem('currentUser');
        this.router.navigate(['/login']);
      }
    });
  }

  // TOUS les liens sont visibles pour tous les utilisateurs connectés
  shouldShowItem(): boolean {
    return this.formateurService.isLoggedIn();
  }

  getRoleDisplay(role: string): string {
    const roles: { [key: string]: string } = {
      'Admin': 'Administrateur',
      'Formateur': 'Formateur',
      'Operateur': 'Opérateur'
    };
    return roles[role] || role;
  }

  getDisplayName(): string {
    if (this.currentUser.nom && this.currentUser.prenom) {
      return `${this.currentUser.prenom} ${this.currentUser.nom}`;
    }
    return this.currentUser.username;
  }

  isActive(path: string): boolean {
    return this.router.url === path;
  }

  @HostListener('document:click', ['$event'])
  onClick(event: MouseEvent): void {
    const target = event.target as HTMLElement;
    if (!target.closest('.user-profile')) {
      this.isDropdownOpen = false;
    }
  }

  onNavigate(): void {
    this.isMobileMenuOpen = false;
    this.isDropdownOpen = false;
  }

  isLoggedIn(): boolean {
    return this.formateurService.isLoggedIn();
  }
}