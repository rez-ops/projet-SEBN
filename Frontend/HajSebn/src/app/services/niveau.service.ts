import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { 
  Niveau, 
  Dictionary 
} from '../Models/models'; // Import depuis le fichier models.ts

@Injectable({
  providedIn: 'root'
})
export class NiveauService {
  private apiUrl = 'http://localhost:5179/api/Niveaux';

  constructor(private http: HttpClient) { }

  

  // GET: Tous les niveaux
  getAllNiveaux(): Observable<Niveau[]> {
    return this.http.get<Niveau[]>(this.apiUrl, { 
      withCredentials: true // ← Ajoutez cette ligne
    });
  }


  // GET: Niveau par ID
  getNiveauById(id: number): Observable<Niveau> {
    return this.http.get<Niveau>(`${this.apiUrl}/${id}`, { 
      withCredentials: true 
    });
  }

  // GET: Niveau par nom
  getNiveauByNom(nomNiveau: string): Observable<Niveau> {
    return this.http.get<Niveau>(
      `${this.apiUrl}/nom/${encodeURIComponent(nomNiveau)}`, 
      { withCredentials: true }
    );
  }

  // GET: Vérifier si un niveau existe
  niveauExists(id: number): Observable<boolean> {
    return this.http.get<boolean>(
      `${this.apiUrl}/exists/${id}`, 
      { withCredentials: true }
    );
  }

  // GET: Dictionnaire des niveaux (id -> nom)
  getNiveauxDictionary(): Observable<Dictionary<number, string>> {
    return this.http.get<Dictionary<number, string>>(
      `${this.apiUrl}/dictionary`, 
      { withCredentials: true }
    );
  }

  // POST: Créer un niveau (Admin seulement)
  createNiveau(niveau: Niveau): Observable<Niveau> {
    return this.http.post<Niveau>(
      this.apiUrl, 
      niveau, 
      { withCredentials: true }
    );
  }

  // PUT: Mettre à jour un niveau (Admin seulement)
  updateNiveau(id: number, niveau: Niveau): Observable<any> {
    return this.http.put(
      `${this.apiUrl}/${id}`, 
      niveau, 
      { withCredentials: true }
    );
  }

  // DELETE: Supprimer un niveau (Admin seulement)
  deleteNiveau(id: number): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/${id}`, 
      { withCredentials: true }
    );
  }

  // GET: Recherche de niveaux par terme
  searchNiveaux(searchTerm: string): Observable<Niveau[]> {
    const params = new URLSearchParams();
    params.set('search', searchTerm);
    
    return this.http.get<Niveau[]>(
      `${this.apiUrl}/search?${params.toString()}`, 
      { withCredentials: true }
    );
  }

  // GET: Niveaux paginés
  getNiveauxPaginated(page: number = 1, pageSize: number = 10): Observable<any> {
    const params = new URLSearchParams();
    params.set('page', page.toString());
    params.set('pageSize', pageSize.toString());
    
    return this.http.get<any>(
      `${this.apiUrl}/paginated?${params.toString()}`, 
      { withCredentials: true }
    );
  }

  // GET: Statistiques des niveaux
  getNiveauxStats(): Observable<{ total: number, mostUsed: number }> {
    return this.http.get<{ total: number, mostUsed: number }>(
      `${this.apiUrl}/stats`, 
      { withCredentials: true }
    );
  }

  // POST: Créer plusieurs niveaux en lot
  createNiveauxBatch(niveaux: Niveau[]): Observable<Niveau[]> {
    return this.http.post<Niveau[]>(
      `${this.apiUrl}/batch`, 
      niveaux, 
      { withCredentials: true }
    );
  }

  // PUT: Mettre à jour le nom d'un niveau
  updateNiveauNom(id: number, nouveauNom: string): Observable<any> {
    return this.http.patch(
      `${this.apiUrl}/${id}/nom`, 
      { nomniveau: nouveauNom }, 
      { withCredentials: true }
    );
  }

  // GET: Vérifier si un nom de niveau existe déjà
  checkNomExists(nomNiveau: string, excludeId?: number): Observable<boolean> {
    let url = `${this.apiUrl}/check-nom?nom=${encodeURIComponent(nomNiveau)}`;
    if (excludeId) {
      url += `&excludeId=${excludeId}`;
    }
    
    return this.http.get<boolean>(url, { withCredentials: true });
  }
}