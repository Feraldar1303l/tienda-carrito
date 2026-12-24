import { AfterViewInit, Component, ElementRef, input, output, viewChild } from '@angular/core';
import { Icono } from './icono';

@Component({
  selector: 'app-modal',
  imports: [Icono],
  template: `
    <dialog #dialogo [class.ancho]="ancho()" [attr.aria-label]="titulo()" (cancel)="alCancelar($event)">
      <header>
        <h2>{{ titulo() }}</h2>
        <button type="button" class="btn btn-icono" aria-label="Cerrar" (click)="cerrar.emit()"><app-icono nombre="cerrar" /></button>
      </header>
      <div class="cuerpo"><ng-content /></div>
    </dialog>
  `,
  styles: `
    dialog { width: min(32rem, calc(100vw - 2rem)); max-height: calc(100dvh - 2rem); padding: 0; border: 0; border-radius: 0.375rem; color: var(--tinta); }
    dialog.ancho { width: min(46rem, calc(100vw - 2rem)); }
    dialog::backdrop { background: rgb(0 0 0 / 0.5); }
    header { display: flex; align-items: center; justify-content: space-between; padding: 0.875rem 0.875rem 0.875rem 1.25rem; border-bottom: 1px solid var(--linea); position: sticky; top: 0; background: #fff; z-index: 1; }
    .cuerpo { padding: 1.25rem; }
  `,
})
export class Modal implements AfterViewInit {
  readonly titulo = input.required<string>();
  readonly ancho = input(false);
  readonly cerrar = output<void>();
  private readonly dialogo = viewChild.required<ElementRef<HTMLDialogElement>>('dialogo');

  ngAfterViewInit(): void {
    const dialogo = this.dialogo().nativeElement;
    dialogo.showModal();
    dialogo.querySelector<HTMLElement>('.cuerpo input, .cuerpo select')?.focus();
  }

  protected alCancelar(evento: Event): void {
    evento.preventDefault();
    this.cerrar.emit();
  }
}
