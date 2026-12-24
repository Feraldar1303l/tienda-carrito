import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-estado-lista',
  template: `
    @if (cargando()) {
      <div class="esqueleto" role="status" aria-label="Cargando">
        @for (fila of [1, 2, 3, 4, 5]; track fila) { <span></span> }
      </div>
    } @else if (error()) {
      <div class="mensaje">
        <p class="aviso-error">{{ error() }}</p>
        <button type="button" class="btn btn-secundario" (click)="reintentar.emit()">Reintentar</button>
      </div>
    } @else if (vacia()) {
      <div class="mensaje"><p>{{ mensajeVacia() }}</p></div>
    } @else {
      <ng-content />
    }
  `,
  styles: `
    .esqueleto { display: grid; gap: 0.875rem; padding: 1.25rem 1rem; }
    .esqueleto span { height: 1.25rem; border-radius: 0.25rem; background: #e6ecea; animation: pulso 1.2s ease-in-out infinite alternate; }
    .esqueleto span:nth-child(even) { width: 82%; }
    .mensaje { padding: 2.5rem 1.25rem; text-align: center; color: var(--tinta-2); }
    .mensaje p { max-width: 45ch; margin: 0 auto 1rem; }
    .mensaje p:last-child { margin-bottom: 0; }
    @keyframes pulso { to { opacity: 0.45; } }
  `,
})
export class EstadoLista {
  readonly cargando = input.required<boolean>();
  readonly error = input<string | null>(null);
  readonly vacia = input(false);
  readonly mensajeVacia = input('No hay registros.');
  readonly reintentar = output<void>();
}
