import { Component, Injectable, inject, signal } from '@angular/core';
import { Modal } from './modal';

export interface Pregunta {
  titulo: string;
  mensaje: string;
  accion: string;
  peligro?: boolean;
}

@Injectable({ providedIn: 'root' })
export class Confirmacion {
  readonly pregunta = signal<Pregunta | null>(null);
  private resolver?: (acepta: boolean) => void;

  pedir(pregunta: Pregunta): Promise<boolean> {
    this.pregunta.set(pregunta);
    return new Promise((resolver) => (this.resolver = resolver));
  }

  responder(acepta: boolean): void {
    this.pregunta.set(null);
    this.resolver?.(acepta);
  }
}

@Component({
  selector: 'app-dialogo-confirmacion',
  imports: [Modal],
  template: `
    @if (confirmacion.pregunta(); as p) {
      <app-modal [titulo]="p.titulo" (cerrar)="confirmacion.responder(false)">
        <p>{{ p.mensaje }}</p>
        <div class="d-flex justify-content-end gap-2">
          <button type="button" class="btn btn-secundario" (click)="confirmacion.responder(false)">Cancelar</button>
          <button type="button" class="btn" [class.btn-danger]="p.peligro" [class.btn-primary]="!p.peligro" (click)="confirmacion.responder(true)">{{ p.accion }}</button>
        </div>
      </app-modal>
    }
  `,
})
export class DialogoConfirmacion {
  protected readonly confirmacion = inject(Confirmacion);
}
