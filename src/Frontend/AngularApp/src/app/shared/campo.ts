import { Component, input } from '@angular/core';
import { AbstractControl } from '@angular/forms';

@Component({
  selector: 'app-campo',
  template: `
    <label>
      <span class="titulo">{{ etiqueta() }}</span>
      <ng-content />
    </label>
    @if (mensaje(); as texto) {
      <div class="error" role="alert">{{ texto }}</div>
    } @else if (ayuda()) {
      <div class="ayuda">{{ ayuda() }}</div>
    }
  `,
  styles: `
    :host { display: block; }
    label { display: block; }
    .titulo { display: block; font-weight: 600; margin-bottom: 0.25rem; }
    .error { color: var(--rojo); font-size: 0.875rem; margin-top: 0.25rem; }
    .ayuda { color: var(--tinta-2); font-size: 0.875rem; margin-top: 0.25rem; }
  `,
})
export class Campo {
  readonly etiqueta = input.required<string>();
  readonly control = input.required<AbstractControl>();
  readonly ayuda = input('');

  protected mensaje(): string | null {
    const { errors, touched } = this.control();
    if (!errors || !touched) return null;
    if (errors['required']) return 'Este campo es obligatorio.';
    if (errors['email']) return 'Escribe un correo válido.';
    if (errors['minlength']) return `Debe tener al menos ${errors['minlength'].requiredLength} caracteres.`;
    if (errors['maxlength']) return `Admite hasta ${errors['maxlength'].requiredLength} caracteres.`;
    if (errors['min']) return `Debe ser ${errors['min'].min} o más.`;
    if (errors['max']) return `Debe ser ${errors['max'].max} o menos.`;
    if (errors['pattern']) return 'El formato no es válido.';
    return 'El valor no es válido.';
  }
}
