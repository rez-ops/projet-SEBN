import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { 
  Shift 
} from '../Models/models'; // Import depuis le fichier models.ts

// Interface pour les statistiques de personnel
export interface PersonnelStats {
  [key: string]: { formateurs: number; operateurs: number };
}

@Injectable({
  providedIn: 'root'
})
export class ShiftService {
  private apiUrl = 'http://localhost:5179/api/Shifts';

  constructor(private http: HttpClient) { }

 

  // GET: Tous les shifts
  getAllShifts(): Observable<Shift[]> {
    return this.http.get<Shift[]>(this.apiUrl, { 
      withCredentials: true 
    });
  }

  // GET: Shift par ID
  getShiftById(id: number): Observable<Shift> {
    return this.http.get<Shift>(`${this.apiUrl}/${id}`, { 
      withCredentials: true 
    });
  }

  // GET: Détails du shift avec relations
  getShiftDetails(id: number): Observable<Shift> {
    return this.http.get<Shift>(`${this.apiUrl}/${id}/details`, { 
      withCredentials: true 
    });
  }

  // GET: Statistiques de personnel par shift
  getPersonnelStatistics(): Observable<PersonnelStats> {
    return this.http.get<PersonnelStats>(`${this.apiUrl}/stats/personnel`, { 
      withCredentials: true 
    });
  }

  // POST: Créer un shift
  createShift(shift: Shift): Observable<Shift> {
    return this.http.post<Shift>(this.apiUrl, shift, { 
      withCredentials: true 
    });
  }

  // PUT: Mettre à jour un shift
  updateShift(id: number, shift: Shift): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, shift, { 
      withCredentials: true 
    });
  }

  // DELETE: Supprimer un shift
  deleteShift(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`, { 
      withCredentials: true 
    });
  }

  // GET: Shifts avec statistiques détaillées
  getShiftsWithStats(): Observable<(Shift & { nbFormateurs: number; nbOperateurs: number })[]> {
    return this.http.get<(Shift & { nbFormateurs: number; nbOperateurs: number })[]>(
      `${this.apiUrl}/with-stats`, 
      { withCredentials: true }
    );
  }

  // GET: Formateurs d'un shift
  getFormateursByShift(shiftId: number): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.apiUrl}/${shiftId}/formateurs`, 
      { withCredentials: true }
    );
  }

  // GET: Opérateurs d'un shift
  getOperateursByShift(shiftId: number): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.apiUrl}/${shiftId}/operateurs`, 
      { withCredentials: true }
    );
  }

  // PUT: Changer le nom d'un shift
  updateShiftName(id: number, newName: string): Observable<any> {
    return this.http.patch(
      `${this.apiUrl}/${id}/name`, 
      { nomshift: newName }, 
      { withCredentials: true }
    );
  }

  // GET: Vérifier si un nom de shift existe déjà
  checkShiftNameExists(nomShift: string, excludeId?: number): Observable<boolean> {
    let url = `${this.apiUrl}/check-name?nom=${encodeURIComponent(nomShift)}`;
    if (excludeId) {
      url += `&excludeId=${excludeId}`;
    }
    
    return this.http.get<boolean>(url, { withCredentials: true });
  }

  // GET: Statistiques de compétences par shift
  getCompetenceStatsByShift(shiftId: number): Observable<{
    totalCompetences: number;
    moyenneCompetences: number;
    topCompetences: { nom: string; count: number }[];
  }> {
    return this.http.get<{
      totalCompetences: number;
      moyenneCompetences: number;
      topCompetences: { nom: string; count: number }[];
    }>(`${this.apiUrl}/${shiftId}/competence-stats`, { withCredentials: true });
  }

  // GET: Disponibilité des shifts (heures de travail)
  getShiftAvailability(): Observable<{ [key: string]: { start: string; end: string } }> {
    return this.http.get<{ [key: string]: { start: string; end: string } }>(
      `${this.apiUrl}/availability`, 
      { withCredentials: true }
    );
  }

  // POST: Assigner un formateur à un shift
  assignFormateurToShift(shiftId: number, formateurId: number): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/${shiftId}/formateurs/${formateurId}`, 
      {}, 
      { withCredentials: true }
    );
  }

  // POST: Assigner un opérateur à un shift
  assignOperateurToShift(shiftId: number, operateurId: number): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/${shiftId}/operateurs/${operateurId}`, 
      {}, 
      { withCredentials: true }
    );
  }

  // DELETE: Retirer un formateur d'un shift
  removeFormateurFromShift(shiftId: number, formateurId: number): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/${shiftId}/formateurs/${formateurId}`, 
      { withCredentials: true }
    );
  }

  // DELETE: Retirer un opérateur d'un shift
  removeOperateurFromShift(shiftId: number, operateurId: number): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/${shiftId}/operateurs/${operateurId}`, 
      { withCredentials: true }
    );
  }
}