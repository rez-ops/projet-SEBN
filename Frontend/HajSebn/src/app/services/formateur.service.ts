import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject, throwError } from 'rxjs';
import { map, tap, catchError } from 'rxjs/operators';
import { 
  Formateur, 
  Preuveformation, 
  LoginModel, 
  LoginResponse,
  Themeformation,
  Zone,
  Shift
} from '../Models/models';

@Injectable({
  providedIn: 'root'
})
export class FormateurService {
  private apiUrl = 'http://localhost:5179/api/Formateurs';
  private currentUserSubject = new BehaviorSubject<Formateur | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    this.initializeUserFromStorage();
  }

  private initializeUserFromStorage(): void {
    const userData = localStorage.getItem('currentUser');
    if (userData) {
      try {
        const user = JSON.parse(userData);
        this.currentUserSubject.next(user);
      } catch (error) {
        console.error('Error parsing user data from localStorage', error);
        this.clearUserData();
      }
    }
  }

  // GET: Tous les formateurs (Admin seulement)
  getAllFormateurs(): Observable<Formateur[]> {
    return this.http.get<any>(this.apiUrl, { 
      withCredentials: true
    }).pipe(
      map(response => response.$values || response), // Extrait le tableau $values
      catchError(this.handleError)
    );
  }

  // GET: Formateur par matricule
  getFormateurById(matricule: number): Observable<Formateur> {
    return this.http.get<any>(`${this.apiUrl}/${matricule}`, { 
      withCredentials: true
    }).pipe(
      catchError(this.handleError)
    );
  }

  // POST: Créer un formateur (Admin seulement)
  createFormateur(formateur: Formateur): Observable<Formateur> {
    return this.http.post<Formateur>(this.apiUrl, formateur, { 
      withCredentials: true
    }).pipe(
      catchError(this.handleError)
    );
  }

  // PUT: Mettre à jour un formateur
  updateFormateur(matricule: number, formateur: Formateur): Observable<any> {
    return this.http.put(`${this.apiUrl}/${matricule}`, formateur, { 
      withCredentials: true
    }).pipe(
      catchError(this.handleError)
    );
  }

  // DELETE: Supprimer un formateur (Admin seulement)
  deleteFormateur(matricule: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${matricule}`, { 
      withCredentials: true
    }).pipe(
      catchError(this.handleError)
    );
  }

  // POST: Login
  login(loginModel: LoginModel): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, loginModel, {
      withCredentials: true
    }).pipe(
      tap(response => {
        // Stocker les informations utilisateur (le token est dans le cookie HTTP-only)
        const formateur: Formateur = {
          matricule: response.matricule,
          nom: response.nom,
          prenom: response.prenom,
          role: response.role,
          login: loginModel.login,
          motdepasse: '',
          idshift: 0
        };
        
        localStorage.setItem('currentUser', JSON.stringify(formateur));
        this.currentUserSubject.next(formateur);
      }),
      catchError(this.handleError)
    );
  }

  // POST: Logout
  logout(): Observable<any> {
    return this.http.post(`${this.apiUrl}/logout`, {}, { 
      withCredentials: true 
    }).pipe(
      tap(() => {
        this.clearUserData();
      }),
      catchError(this.handleError)
    );
  }

  // GET: Preuves par formateur
  getPreuvesByFormateur(matricule: number): Observable<Preuveformation[]> {
    return this.http.get<any>(
      `${this.apiUrl}/${matricule}/preuves`, 
      { 
        withCredentials: true 
      }
    ).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // Méthode pour créer une preuve de formation
  createPreuveFormation(preuve: Preuveformation): Observable<Preuveformation> {
    return this.http.post<Preuveformation>(
      `${this.apiUrl}/${preuve.createur}/preuves`,
      preuve,
      { 
        withCredentials: true 
      }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // Méthode pour mettre à jour une preuve de formation
  updatePreuveFormation(idpreuve: number, preuve: Preuveformation): Observable<any> {
    return this.http.put(
      `${this.apiUrl}/preuves/${idpreuve}`,
      preuve,
      { 
        withCredentials: true 
      }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // Méthode pour supprimer une preuve de formation
  deletePreuveFormation(idpreuve: number): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/preuves/${idpreuve}`,
      { 
        withCredentials: true 
      }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Thèmes de formation
  getThemes(): Observable<Themeformation[]> {
    const themesUrl = this.apiUrl.replace('Formateurs', 'Themes');
    return this.http.get<any>(themesUrl, { 
      withCredentials: true 
    }).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // GET: Zones
  getZones(): Observable<Zone[]> {
    const zonesUrl = this.apiUrl.replace('Formateurs', 'Zones');
    return this.http.get<any>(zonesUrl, { 
      withCredentials: true 
    }).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // GET: Shifts
  getShifts(): Observable<Shift[]> {
    const shiftsUrl = this.apiUrl.replace('Formateurs', 'Shifts');
    return this.http.get<any>(shiftsUrl, { 
      withCredentials: true 
    }).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // Vérifier si l'utilisateur est connecté
  isLoggedIn(): boolean {
    return this.getCurrentUser() !== null;
  }

  // Dans FormateurService
isAdmin(): boolean {
  const user = this.currentUserSubject.value;
  return user ? user.role.toLowerCase() === 'admin' : false;
}

isFormateur(): boolean {
  const user = this.currentUserSubject.value;
  return user ? user.role.toLowerCase() === 'formateur' : false;
}

  // Obtenir l'utilisateur courant
  getCurrentUser(): Formateur | null {
    return this.currentUserSubject.value;
  }
  
  // Nettoyer les données utilisateur
  public clearUserData(): void {
    localStorage.removeItem('currentUser');
    this.currentUserSubject.next(null);
  }

  // Méthode pour rafraîchir le token
  refreshToken(): Observable<any> {
    return this.http.post(`${this.apiUrl}/refresh-token`, {}, { 
      withCredentials: true 
    }).pipe(
      catchError(this.handleError)
    );
  }

  // Méthode pour changer le mot de passe
  changePassword(oldPassword: string, newPassword: string): Observable<any> {
    const body = { oldPassword, newPassword };
    return this.http.post(`${this.apiUrl}/change-password`, body, { 
      withCredentials: true 
    }).pipe(
      catchError(this.handleError)
    );
  }

  // Méthode pour mettre à jour le profil
  updateProfile(updates: Partial<Formateur>): Observable<Formateur> {
    const currentUser = this.getCurrentUser();
    if (!currentUser) {
      return throwError(() => new Error('Utilisateur non connecté'));
    }
    
    return this.http.put<Formateur>(
      `${this.apiUrl}/${currentUser.matricule}/profile`,
      updates,
      { 
        withCredentials: true 
      }
    ).pipe(
      tap(updatedUser => {
        this.currentUserSubject.next(updatedUser);
        localStorage.setItem('currentUser', JSON.stringify(updatedUser));
      }),
      catchError(this.handleError)
    );
  }

  // Gestion des erreurs
  private handleError(error: any): Observable<never> {
    console.error('An error occurred:', error);
    
    let errorMessage = 'Une erreur est survenue';
    
    if (error.error instanceof ErrorEvent) {
      // Erreur côté client
      errorMessage = `Erreur: ${error.error.message}`;
    } else {
      // Erreur côté serveur
      errorMessage = `Erreur ${error.status}: ${error.message}`;
      
      if (error.status === 401) {
        errorMessage = 'Non autorisé - Veuillez vous reconnecter';
        this.clearUserData();
      } else if (error.status === 403) {
        errorMessage = 'Accès refusé - Permissions insuffisantes';
      } else if (error.status === 404) {
        errorMessage = 'Ressource non trouvée';
      } else if (error.status === 500) {
        errorMessage = 'Erreur interne du serveur';
      }
    }
    
    return throwError(() => new Error(errorMessage));
  }

  // Méthode pour vérifier la connexion au serveur
  checkServerConnection(): Observable<boolean> {
    return this.http.get<boolean>(`${this.apiUrl}/health`, {
      withCredentials: true
    }).pipe(
      catchError(() => {
        return throwError(() => new Error('Serveur inaccessible'));
      })
    );
  }

  // Vérifier si l'utilisateur a un rôle spécifique
  hasRole(role: string): boolean {
    const user = this.getCurrentUser();
    if (!user) return false;
    
    return user.role.toLowerCase() === role.toLowerCase();
  }

  // Vérifier si l'utilisateur a un des rôles spécifiés
  hasAnyRole(roles: string[]): boolean {
    const user = this.getCurrentUser();
    if (!user) return false;
    
    return roles.some(role => user.role.toLowerCase() === role.toLowerCase());
  }
}