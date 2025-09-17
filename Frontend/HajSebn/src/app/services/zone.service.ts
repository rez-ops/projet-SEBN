import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { 
  Zone,
  Preuveformation 
} from '../Models/models'; // Import depuis le fichier models.ts

@Injectable({
  providedIn: 'root'
})
export class ZoneService {
  private apiUrl = 'http://localhost:5179/api/Zones';

  constructor(private http: HttpClient) { }

  

  // GET: Toutes les zones
  getAllZones(): Observable<Zone[]> {
    return this.http.get<Zone[]>(this.apiUrl, { 
      withCredentials: true 
    });
  }

  // GET: Zone par ID
  getZoneById(id: number): Observable<Zone> {
    return this.http.get<Zone>(`${this.apiUrl}/${id}`, { 
      withCredentials: true 
    });
  }

  // GET: Zone par nom
  getZoneByNom(nomZone: string): Observable<Zone> {
    return this.http.get<Zone>(
      `${this.apiUrl}/nom/${encodeURIComponent(nomZone)}`, 
      { withCredentials: true }
    );
  }

  // GET: Nombre de preuves par zone
  getPreuvesCountByZone(zoneId: number): Observable<number> {
    return this.http.get<number>(
      `${this.apiUrl}/${zoneId}/preuves/count`, 
      { withCredentials: true }
    );
  }

  // GET: Preuves par zone
  getPreuvesByZone(zoneId: number): Observable<Preuveformation[]> {
    return this.http.get<Preuveformation[]>(
      `${this.apiUrl}/${zoneId}/preuves`, 
      { withCredentials: true }
    );
  }

  // POST: Créer une zone
  createZone(zone: Zone): Observable<Zone> {
    return this.http.post<Zone>(this.apiUrl, zone, { 
      withCredentials: true 
    });
  }

  // PUT: Mettre à jour une zone
  updateZone(id: number, zone: Zone): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, zone, { 
      withCredentials: true 
    });
  }

  // DELETE: Supprimer une zone
  deleteZone(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`, { 
      withCredentials: true 
    });
  }

  // GET: Recherche de zones
  searchZones(searchTerm: string): Observable<Zone[]> {
    const params = new HttpParams().set('search', searchTerm);
    
    return this.http.get<Zone[]>(`${this.apiUrl}/search`, { 
      withCredentials: true, 
      params 
    });
  }

  // GET: Zones avec statistiques
  getZonesWithStats(): Observable<(Zone & { nbPreuves: number })[]> {
    return this.http.get<(Zone & { nbPreuves: number })[]>(
      `${this.apiUrl}/with-stats`, 
      { withCredentials: true }
    );
  }

  // GET: Statistiques des zones
  getZonesStats(): Observable<{ totalZones: number; totalPreuves: number; moyennePreuves: number }> {
    return this.http.get<{ totalZones: number; totalPreuves: number; moyennePreuves: number }>(
      `${this.apiUrl}/stats`, 
      { withCredentials: true }
    );
  }

  // GET: Vérifier si un nom de zone existe déjà
  checkZoneNameExists(nomZone: string, excludeId?: number): Observable<boolean> {
    let url = `${this.apiUrl}/check-name?nom=${encodeURIComponent(nomZone)}`;
    if (excludeId) {
      url += `&excludeId=${excludeId}`;
    }
    
    return this.http.get<boolean>(url, { withCredentials: true });
  }

  // PUT: Changer le nom d'une zone
  updateZoneName(id: number, newName: string): Observable<any> {
    return this.http.patch(
      `${this.apiUrl}/${id}/name`, 
      { nomzone: newName }, 
      { withCredentials: true }
    );
  }

  // GET: Zones populaires (avec le plus de preuves)
  getPopularZones(limit: number = 5): Observable<Zone[]> {
    const params = new HttpParams().set('limit', limit.toString());
    
    return this.http.get<Zone[]>(`${this.apiUrl}/popular`, { 
      withCredentials: true, 
      params 
    });
  }

  // GET: Zones avec formateurs
  getZonesWithFormateurs(): Observable<(Zone & { formateurs: any[] })[]> {
    return this.http.get<(Zone & { formateurs: any[] })[]>(
      `${this.apiUrl}/with-formateurs`, 
      { withCredentials: true }
    );
  }

  // GET: Zones avec opérateurs
  getZonesWithOperateurs(): Observable<(Zone & { operateurs: any[] })[]> {
    return this.http.get<(Zone & { operateurs: any[] })[]>(
      `${this.apiUrl}/with-operateurs`, 
      { withCredentials: true }
    );
  }

  // GET: Distribution des compétences par zone
  getCompetenceDistributionByZone(zoneId: number): Observable<{ [key: string]: number }> {
    return this.http.get<{ [key: string]: number }>(
      `${this.apiUrl}/${zoneId}/competence-distribution`, 
      { withCredentials: true }
    );
  }

  // POST: Créer plusieurs zones en lot
  createZonesBatch(zones: Zone[]): Observable<Zone[]> {
    return this.http.post<Zone[]>(
      `${this.apiUrl}/batch`, 
      zones, 
      { withCredentials: true }
    );
  }

  // GET: Zones actives (avec des preuves)
  getActiveZones(): Observable<Zone[]> {
    return this.http.get<Zone[]>(
      `${this.apiUrl}/active`, 
      { withCredentials: true }
    );
  }

  // GET: Zones inactives (sans preuves)
  getInactiveZones(): Observable<Zone[]> {
    return this.http.get<Zone[]>(
      `${this.apiUrl}/inactive`, 
      { withCredentials: true }
    );
  }

  // GET: Zones par type (si vous avez un champ type)
  getZonesByType(type: string): Observable<Zone[]> {
    const params = new HttpParams().set('type', type);
    
    return this.http.get<Zone[]>(`${this.apiUrl}/by-type`, { 
      withCredentials: true, 
      params 
    });
  }
}