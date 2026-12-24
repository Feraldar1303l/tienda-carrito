import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { Sesion } from './modelos';

const CLAVE = 'mostrador.sesion';

@Injectable({ providedIn: 'root' })
export class Auth {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly sesion = signal<Sesion | null>(leerSesion());

  readonly perfil = computed(() => this.sesion()?.cliente ?? null);
  readonly esAdmin = computed(() => this.perfil()?.rol === 'Administrador');

  token(): string | null {
    const sesion = this.sesion();
    return sesion && new Date(sesion.expira) > new Date() ? sesion.token : null;
  }

  iniciar(correo: string, contrasena: string): Observable<Sesion> {
    return this.http.post<Sesion>(`${environment.apiUrl}/auth/login`, { correo, contrasena }).pipe(
      tap((sesion) => {
        sessionStorage.setItem(CLAVE, JSON.stringify(sesion));
        this.sesion.set(sesion);
      }),
    );
  }

  cerrar(motivo?: 'vencida'): void {
    sessionStorage.removeItem(CLAVE);
    this.sesion.set(null);
    this.router.navigate(['/login'], { queryParams: motivo ? { sesion: motivo } : {} });
  }
}

function leerSesion(): Sesion | null {
  try {
    return JSON.parse(sessionStorage.getItem(CLAVE) ?? 'null');
  } catch {
    return null;
  }
}
