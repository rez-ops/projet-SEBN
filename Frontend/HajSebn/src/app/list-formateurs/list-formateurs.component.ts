import { Component, OnInit } from '@angular/core';
import { FormateurService } from '../services/formateur.service';
import { Formateur, Shift } from '../Models/models';
import { Router } from '@angular/router';

@Component({
  selector: 'app-list-formateurs',
  templateUrl: './list-formateurs.component.html',
  styleUrls: ['./list-formateurs.component.css']
})
export class ListFormateursComponent implements OnInit {
  formateurs: Formateur[] = [];
  filteredFormateurs: Formateur[] = [];
  shifts: Shift[] = [];
  selectedShift: number | null = null;
  isLoading: boolean = false;
  errorMessage: string = '';

  constructor(
    private formateurService: FormateurService,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Vérifier les permissions avant de charger
    if (!this.checkPermissions()) {
      this.errorMessage = 'Accès refusé: permissions insuffisantes';
      return;
    }
    
    this.loadFormateurs();
    this.loadShifts();
  }

  loadFormateurs(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.formateurService.getAllFormateurs().subscribe({
      next: (data: Formateur[]) => {
        console.log("data log",data)
        this.formateurs = data;
        console.log("formateurs log",this.formateurs)
        this.filteredFormateurs = [...this.formateurs];
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Erreur lors du chargement des formateurs:', error);
        
        if (error.status === 401) {
          this.errorMessage = 'Session expirée - Veuillez vous reconnecter';
          this.router.navigate(['/login']);
        } else if (error.status === 403) {
          this.errorMessage = 'Accès refusé: permissions insuffisantes';
        } else {
          this.errorMessage = 'Erreur lors du chargement des formateurs';
        }
        
        this.isLoading = false;
      }
    });
  }

  loadShifts(): void {
    this.formateurService.getShifts().subscribe({
      next: (data: Shift[]) => {
        this.shifts = data;
      },
      error: (error) => {
        console.error('Erreur lors du chargement des shifts:', error);
        // On continue sans les shifts, on utilisera les IDs directement
      }
    });
  }

  getShiftName(idShift: number): string {
    const shift = this.shifts.find(s => s.idshift === idShift);
    return shift ? shift.nomshift : `Shift ${idShift}`;
  }

  getShiftHours(idShift: number): string {
    // Logique basée sur l'ID du shift (adaptable selon votre business logic)
    const hoursMapping: { [key: number]: string } = {
      1: '08:00 - 16:00',
      2: '16:00 - 00:00',
      3: '00:00 - 08:00',
      4: '12:00 - 20:00'
    };
    return hoursMapping[idShift] || 'Horaires non définis';
  }

  getShiftColor(idShift: number): string {
    // Couleurs basées sur l'ID du shift
    const colors: { [key: number]: string } = {
      1: '#4CAF50', // Vert
      2: '#2196F3', // Bleu
      3: '#FF9800', // Orange
      4: '#9C27B0'  // Violet
    };
    return colors[idShift] || '#6c757d'; // Gris par défaut
  }

  filterByShift(shiftId: number | null): void {
    this.selectedShift = shiftId;
    if (shiftId === null) {
      this.filteredFormateurs = [...this.formateurs];
    } else {
      this.filteredFormateurs = this.formateurs.filter(f => f.idshift === shiftId);
    }
  }

  getFullName(formateur: Formateur): string {
    return `${formateur.prenom} ${formateur.nom}`;
  }

  getInitials(formateur: Formateur): string {
    if (formateur.prenom && formateur.nom) {
      return `${formateur.prenom[0]}${formateur.nom[0]}`.toUpperCase();
    }
    return '??';
  }

  // Méthode pour rafraîchir la liste
  refreshList(): void {
    this.loadFormateurs();
  }

  // Méthode pour gérer les erreurs de permission
  checkPermissions(): boolean {
    return this.formateurService.isAdmin();
  }

  // Méthode pour formater le rôle
  getRoleDisplay(role: string): string {
    const roles: { [key: string]: string } = {
      'Admin': 'Administrateur',
      'Formateur': 'Formateur'
    };
    return roles[role] || role;
  }
}