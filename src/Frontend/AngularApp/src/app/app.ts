import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ListaAvisos } from './shared/avisos';
import { DialogoConfirmacion } from './shared/confirmacion';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, ListaAvisos, DialogoConfirmacion],
  template: `
    <router-outlet />
    <app-dialogo-confirmacion />
    <app-lista-avisos />
  `,
})
export class App {}
