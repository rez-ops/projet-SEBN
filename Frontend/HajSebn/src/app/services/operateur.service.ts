import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { 
  Operateur, 
  Preuveoperateur, 
  ValidateCompetenceRequest, 
  CompetenceProgress, 
  ShiftStats,
  CompetenceValidation
} from '../Models/models'; // Import depuis le fichier models.ts

@Injectable({
  providedIn: 'root'
})
export class OperateurService {
  private apiUrl = 'http://localhost:5179/api/Operateurs';

  constructor(private http: HttpClient) { }

  















  

  // GET: Tous les opérateurs par shift
  getAllOperateurs(shiftId: number = 0): Observable<Operateur[]> {
    let params = new HttpParams();
    if (shiftId !== 0) {
      params = params.set('shiftId', shiftId.toString());
    }
    return this.http.get<Operateur[]>(this.apiUrl, { 
      withCredentials: true, 
      params 
    });
  }

  // GET: Opérateur par matricule
  getOperateur(matricule: number): Observable<Operateur> {
    return this.http.get<Operateur>(`${this.apiUrl}/${matricule}`, { 
      withCredentials: true 
    });
  }

  // GET: Opérateur avec compétences détaillées
  getOperateurWithCompetences(matricule: number): Observable<Operateur> {
    return this.http.get<Operateur>(`${this.apiUrl}/${matricule}/competences`, { 
      withCredentials: true 
    });
  }

  // GET: Compétences validées d'un opérateur
  getOperateurCompetences(matricule: number): Observable<CompetenceValidation[]> {
    return this.http.get<CompetenceValidation[]>(`${this.apiUrl}/${matricule}/competences-list`, { 
      withCredentials: true 
    });
  }

  // POST: Créer un opérateur
  createOperateur(operateur: Operateur): Observable<Operateur> {
    return this.http.post<Operateur>(this.apiUrl, operateur, { 
      withCredentials: true 
    });
  }

  // PUT: Mettre à jour un opérateur
  updateOperateur(matricule: number, operateur: Operateur): Observable<any> {
    return this.http.put(`${this.apiUrl}/${matricule}`, operateur, { 
      withCredentials: true 
    });
  }

  // DELETE: Supprimer un opérateur
  deleteOperateur(matricule: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${matricule}`, { 
      withCredentials: true 
    });
  }

  // POST: Valider une compétence
  validateCompetence(matricule: number, request: ValidateCompetenceRequest): Observable<Preuveoperateur> {
    return this.http.post<Preuveoperateur>(
      `${this.apiUrl}/${matricule}/validate-competence`, 
      request, 
      { withCredentials: true }
    );
  }

  // GET: Vérifier une compétence
  checkCompetence(matricule: number, preuveId: number, niveauRequis: number): Observable<boolean> {
    const params = new HttpParams()
      .set('preuveId', preuveId.toString())
      .set('niveauRequis', niveauRequis.toString());

    return this.http.get<boolean>(`${this.apiUrl}/${matricule}/check-competence`, { 
      withCredentials: true, 
      params 
    });
  }

  // GET: Niveau maximum de compétence
  getMaxCompetenceLevel(matricule: number, preuveId: number): Observable<number> {
    const params = new HttpParams()
      .set('preuveId', preuveId.toString());

    return this.http.get<number>(`${this.apiUrl}/${matricule}/max-competence-level`, { 
      withCredentials: true, 
      params 
    });
  }

  // GET: Nombre de compétences validées
  getValidatedCompetencesCount(matricule: number): Observable<number> {
    return this.http.get<number>(`${this.apiUrl}/${matricule}/competences-count`, { 
      withCredentials: true 
    });
  }

  // GET: Statistiques par shift
  getOperatorsStatsByShift(): Observable<ShiftStats> {
    return this.http.get<ShiftStats>(`${this.apiUrl}/stats-by-shift`, { 
      withCredentials: true 
    });
  }

  // GET: Progression des compétences
  getCompetenceProgress(matricule: number): Observable<CompetenceProgress> {
    return this.http.get<CompetenceProgress>(`${this.apiUrl}/${matricule}/competence-progress`, { 
      withCredentials: true 
    });
  }

  // GET: Historique des validations
  getValidationHistory(matricule: number): Observable<Preuveoperateur[]> {
    return this.http.get<Preuveoperateur[]>(`${this.apiUrl}/${matricule}/validation-history`, { 
      withCredentials: true 
    });
  }

  

  // PUT: Mettre à jour le statut de validation
  updateValidationStatus(
    matricule: number, 
    preuveId: number, 
    valide: boolean
  ): Observable<any> {
    const body = { valide };
    return this.http.put(
      `${this.apiUrl}/${matricule}/preuves/${preuveId}/validation-status`, 
      body, 
      { withCredentials: true }
    );
  }

  // GET: Recherche d'opérateurs
  searchOperateurs(searchTerm: string, shiftId?: number): Observable<Operateur[]> {
    let params = new HttpParams().set('search', searchTerm);
    if (shiftId) {
      params = params.set('shiftId', shiftId.toString());
    }

    return this.http.get<Operateur[]>(`${this.apiUrl}/search`, { 
      withCredentials: true, 
      params 
    });
  }

  // GET: Opérateurs paginés
  getOperateursPaginated(page: number = 1, pageSize: number = 10, shiftId?: number): Observable<any> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    if (shiftId) {
      params = params.set('shiftId', shiftId.toString());
    }

    return this.http.get<any>(`${this.apiUrl}/paginated`, { 
      withCredentials: true, 
      params 
    });
  }

  // POST: Importer des opérateurs en lot
  importOperateursBatch(operateurs: Operateur[]): Observable<Operateur[]> {
    return this.http.post<Operateur[]>(
      `${this.apiUrl}/batch-import`, 
      operateurs, 
      { withCredentials: true }
    );
  }

  // GET: Statistiques de compétences par opérateur
  getCompetenceStatsByOperateur(matricule: number): Observable<{ total: number, validees: number, enAttente: number }> {
    return this.http.get<{ total: number, validees: number, enAttente: number }>(
      `${this.apiUrl}/${matricule}/competence-stats`, 
      { withCredentials: true }
    );
  }

  // GET: Export des compétences
  exportCompetences(matricule: number): Observable<Blob> {
    return this.http.get(
      `${this.apiUrl}/${matricule}/export-competences`, 
      { 
        withCredentials: true,
        responseType: 'blob'
      }
    );
  }
}