import { Component, Injectable, inject, signal } from '@angular/core';
import { mensajeError } from '../core/errores';
import { Icono } from './icono';

interface Aviso {
  id: number;
  texto: string;
  tipo: 'exito' | 'error';
}

@Injectable({ providedIn: 'root' })
export class Avisos {
  readonly lista = signal<Aviso[]>([]);
  private consecutivo = 0;

  exito(texto: string): void {
    this.mostrar(texto, 'exito', 4000);
  }

  error(error: unknown): void {
    this.mostrar(mensajeError(error), 'error', 8000);
  }

  cerrar(id: number): void {
    this.lista.update((lista) => lista.filter((a) => a.id !== id));
  }

  private mostrar(texto: string, tipo: Aviso['tipo'], duracion: number): void {
    const id = ++this.consecutivo;
    this.lista.update((lista) => [...lista.slice(-1), { id, texto, tipo }]);
    setTimeout(() => this.cerrar(id), duracion);
  }
}

@Component({
  selector: 'app-lista-avisos',
  imports: [Icono],
  template: `
    <div class="avisos" role="status" aria-live="polite">
      @for (aviso of avisos.lista(); track aviso.id) {
        <div class="aviso" [class.error]="aviso.tipo === 'error'">
          <span>{{ aviso.texto }}</span>
          <button type="button" aria-label="Cerrar aviso" (click)="avisos.cerrar(aviso.id)"><app-icono nombre="cerrar" [tamano]="16" /></button>
        </div>
      }
    </div>
  `,
  styles: `
    .avisos { position: fixed; right: 1rem; bottom: 1rem; z-index: 1080; display: grid; gap: 0.5rem; width: min(24rem, calc(100vw - 2rem)); }
    .aviso { display: flex; align-items: flex-start; justify-content: space-between; gap: 0.75rem; padding: 0.75rem 1rem; border-radius: 0.375rem; background: var(--tinta); color: #fff; }
    .aviso.error { background: var(--rojo); }
    button { border: 0; background: none; color: inherit; padding: 0.125rem; }
    button:focus-visible { outline-color: #fff; }
  `,
})
export class ListaAvisos {
  protected readonly avisos = inject(Avisos);
}
