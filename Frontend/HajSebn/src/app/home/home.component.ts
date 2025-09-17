import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { FormateurService } from '../services/formateur.service';
import { PreuveFormationService } from '../services/preuve-formation.service';
import { ThemeFormationService } from '../services/theme-formation.service'; // Ajout de l'import
import { Themeformation, Zone, Formateur, Preuveformation } from '../Models/models';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {
  userRole = 'Utilisateur';
  showForm = false;
  isSubmitting = false;

  // Données dynamiques
  themes: Themeformation[] = [];
  zones: Zone[] = [];
  formateurs: Formateur[] = [];
  currentUser: Formateur | null = null;

  proofForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private formateurService: FormateurService,
    private preuveService: PreuveFormationService,
    private themeService: ThemeFormationService // Injection du service theme
  ) {
    this.proofForm = this.fb.group({
      nompreuve: ['', Validators.required],
      idtheme: ['', Validators.required],
      idzone: ['', Validators.required],
      datecreation: [new Date(), Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadCurrentUser();
    this.loadThemes();
    this.loadZones();
    this.loadFormateurs();
  }

  loadCurrentUser(): void {
    this.currentUser = this.formateurService.getCurrentUser();
    if (this.currentUser) {
      this.userRole = this.currentUser.role;
    }
  }

  loadThemes(): void {
    this.themeService.getAllThemes().subscribe({
      next: (themes) => {
        // Plus de $values, directement le tableau
        this.themes = Array.isArray(themes) ? themes : [];
        console.log('Thèmes chargés:', this.themes);
      },
      error: (error) => {
        console.error('Erreur lors du chargement des thèmes:', error);
        this.themes = [];
      }
    });
  }
  
  // Faites de même pour loadZones() et loadFormateurs()

  loadZones(): void {
    this.formateurService.getZones().subscribe({
      next: (zones) => {
        this.zones = zones;
      },
      error: (error) => {
        console.error('Erreur lors du chargement des zones:', error);
      }
    });
  }

  loadFormateurs(): void {
    this.formateurService.getAllFormateurs().subscribe({
      next: (formateurs) => {
        this.formateurs = formateurs;
      },
      error: (error) => {
        console.error('Erreur lors du chargement des formateurs:', error);
      }
    });
  }

  toggleForm(): void {
    this.showForm = !this.showForm;
    if (!this.showForm) {
      this.proofForm.reset({
        datecreation: new Date()
      });
    }
  }

  // Dans home.component.ts
  onSubmit(): void {
    if (this.proofForm.invalid || !this.currentUser) {
      console.error('Formulaire invalide ou utilisateur non connecté');
      return;
    }
  
    this.isSubmitting = true;
  
    // Récupérer la date du formulaire et s'assurer que c'est un objet Date valide
    let dateValue = this.proofForm.value.datecreation;
    
    // Si c'est une string (venant de datetime-local), la convertir en Date
    if (typeof dateValue === 'string') {
      dateValue = new Date(dateValue);
    }
    
    // S'assurer que c'est une Date valide
    if (!(dateValue instanceof Date) || isNaN(dateValue.getTime())) {
      console.error('Date invalide');
      this.isSubmitting = false;
      return;
    }
  
    const preuveData: Preuveformation = {
      idpreuve: 0,
      nompreuve: this.proofForm.value.nompreuve,
      idtheme: Number(this.proofForm.value.idtheme),
      createur: this.currentUser.matricule,
      idzone: Number(this.proofForm.value.idzone),
      datecreation: dateValue.toISOString(), // Format ISO pour l'API
      idthemeNavigation: undefined,
      idzoneNavigation: undefined,
      createurNavigation: undefined,
      preuveoperateurs: []
    };
  
    console.log('Données envoyées:', preuveData);
  
    this.preuveService.createPreuve(preuveData).subscribe({
      next: (response) => {
        console.log('Preuve créée avec succès:', response);
        this.isSubmitting = false;
        this.showForm = false;
        this.proofForm.reset({
          datecreation: new Date()
        });
        alert('Preuve créée avec succès!');
      },
      error: (error) => {
        console.error('Erreur détaillée:', error);
        this.isSubmitting = false;
        alert('Erreur lors de la création: ' + 
              (error.error?.message || error.message || 'Erreur inconnue'));
      }
    });
  }
  // Méthode utilitaire pour formater la date pour l'input datetime-local
  // Modifier la méthode formatDateForInput
formatDateForInput(date: any): string {
  if (!date) return '';
  
  const dateObj = new Date(date);
  if (isNaN(dateObj.getTime())) return '';
  
  // Ajuster le décalage timezone pour datetime-local
  const localDate = new Date(dateObj.getTime() - (dateObj.getTimezoneOffset() * 60000));
  return localDate.toISOString().slice(0, 16);
}
}