// ==================== INTERFACES PRINCIPALES ====================

export interface Formateur {
  matricule: number;
  role: string;
  login: string;
  motdepasse: string;
  nom: string;
  prenom: string;
  idshift: number;
  idshiftNavigation?: Shift;
  preuveformations?: Preuveformation[];
}

export interface Niveau {
  idniveau: number;
  nomniveau: string;
  preuveoperateurs?: Preuveoperateur[];
}

export interface Operateur {
  matricule: number;
  nom: string;
  prenom: string;
  idshift: number;
  idshiftNavigation?: Shift;
  preuveoperateurs?: Preuveoperateur[];
}

export interface Preuveformation {
  idpreuve: number;
  nompreuve: string;
  idtheme: number;
  createur: number;
  idzone: number;
  datecreation: string; // Maintenant toujours string depuis l'API
  createurNavigation?: Formateur;
  idthemeNavigation?: Themeformation;
  idzoneNavigation?: Zone;
  preuveoperateurs?: Preuveoperateur[];
}

export interface Preuveoperateur {
  matriculeoperateur: number;
  idpreuve: number;
  idniveau: number;
  datepassage: Date;
  valide?: boolean;
  idniveauNavigation?: Niveau;
  idpreuveNavigation?: Preuveformation;
  matriculeoperateurNavigation?: Operateur;
}

export interface Shift {
  idshift: number;
  nomshift: string;
  formateurs?: Formateur[];
  operateurs?: Operateur[];
}

export interface Themeformation {
  idtheme: number;
  nomtheme: string;
  preuveformations?: Preuveformation[];
}

export interface Zone {
  idzone: number;
  nomzone: string;
  preuveformations?: Preuveformation[];
}


// ==================== INTERFACES POUR LES REQUÊTES ====================

export interface LoginModel {
  login: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  matricule: number;
  nom: string;
  prenom: string;
  role: string;
}

export interface ValidateCompetenceRequest {
  preuveId: number;
  niveau: number;
}

export interface CompetenceProgress {
  [key: number]: number; // preuveId -> niveau max
}

export interface ShiftStats {
  [key: string]: number; // shiftName -> count
}

export interface CompetenceValidation {
  preuveId: number;
  niveau: number;
  datepassage: Date;
  valide: boolean;
  nomPreuve?: string;
  nomNiveau?: string;
}

export type Dictionary<TKey extends string | number | symbol, TValue> = {
  [key in TKey]: TValue;
};

// ==================== INTERFACES POUR LES FILTRES ====================

export interface OperateurFilter {
  shiftId?: number;
  nom?: string;
  prenom?: string;
  hasCompetences?: boolean;
}

export interface PreuveFilter {
  idtheme?: number;
  idzone?: number;
  createur?: number;
  dateDebut?: Date;
  dateFin?: Date;
}

export interface CompetenceFilter {
  matriculeoperateur?: number;
  idpreuve?: number;
  valide?: boolean;
  dateDebut?: Date;
  dateFin?: Date;
}

// ==================== INTERFACES POUR LES STATISTIQUES ====================

export interface StatsFormateur {
  formateur: Formateur;
  nbPreuvesCree: number;
  nbValidations: number;
}

export interface StatsOperateur {
  operateur: Operateur;
  nbCompetencesValidees: number;
  niveauMoyen: number;
}

export interface StatsShift {
  shift: Shift;
  nbFormateurs: number;
  nbOperateurs: number;
  nbCompetencesValidees: number;
}

export interface StatsTheme {
  theme: Themeformation;
  nbPreuves: number;
  nbValidations: number;
}

// ==================== INTERFACES POUR LES FORMULAIRES ====================

export interface CreateFormateurRequest {
  login: string;
  motdepasse: string;
  nom: string;
  prenom: string;
  idshift: number;
  role?: string;
}

export interface UpdateFormateurRequest {
  nom?: string;
  prenom?: string;
  idshift?: number;
  role?: string;
}

export interface CreateOperateurRequest {
  nom: string;
  prenom: string;
  idshift: number;
}

export interface UpdateOperateurRequest {
  nom?: string;
  prenom?: string;
  idshift?: number;
}

export interface CreatePreuveRequest {
  nompreuve: string;
  idtheme: number;
  createur: number;
  idzone: number;
}

export interface UpdatePreuveRequest {
  nompreuve?: string;
  idtheme?: number;
  idzone?: number;
}

export interface CreateNiveauRequest {
  nomniveau: string;
}

export interface CreateThemeRequest {
  nomtheme: string;
}

export interface CreateZoneRequest {
  nomzone: string;
}

// ==================== INTERFACES POUR LES RÉPONSES API ====================

export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message?: string;
  errors?: string[];
}

export interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  pageSize: number;
  currentPage: number;
  totalPages: number;
}

// ==================== INTERFACES POUR LA GESTION DES ERREURS ====================

export interface ApiError {
  status: number;
  message: string;
  timestamp: Date;
  path: string;
  details?: string[];
}

// ==================== TYPES UTILITAIRES ====================

export type UserRole = 'Admin' | 'Formateur' | 'Manager' | 'Operateur';
export type ValidationStatus = 'Valide' | 'EnAttente' | 'Rejete';

export interface SelectOption {
  value: number | string;
  label: string;
  disabled?: boolean;
}

export interface BreadcrumbItem {
  label: string;
  url: string;
  active?: boolean;
}

// ==================== CONSTANTES ====================

export const ROLES: UserRole[] = ['Admin', 'Formateur', 'Manager', 'Operateur'];

export const VALIDATION_STATUS: { [key: string]: ValidationStatus } = {
  VALIDE: 'Valide',
  EN_ATTENTE: 'EnAttente',
  REJETE: 'Rejete'
};

// ==================== FONCTIONS UTILITAIRES ====================

export function formatDate(date: Date): string {
  return new Intl.DateTimeFormat('fr-FR').format(date);
}

export function formatDateTime(date: Date): string {
  return new Intl.DateTimeFormat('fr-FR', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  }).format(date);
}

export function getRoleDisplayName(role: UserRole): string {
  const roleNames: { [key in UserRole]: string } = {
    'Admin': 'Administrateur',
    'Formateur': 'Formateur',
    'Manager': 'Manager',
    'Operateur': 'Opérateur'
  };
  return roleNames[role] || role;
}

export function getValidationStatusDisplayName(status: ValidationStatus): string {
  const statusNames: { [key in ValidationStatus]: string } = {
    'Valide': 'Validé',
    'EnAttente': 'En attente',
    'Rejete': 'Rejeté'
  };
  return statusNames[status] || status;
}

// ==================== CLASSES POUR LA GESTION D'ÉTAT ====================

export class AppState {
  currentUser: Formateur | null = null;
  isAuthenticated: boolean = false;
  isLoading: boolean = false;
  notifications: Notification[] = [];
}

export class Notification {
  id: number;
  type: 'success' | 'error' | 'warning' | 'info';
  message: string;
  duration?: number;
  timestamp: Date;

  constructor(type: 'success' | 'error' | 'warning' | 'info', message: string, duration?: number) {
    this.id = Date.now();
    this.type = type;
    this.message = message;
    this.duration = duration;
    this.timestamp = new Date();
  }
}

// ==================== TYPES POUR LES OBSERVABLES ====================

export interface DataState<T> {
  data: T | null;
  loading: boolean;
  error: string | null;
  timestamp: Date;
}

export function createInitialState<T>(): DataState<T> {
  return {
    data: null,
    loading: false,
    error: null,
    timestamp: new Date()
  };
}