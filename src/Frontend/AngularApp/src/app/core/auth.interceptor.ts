import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../environments/environment';
import { Auth } from './auth';

export const authInterceptor: HttpInterceptorFn = (peticion, siguiente) => {
  const auth = inject(Auth);
  const esLogin = peticion.url.endsWith('/auth/login');

  if (esLogin || !peticion.url.startsWith(environment.apiUrl)) {
    return siguiente(peticion);
  }

  const token = auth.token();
  const autenticada = token ? peticion.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : peticion;

  return siguiente(autenticada).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        auth.cerrar('vencida');
      }
      return throwError(() => error);
    }),
  );
};
