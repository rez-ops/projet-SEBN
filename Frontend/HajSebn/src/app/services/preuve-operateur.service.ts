import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { 
  Preuveoperateur 
} from '../Models/models'; // Import depuis le fichier models.ts

// Interface pour ValidateNiveauRequest
export interface ValidateNiveauRequest {
  operateurId: number;
  preuveId: number;
  niveauId: number;
}

@Injectable({
  providedIn: 'root'
})
export class PreuveOperateurService {
  private apiUrl = 'http://localhost:5179/api/PreuvesOperateur';

  constructor(private http: HttpClient) { }

  

  // POST: Créer une preuve opérateur
  createPreuveOperateur(preuveOperateur: Preuveoperateur): Observable<Preuveoperateur> {
    return this.http.post<Preuveoperateur>(
      this.apiUrl, 
      preuveOperateur, 
      { withCredentials: true }
    );
  }

  // PUT: Mettre à jour une preuve opérateur
  updatePreuveOperateur(preuveOperateur: Preuveoperateur): Observable<any> {
    return this.http.put(
      this.apiUrl, 
      preuveOperateur, 
      { withCredentials: true }
    );
  }

  // DELETE: Supprimer une preuve opérateur
  deletePreuveOperateur(operateurId: number, preuveId: number, niveauId: number): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/${operateurId}/${preuveId}/${niveauId}`, 
      { withCredentials: true }
    );
  }

  // GET: Obtenir une preuve opérateur spécifique
  getPreuveOperateur(operateurId: number, preuveId: number, niveauId: number): Observable<Preuveoperateur> {
    return this.http.get<Preuveoperateur>(
      `${this.apiUrl}/${operateurId}/${preuveId}/${niveauId}`, 
      { withCredentials: true }
    );
  }

  // GET: Preuves par opérateur
  getByOperateur(operateurId: number): Observable<Preuveoperateur[]> {
    return this.http.get<Preuveoperateur[]>(
      `${this.apiUrl}/operateur/${operateurId}`, 
      { withCredentials: true }
    );
  }

  // GET: Preuves par preuve formation
  getByPreuve(preuveId: number): Observable<Preuveoperateur[]> {
    return this.http.get<Preuveoperateur[]>(
      `${this.apiUrl}/preuve/${preuveId}`, 
      { withCredentials: true }
    );
  }

  // GET: Preuves par opérateur et preuve
  getByOperateurAndPreuve(operateurId: number, preuveId: number): Observable<Preuveoperateur[]> {
    return this.http.get<Preuveoperateur[]>(
      `${this.apiUrl}/operateur/${operateurId}/preuve/${preuveId}`, 
      { withCredentials: true }
    );
  }

  // POST: Valider un niveau
  validateNiveau(request: ValidateNiveauRequest): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/validate`, 
      request, 
      { withCredentials: true }
    );
  }

  // GET: Vérifier si un niveau est validé
  isNiveauValidated(operateurId: number, preuveId: number, niveauId: number): Observable<boolean> {
    return this.http.get<boolean>(
      `${this.apiUrl}/check-validation/${operateurId}/${preuveId}/${niveauId}`, 
      { withCredentials: true }
    );
  }

  // GET: Niveau maximum atteint pour une preuve
  getMaxNiveauAtteint(operateurId: number, preuveId: number): Observable<number> {
    return this.http.get<number>(
      `${this.apiUrl}/max-niveau/${operateurId}/${preuveId}`, 
      { withCredentials: true }
    );
  }

  // GET: Progression par opérateur pour une preuve
  getProgressByOperateur(preuveId: number): Observable<{ [key: number]: number }> {
    return this.http.get<{ [key: number]: number }>(
      `${this.apiUrl}/progress-by-operateur/${preuveId}`, 
      { withCredentials: true }
    );
  }

  // GET: Progression par preuve pour un opérateur
  getProgressByPreuve(operateurId: number): Observable<{ [key: number]: number }> {
    return this.http.get<{ [key: number]: number }>(
      `${this.apiUrl}/progress-by-preuve/${operateurId}`, 
      { withCredentials: true }
    );
  }

  // GET: Statistiques de validation
  getValidationStats(): Observable<{
    totalValidations: number;
    validationsByMonth: { [key: string]: number };
    averageNiveau: number;
  }> {
    return this.http.get<{
      totalValidations: number;
      validationsByMonth: { [key: string]: number };
      averageNiveau: number;
    }>(`${this.apiUrl}/stats`, { withCredentials: true });
  }

  // GET: Historique des validations
  getValidationHistory(operateurId?: number, preuveId?: number): Observable<Preuveoperateur[]> {
    let params = new HttpParams();
    if (operateurId) {
      params = params.set('operateurId', operateurId.toString());
    }
    if (preuveId) {
      params = params.set('preuveId', preuveId.toString());
    }

    return this.http.get<Preuveoperateur[]>(
      `${this.apiUrl}/history`, 
      { withCredentials: true, params }
    );
  }

  // POST: Valider plusieurs niveaux en lot
  validateNiveauxBatch(requests: ValidateNiveauRequest[]): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/validate-batch`, 
      requests, 
      { withCredentials: true }
    );
  }

  // GET: Prérequis manquants pour un niveau
  getMissingPrerequisites(operateurId: number, preuveId: number, niveauId: number): Observable<number[]> {
    return this.http.get<number[]>(
      `${this.apiUrl}/${operateurId}/${preuveId}/${niveauId}/missing-prerequisites`, 
      { withCredentials: true }
    );
  }

  // GET: Vérifier si un opérateur peut valider un niveau
  canValidateNiveau(operateurId: number, preuveId: number, niveauId: number): Observable<{
    canValidate: boolean;
    missingPrerequisites?: number[];
    reason?: string;
  }> {
    return this.http.get<{
      canValidate: boolean;
      missingPrerequisites?: number[];
      reason?: string;
    }>(
      `${this.apiUrl}/${operateurId}/${preuveId}/${niveauId}/can-validate`, 
      { withCredentials: true }
    );
  }
}