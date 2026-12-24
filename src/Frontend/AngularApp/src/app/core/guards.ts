import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Auth } from './auth';

export const sesionGuard: CanActivateFn = (_ruta, estado) =>
  inject(Auth).token() !== null ||
  inject(Router).createUrlTree(['/login'], { queryParams: { volver: estado.url } });

export const adminGuard: CanActivateFn = () => inject(Auth).esAdmin() || inject(Router).createUrlTree(['/inicio']);

export const invitadoGuard: CanActivateFn = () =>
  inject(Auth).token() === null || inject(Router).createUrlTree(['/inicio']);
