import { OperateurService } from './../services/operateur.service';
import { Component, OnInit } from '@angular/core';
import { FormateurService } from '../services/formateur.service';
import { PreuveFormationService } from '../services/preuve-formation.service';
import { ThemeFormationService } from '../services/theme-formation.service';
import { ZoneService } from '../services/zone.service';
import { 
  Preuveformation, 
  Themeformation, 
  Zone,
  Operateur,
  Preuveoperateur
} from '../Models/models';
import { PreuveOperateurService } from '../services/preuve-operateur.service';
import { forkJoin } from 'rxjs';

interface PreuveWithDetails extends Preuveformation {
  operateurs?: OperateurValidation[];
}

interface OperateurValidation {
  matricule: number;
  nom: string;
  prenom: string;
  groupe: string;
  poste: string;
  niveaux: {
    premier: { valide: boolean; date?: string };
    deuxieme: { valide: boolean; date?: string };
    troisieme: { valide: boolean; date?: string };
  };
}

@Component({
  selector: 'app-list-preuves',
  templateUrl: './list-preuves.component.html',
  styleUrls: ['./list-preuves.component.css']
})
export class ListPreuvesComponent implements OnInit {
  themes: Themeformation[] = [];
  preuves: PreuveWithDetails[] = [];
  operateurs: Operateur[] = [];
  zones: Zone[] = [];

  themeSelectionne: Themeformation | null = null;
  preuveSelectionnee: PreuveWithDetails | null = null;
  nouveauOperateur: { matricule?: number } = {};
  showOperateurForm = false;
  isLoading = false;
  errorMessage = '';

  constructor(
    private formateurService: FormateurService,
    private preuveService: PreuveFormationService,
    private operateurService: OperateurService,
    private themeService: ThemeFormationService,
    private zoneService: ZoneService,
    private preuveOperateurService: PreuveOperateurService
  ) {}

  ngOnInit(): void {
    this.loadInitialData();
  }

  private loadInitialData(): void {
    this.loadThemes();
    this.loadZones();
    this.loadOperateurs();
    this.loadPreuvesByFormateur();
  }

  loadPreuvesByFormateur(): void {
    this.isLoading = true;
    this.errorMessage = '';
    
    const currentUser = this.formateurService.getCurrentUser();
    
    if (!currentUser?.matricule) {
      this.errorMessage = 'Utilisateur non connecté';
      this.isLoading = false;
      return;
    }
  
    this.preuveService.getPreuvesByFormateur(currentUser.matricule).subscribe({
      next: (data: Preuveformation[]) => {
        console.log('Preuves du formateur reçues:', data);
        
        if (Array.isArray(data)) {
          this.preuves = data.map((preuve: Preuveformation) => ({
            ...preuve,
            operateurs: []
          }));
        } else {
          console.warn('Format de données inattendu:', data);
          this.preuves = [];
        }
        
        this.isLoading = false;
        console.log('Preuves traitées:', this.preuves);
      },
      error: (error) => {
        console.error('Erreur chargement preuves:', error);
        this.errorMessage = 'Erreur lors du chargement des preuves de formation';
        this.preuves = [];
        this.isLoading = false;
      }
    });
  }

  loadThemes(): void {
    this.themeService.getAllThemes().subscribe({
      next: (data: Themeformation[]) => {
        this.themes = Array.isArray(data) ? data : (data as any)?.$values || [];
        console.log('Thèmes chargés:', this.themes);
      },
      error: (error) => {
        console.error('Erreur chargement thèmes:', error);
        this.themes = [];
      }
    });
  }

  loadOperateurs(): void {
    // Essayer de charger tous les opérateurs avec le shiftId = 0 (tous les shifts)
    this.operateurService.getAllOperateurs(0).subscribe({
      next: (data: Operateur[]) => {
        this.operateurs = Array.isArray(data) ? data : (data as any)?.$values || [];
        console.log('Opérateurs chargés:', this.operateurs.length, this.operateurs);
        
        // Stocker en cache pour un accès rapide
        localStorage.setItem('operateurs_cache', JSON.stringify(this.operateurs));
      },
      error: (error) => {
        console.error('Erreur chargement opérateurs via getAllOperateurs:', error);
        
        // Fallback: récupérer depuis le cache local
        const cache = localStorage.getItem('operateurs_cache');
        if (cache) {
          try {
            this.operateurs = JSON.parse(cache);
            console.log('Opérateurs récupérés du cache:', this.operateurs.length);
          } catch (e) {
            console.error('Erreur parsing cache:', e);
            this.operateurs = [];
          }
        } else {
          this.operateurs = [];
          console.warn('Impossible de charger la liste des opérateurs');
        }
      }
    });
  }

  loadZones(): void {
    this.zoneService.getAllZones().subscribe({
      next: (data: Zone[]) => {
        this.zones = Array.isArray(data) ? data : (data as any)?.$values || [];
        console.log('Zones chargées:', this.zones);
      },
      error: (error) => {
        console.error('Erreur chargement zones:', error);
        this.zones = [];
      }
    });
  }

  getPreuvesByTheme(themeId: number): PreuveWithDetails[] {
    return this.preuves.filter(preuve => preuve.idtheme === themeId);
  }

  getNombrePreuvesParTheme(themeId: number): number {
    return this.getPreuvesByTheme(themeId).length;
  }

  getThemeColor(themeId: number): string {
    const colors = ['#3498db', '#e74c3c', '#2ecc71', '#f39c12', '#9b59b6', '#1abc9c'];
    return colors[themeId % colors.length];
  }

  getThemeIcon(themeId: number): string {
    const icons = ['safety_divider', 'warning', 'moving', 'medical_services', 'construction', 'engineering'];
    return icons[themeId % icons.length];
  }

  getZoneName(zoneId: number): string {
    const zone = this.zones.find(z => z.idzone === zoneId);
    return zone ? zone.nomzone : `Zone ${zoneId}`;
  }

  getThemeName(themeId: number): string {
    const theme = this.themes.find(t => t.idtheme === themeId);
    return theme ? theme.nomtheme : `Thème ${themeId}`;
  }

  getFormateurName(): string {
    const currentUser = this.formateurService.getCurrentUser();
    return currentUser ? `${currentUser.prenom} ${currentUser.nom}` : 'Formateur';
  }

  selectionnerTheme(theme: Themeformation): void {
    this.themeSelectionne = theme;
    this.preuveSelectionnee = null;
  }

  retourListe(): void {
    this.themeSelectionne = null;
    this.preuveSelectionnee = null;
    this.showOperateurForm = false;
  }

  selectionnerPreuve(preuve: PreuveWithDetails): void {
    this.preuveSelectionnee = preuve;
    this.showOperateurForm = false;
    this.loadOperateursForPreuve(preuve.idpreuve);
  }

  loadOperateursForPreuve(preuveId: number): void {
    this.preuveService.getOperateursForPreuve(preuveId).subscribe({
      next: (operateurs: any[]) => {
        if (this.preuveSelectionnee) {
          console.log('Opérateurs reçus pour la preuve:', operateurs);
          
          this.preuveSelectionnee.operateurs = operateurs.map(op => {
            // Si c'est un objet Operateur simple
            if (op.matricule && op.nom) {
              return {
                matricule: op.matricule,
                nom: op.nom,
                prenom: op.prenom || '',
                groupe: op.idshift?.toString() || 'N/A',
                poste: 'Opérateur',
                niveaux: {
                  premier: { valide: false },
                  deuxieme: { valide: false },
                  troisieme: { valide: false }
                }
              };
            }
            
            // Si c'est un objet avec des données de validation
            return {
              matricule: op.matricule || op.matriculeoperateur,
              nom: op.nom || op.matriculeoperateurNavigation?.nom || '',
              prenom: op.prenom || op.matriculeoperateurNavigation?.prenom || '',
              groupe: op.groupe || op.idshift?.toString() || 'N/A',
              poste: 'Opérateur',
              niveaux: {
                premier: { 
                  valide: op.niveau1Valide || (op.idniveau === 1 && op.valide) || false,
                  date: op.niveau1Date || (op.idniveau === 1 ? op.datepassage : undefined)
                },
                deuxieme: { 
                  valide: op.niveau2Valide || (op.idniveau === 2 && op.valide) || false,
                  date: op.niveau2Date || (op.idniveau === 2 ? op.datepassage : undefined)
                },
                troisieme: { 
                  valide: op.niveau3Valide || (op.idniveau === 3 && op.valide) || false,
                  date: op.niveau3Date || (op.idniveau === 3 ? op.datepassage : undefined)
                }
              }
            };
          });
        }
      },
      error: (error) => {
        console.error('Erreur chargement opérateurs de la preuve:', error);
        if (this.preuveSelectionnee) {
          this.preuveSelectionnee.operateurs = [];
        }
      }
    });
  }

  retourPreuves(): void {
    this.preuveSelectionnee = null;
    this.showOperateurForm = false;
  }

  ajouterOperateur(): void {
    if (!this.preuveSelectionnee || !this.nouveauOperateur.matricule) {
      alert('Veuillez saisir un matricule d\'opérateur');
      return;
    }
  
    const matricule = Number(this.nouveauOperateur.matricule);
    
    // Validation du matricule
    if (isNaN(matricule) || matricule <= 0) {
      alert('Le matricule doit être un nombre valide');
      return;
    }
  
    console.log('Tentative ajout opérateur:', matricule, 'à la preuve:', this.preuveSelectionnee.idpreuve);
    console.log('Liste des opérateurs disponibles:', this.operateurs.map(op => op.matricule));
  
    // Vérifier si déjà ajouté
    const dejaAjoute = this.preuveSelectionnee.operateurs?.some(op => op.matricule === matricule);
    if (dejaAjoute) {
      alert('Cet opérateur est déjà associé à cette preuve');
      return;
    }

    // Stratégie 1: Chercher dans la liste locale
    let operateurExistant = this.operateurs.find(op => op.matricule === matricule);
    
    if (operateurExistant) {
      // Opérateur trouvé localement, procéder à l'ajout
      this.procederAjoutOperateur(operateurExistant);
    } else {
      // Stratégie 2: Chercher via l'API individuelle
      console.log('Opérateur non trouvé localement, recherche via API...');
      this.operateurService.getOperateur(matricule).subscribe({
        next: (operateur: Operateur) => {
          console.log('Opérateur trouvé via API:', operateur);
          // Ajouter à la liste locale pour les prochaines fois
          this.operateurs.push(operateur);
          localStorage.setItem('operateurs_cache', JSON.stringify(this.operateurs));
          
          // Procéder à l'ajout
          this.procederAjoutOperateur(operateur);
        },
        error: (error) => {
          console.error('Erreur recherche opérateur via API:', error);
          alert('Opérateur avec le matricule ' + matricule + ' introuvable');
        }
      });
    }
  }

  private procederAjoutOperateur(operateur: Operateur): void {
    if (!this.preuveSelectionnee) return;

    console.log('Procédure ajout opérateur:', operateur);

    // Créer un objet Preuveoperateur pour chaque niveau (1, 2, 3)
    const niveauxACreer = [1, 2, 3]; // Les 3 niveaux
    const preuveOperateurs: Preuveoperateur[] = niveauxACreer.map(niveau => ({
      matriculeoperateur: operateur.matricule,
      idpreuve: this.preuveSelectionnee!.idpreuve,
      idniveau: niveau,
      datepassage: new Date(),
      valide: false
    }));

    // Créer les enregistrements Preuveoperateur via PreuveOperateurService
    const creationObservables = preuveOperateurs.map(po => 
      this.preuveOperateurService.createPreuveOperateur(po)
    );

    // Exécuter toutes les créations en parallèle
    forkJoin(creationObservables).subscribe({
      next: (responses) => {
        console.log('Opérateurs ajoutés avec succès:', responses);
        
        // Créer l'objet OperateurValidation pour l'affichage
        const nouvelOperateurValidation: OperateurValidation = {
          matricule: operateur.matricule,
          nom: operateur.nom,
          prenom: operateur.prenom,
          groupe: operateur.idshift?.toString() || 'N/A',
          poste: 'Opérateur',
          niveaux: {
            premier: { valide: false },
            deuxieme: { valide: false },
            troisieme: { valide: false }
          }
        };

        // Ajouter à la liste locale
        if (!this.preuveSelectionnee!.operateurs) {
          this.preuveSelectionnee!.operateurs = [];
        }
        this.preuveSelectionnee!.operateurs.push(nouvelOperateurValidation);

        // Réinitialiser le formulaire
        this.nouveauOperateur = {};
        this.showOperateurForm = false;
        
        alert('Opérateur ajouté avec succès !');
      },
      error: (error) => {
        console.error('Erreur lors de l\'ajout:', error);
        alert('Erreur lors de l\'ajout de l\'opérateur');
      }
    });
  }

  validerNiveau(preuve: PreuveWithDetails, operateur: OperateurValidation, niveau: 'premier' | 'deuxieme' | 'troisieme'): void {
    const nouvelEtat = !operateur.niveaux[niveau].valide;
    const niveauId = this.getNiveauId(niveau);
    
    if (nouvelEtat) {
      // Tentative de validation via API
      const validationRequest = {
        preuveId: preuve.idpreuve,
        operateurId: operateur.matricule,
        niveau: niveauId
      };

      this.preuveService.validateOperateurForPreuve(validationRequest).subscribe({
        next: () => {
          // Validation réussie - mettre à jour l'interface
          operateur.niveaux[niveau].valide = true;
          operateur.niveaux[niveau].date = new Date().toLocaleDateString('fr-FR');
          console.log('Validation enregistrée avec succès');
        },
        error: (error) => {
          console.error('Erreur lors de la validation:', error);
          alert('Erreur lors de l\'enregistrement de la validation');
        }
      });
    } else {
      // Dévalidation - vous pourriez vouloir ajouter un appel API pour cela aussi
      operateur.niveaux[niveau].valide = false;
      operateur.niveaux[niveau].date = undefined;
      console.log('Niveau dévalidé localement');
    }
  }

  supprimerOperateur(preuve: PreuveWithDetails, operateur: OperateurValidation): void {
    const confirmation = confirm(
      `Êtes-vous sûr de vouloir retirer ${operateur.prenom} ${operateur.nom} de cette preuve ?`
    );
    
    if (!confirmation) {
      return;
    }
  
    this.preuveService.removeOperateurFromPreuve(preuve.idpreuve, operateur.matricule).subscribe({
      next: () => {
        // Supprimer de la liste locale
        if (preuve.operateurs) {
          const index = preuve.operateurs.findIndex(op => op.matricule === operateur.matricule);
          if (index !== -1) {
            preuve.operateurs.splice(index, 1);
          }
        }
        console.log('Opérateur supprimé avec succès');
      },
      error: (error) => {
        console.error('Erreur suppression opérateur:', error);
        alert('Erreur lors de la suppression de l\'opérateur');
      }
    });
  }

  // Méthodes utilitaires
  private getNiveauId(niveau: string): number {
    const niveauxMap: { [key: string]: number } = {
      'premier': 1,
      'deuxieme': 2,
      'troisieme': 3
    };
    return niveauxMap[niveau] || 1;
  }

  hasPreuves(): boolean {
    return this.preuves.length > 0;
  }

  getOperateurByMatricule(matricule: number): Operateur | undefined {
    return this.operateurs.find(op => op.matricule === matricule);
  }

  refreshData(): void {
    this.loadPreuvesByFormateur();
  }
}