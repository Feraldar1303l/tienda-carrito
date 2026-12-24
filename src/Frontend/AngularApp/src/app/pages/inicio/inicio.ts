import { Component, inject } from '@angular/core';
import { Auth } from '../../core/auth';
import { PanelAdmin } from './panel-admin';
import { ResumenCliente } from './resumen-cliente';

@Component({
  selector: 'app-inicio',
  imports: [PanelAdmin, ResumenCliente],
  template: `
    @if (auth.esAdmin()) { <app-panel-admin /> } @else { <app-resumen-cliente /> }
  `,
})
export class InicioPage {
  protected readonly auth = inject(Auth);
}
