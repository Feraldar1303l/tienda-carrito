import { DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable } from 'rxjs';
import { mensajeError } from '../core/errores';

export class Listado<T> {
  readonly datos = signal<T[]>([]);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);
  readonly filtro = signal('');
  readonly visibles = computed(() => {
    const buscado = normalizar(this.filtro());
    return buscado ? this.datos().filter((dato) => normalizar(this.textoDe(dato)).includes(buscado)) : this.datos();
  });

  private readonly destruir = inject(DestroyRef);

  constructor(
    private readonly origen: () => Observable<T[]>,
    private readonly textoDe: (dato: T) => string = () => '',
  ) {
    this.recargar();
  }

  recargar(): void {
    this.error.set(null);
    this.origen()
      .pipe(takeUntilDestroyed(this.destruir))
      .subscribe({
        next: (datos) => {
          this.datos.set(datos);
          this.cargando.set(false);
        },
        error: (error) => {
          this.error.set(mensajeError(error));
          this.cargando.set(false);
        },
      });
  }
}

export const normalizar = (texto: string) =>
  texto.trim().toLowerCase().normalize('NFD').replace(/\p{Diacritic}/gu, '');
