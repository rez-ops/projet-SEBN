import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable, catchError, map, of, throwError } from 'rxjs';
import { Preuveformation } from '../Models/models';

export interface ValidatePreuveRequest {
  preuveId: number;
  operateurId: number;
  niveau: number;
}

// Interface pour la réponse de l'API qui contient $values
interface ApiResponseWithValues {
  $id?: string;
  $values: Preuveformation[];
}

@Injectable({
  providedIn: 'root'
})
export class PreuveFormationService {
  private apiUrl = 'http://localhost:5179/api/PreuvesFormation';

  constructor(private http: HttpClient) { }

  private handleError(error: any): Observable<never> {
    console.error('Erreur API PreuveFormationService:', error);
    
    let errorMessage = 'Une erreur est survenue';
    if (error.error instanceof ErrorEvent) {
      // Erreur client
      errorMessage = error.error.message;
    } else {
      // Erreur serveur
      errorMessage = error.error?.message || error.message || 'Erreur serveur';
    }
    
    return throwError(() => new Error(errorMessage));
  }

  // Méthode pour extraire les données de la réponse API
  private extractData(response: any): any {
    return response.$values || response;
  }

  // GET: Toutes les preuves de formation
  getAllPreuves(): Observable<Preuveformation[]> {
    return this.http.get<Preuveformation[]>(this.apiUrl, { 
      withCredentials: true
    }).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Preuve par ID
  getPreuveById(id: number): Observable<Preuveformation> {
    return this.http.get<Preuveformation>(`${this.apiUrl}/${id}`, { 
      withCredentials: true
    }).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Preuve avec détails
  getPreuveDetails(id: number): Observable<Preuveformation> {
    return this.http.get<Preuveformation>(`${this.apiUrl}/${id}/details`, { 
      withCredentials: true
    }).pipe(
      catchError(this.handleError)
    );
  }

  // POST: Créer une preuve
  // Dans preuve-formation.service.ts
  createPreuve(preuve: Preuveformation): Observable<Preuveformation> {
    // Transformer l'objet pour qu'il corresponde au modèle backend
    const requestBody = {
      nompreuve: preuve.nompreuve,
      idtheme: preuve.idtheme,
      createur: preuve.createur,
      idzone: preuve.idzone,
      datecreation: preuve.datecreation
      // Ne pas inclure les propriétés de navigation
    };

    return this.http.post<Preuveformation>(this.apiUrl, requestBody, { 
      withCredentials: true
    }).pipe(
      catchError(this.handleError)
    );
  }

  // PUT: Mettre à jour une preuve
  updatePreuve(id: number, preuve: Preuveformation): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, preuve, { 
      withCredentials: true
    }).pipe(
      catchError(this.handleError)
    );
  }

  // DELETE: Supprimer une preuve
  deletePreuve(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`, { 
      withCredentials: true
    }).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Preuves par formateur (CORRIGÉ)
  getPreuvesByFormateur(formateurId: number): Observable<Preuveformation[]> {
    return this.http.get<Preuveformation[]>(
      `${this.apiUrl}/formateur/${formateurId}`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Preuves par zone
  getPreuvesByZone(zoneId: number): Observable<Preuveformation[]> {
    return this.http.get<any>(
      `${this.apiUrl}/zone/${zoneId}`, 
      { withCredentials: true }
    ).pipe(
      map(response => this.extractData(response)),
      catchError(this.handleError)
    );
  }

  // GET: Preuves par thème
  getPreuvesByTheme(themeId: number): Observable<Preuveformation[]> {
    return this.http.get<any>(
      `${this.apiUrl}/theme/${themeId}`, 
      { withCredentials: true }
    ).pipe(
      map(response => this.extractData(response)),
      catchError(this.handleError)
    );
  }

  // GET: Nombre de preuves par formateur
  countPreuvesByFormateur(formateurId: number): Observable<number> {
    return this.http.get<number>(
      `${this.apiUrl}/formateur/${formateurId}/count`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // POST: Valider un opérateur pour une preuve
  validateOperateurForPreuve(request: ValidatePreuveRequest): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/validate`, 
      request, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Recherche de preuves
  searchPreuves(searchTerm: string, zoneId?: number, themeId?: number): Observable<Preuveformation[]> {
    let params = new HttpParams().set('search', searchTerm);
    
    if (zoneId) {
      params = params.set('zoneId', zoneId.toString());
    }
    
    if (themeId) {
      params = params.set('themeId', themeId.toString());
    }

    return this.http.get<any>(`${this.apiUrl}/search`, { 
      withCredentials: true, 
      params 
    }).pipe(
      map(response => this.extractData(response)),
      catchError(this.handleError)
    );
  }

  // GET: Preuves paginées
  getPreuvesPaginated(page: number = 1, pageSize: number = 10, formateurId?: number): Observable<any> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    if (formateurId) {
      params = params.set('formateurId', formateurId.toString());
    }

    return this.http.get<any>(`${this.apiUrl}/paginated`, { 
      withCredentials: true, 
      params 
    }).pipe(
      map(response => this.extractData(response)),
      catchError(this.handleError)
    );
  }

  // GET: Statistiques des preuves
  getPreuvesStats(): Observable<{ total: number, byZone: any, byTheme: any }> {
    return this.http.get<{ total: number, byZone: any, byTheme: any }>(
      `${this.apiUrl}/stats`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Prérequis d'une preuve
  getPreRequis(preuveId: number): Observable<number[]> {
    return this.http.get<number[]>(
      `${this.apiUrl}/${preuveId}/prerequis`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // POST: Ajouter un prérequis
  addPreRequis(preuveId: number, prerequisId: number): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/${preuveId}/prerequis/${prerequisId}`, 
      {}, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // DELETE: Supprimer un prérequis
  removePreRequis(preuveId: number, prerequisId: number): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/${preuveId}/prerequis/${prerequisId}`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Vérifier si une preuve peut être validée
  canValidatePreuve(preuveId: number, operateurId: number): Observable<{ canValidate: boolean, reason?: string }> {
    const params = new HttpParams().set('operateurId', operateurId.toString());
    
    return this.http.get<{ canValidate: boolean, reason?: string }>(
      `${this.apiUrl}/${preuveId}/can-validate`, 
      { withCredentials: true, params }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Historique des validations pour une preuve
  getValidationHistory(preuveId: number): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.apiUrl}/${preuveId}/validation-history`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // POST: Dupliquer une preuve
  duplicatePreuve(preuveId: number, newName: string): Observable<Preuveformation> {
    return this.http.post<Preuveformation>(
      `${this.apiUrl}/${preuveId}/duplicate`, 
      { newName }, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // PUT: Changer le thème d'une preuve
  changeTheme(preuveId: number, newThemeId: number): Observable<any> {
    return this.http.put(
      `${this.apiUrl}/${preuveId}/theme`, 
      { themeId: newThemeId }, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // PUT: Changer la zone d'une preuve
  changeZone(preuveId: number, newZoneId: number): Observable<any> {
    return this.http.put(
      `${this.apiUrl}/${preuveId}/zone`, 
      { zoneId: newZoneId }, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Opérateurs d'une preuve spécifique
  getOperateursForPreuve(preuveId: number): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.apiUrl}/${preuveId}/operateurs`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }
  

  // POST: Ajouter un opérateur à une preuve
  addOperateurToPreuve(preuveId: number, operateurId: number): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/${preuveId}/operateurs/${operateurId}`, 
      {}, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // DELETE: Supprimer un opérateur d'une preuve
  removeOperateurFromPreuve(preuveId: number, operateurId: number): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/${preuveId}/operateurs/${operateurId}`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }
}