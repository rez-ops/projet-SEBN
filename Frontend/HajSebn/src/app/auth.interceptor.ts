import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse
} from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Router } from '@angular/router';
import { FormateurService } from './services/formateur.service';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {

  constructor(
    private formateurService: FormateurService,
    private router: Router
  ) {}

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    // Cloner la requête et ajouter withCredentials
    const modifiedRequest = request.clone({
      withCredentials: true // Envoie les cookies automatiquement
    });

    return next.handle(modifiedRequest).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 401) {
          // Token expiré ou non valide
          this.formateurService.clearUserData();
          this.router.navigate(['/login']);
        } else if (error.status === 403) {
          // Accès refusé (pas les bonnes permissions)
          this.router.navigate(['/access-denied']);
        }
        
        return throwError(() => error);
      })
    );
  }
}