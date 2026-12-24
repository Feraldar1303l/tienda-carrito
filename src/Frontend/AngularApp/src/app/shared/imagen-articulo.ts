import { Component, effect, input, signal } from '@angular/core';
import { Icono } from './icono';

@Component({
  selector: 'app-imagen-articulo',
  imports: [Icono],
  template: `
    @if (url() && !fallo()) {
      <img [src]="url()" alt="" loading="lazy" (error)="fallo.set(true)" />
    } @else {
      <app-icono nombre="imagen" [tamano]="28" />
    }
  `,
  styles: `
    :host { display: grid; grid-template: minmax(0, 1fr) / minmax(0, 1fr); place-items: center; overflow: hidden; background: #edf2f0; color: #84918c; border-radius: 0.375rem; }
    img { width: 100%; height: 100%; object-fit: contain; }
  `,
})
export class ImagenArticulo {
  readonly url = input<string | null>(null);
  protected readonly fallo = signal(false);

  constructor() {
    effect(() => {
      this.url();
      this.fallo.set(false);
    });
  }
}
