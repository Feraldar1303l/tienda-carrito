import { HttpErrorResponse } from '@angular/common/http';

export function mensajeError(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Ocurrió un error inesperado.';
  }

  if (error.status === 0) {
    return 'No hay conexión con el servidor. Revisa que la API esté en ejecución.';
  }

  const campos = Object.values((error.error?.errors ?? {}) as Record<string, string[]>).flat();
  if (campos.length > 0) {
    return campos.join(' ');
  }

  if (error.error?.detail) {
    return error.error.detail;
  }

  return error.status === 403
    ? 'Tu cuenta no tiene permiso para hacer esto.'
    : 'El servidor no pudo completar la operación. Intenta de nuevo.';
}
