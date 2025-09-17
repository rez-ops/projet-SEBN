import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { 
  Themeformation,
  Preuveformation 
} from '../Models/models';

@Injectable({
  providedIn: 'root'
})
export class ThemeFormationService {
  private apiUrl = 'http://localhost:5179/api/ThemesFormation';

  constructor(private http: HttpClient) { }

  private handleError(error: any): Observable<never> {
    console.error('Une erreur est survenue:', error);
    return throwError(() => new Error(error.message || 'Erreur serveur'));
  }

  // GET: Tous les thèmes
  getAllThemes(): Observable<Themeformation[]> {
    return this.http.get<any>(this.apiUrl, { 
      withCredentials: true 
    }).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // GET: Thème par ID
  getThemeById(id: number): Observable<Themeformation> {
    return this.http.get<Themeformation>(`${this.apiUrl}/${id}`, { 
      withCredentials: true 
    }).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Thème par nom
  getThemeByNom(nomTheme: string): Observable<Themeformation> {
    return this.http.get<Themeformation>(
      `${this.apiUrl}/nom/${encodeURIComponent(nomTheme)}`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Nombre de preuves par thème
  getPreuvesCountByTheme(themeId: number): Observable<number> {
    return this.http.get<number>(
      `${this.apiUrl}/${themeId}/preuves/count`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Preuves par thème
  getPreuvesByTheme(themeId: number): Observable<Preuveformation[]> {
    return this.http.get<any>(
      `${this.apiUrl}/${themeId}/preuves`, 
      { withCredentials: true }
    ).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // POST: Créer un thème
  createTheme(theme: Themeformation): Observable<Themeformation> {
    return this.http.post<Themeformation>(this.apiUrl, theme, { 
      withCredentials: true 
    }).pipe(
      catchError(this.handleError)
    );
  }

  // PUT: Mettre à jour un thème
  updateTheme(id: number, theme: Themeformation): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, theme, { 
      withCredentials: true 
    }).pipe(
      catchError(this.handleError)
    );
  }

  // DELETE: Supprimer un thème
  deleteTheme(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`, { 
      withCredentials: true 
    }).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Recherche de thèmes
  searchThemes(searchTerm: string): Observable<Themeformation[]> {
    const params = new HttpParams().set('search', searchTerm);
    
    return this.http.get<any>(`${this.apiUrl}/search`, { 
      withCredentials: true, 
      params 
    }).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // GET: Thèmes avec statistiques
  getThemesWithStats(): Observable<(Themeformation & { nbPreuves: number })[]> {
    return this.http.get<any>(
      `${this.apiUrl}/with-stats`, 
      { withCredentials: true }
    ).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // GET: Statistiques des thèmes
  getThemesStats(): Observable<{ totalThemes: number; totalPreuves: number; moyennePreuves: number }> {
    return this.http.get<{ totalThemes: number; totalPreuves: number; moyennePreuves: number }>(
      `${this.apiUrl}/stats`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Vérifier si un nom de thème existe déjà
  checkThemeNameExists(nomTheme: string, excludeId?: number): Observable<boolean> {
    let url = `${this.apiUrl}/check-name?nom=${encodeURIComponent(nomTheme)}`;
    if (excludeId) {
      url += `&excludeId=${excludeId}`;
    }
    
    return this.http.get<boolean>(url, { withCredentials: true }).pipe(
      catchError(this.handleError)
    );
  }

  // PUT: Changer le nom d'un thème
  updateThemeName(id: number, newName: string): Observable<any> {
    return this.http.patch(
      `${this.apiUrl}/${id}/name`, 
      { nomtheme: newName }, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // GET: Thèmes populaires (avec le plus de preuves)
  getPopularThemes(limit: number = 5): Observable<Themeformation[]> {
    const params = new HttpParams().set('limit', limit.toString());
    
    return this.http.get<any>(`${this.apiUrl}/popular`, { 
      withCredentials: true, 
      params 
    }).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // GET: Thèmes récents
  getRecentThemes(limit: number = 5): Observable<Themeformation[]> {
    const params = new HttpParams().set('limit', limit.toString());
    
    return this.http.get<any>(`${this.apiUrl}/recent`, { 
      withCredentials: true, 
      params 
    }).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // POST: Créer plusieurs thèmes en lot
  createThemesBatch(themes: Themeformation[]): Observable<Themeformation[]> {
    return this.http.post<any>(
      `${this.apiUrl}/batch`, 
      themes, 
      { withCredentials: true }
    ).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // GET: Prérequis entre thèmes
  getThemePrerequisites(themeId: number): Observable<Themeformation[]> {
    return this.http.get<any>(
      `${this.apiUrl}/${themeId}/prerequisites`, 
      { withCredentials: true }
    ).pipe(
      map(response => response.$values || response),
      catchError(this.handleError)
    );
  }

  // POST: Ajouter un prérequis
  addPrerequisite(themeId: number, prerequisiteId: number): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/${themeId}/prerequisites/${prerequisiteId}`, 
      {}, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // DELETE: Supprimer un prérequis
  removePrerequisite(themeId: number, prerequisiteId: number): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/${themeId}/prerequisites/${prerequisiteId}`, 
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }
}