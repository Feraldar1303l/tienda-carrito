import { Component, computed, inject, input, numberAttribute } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ComprasApi } from '../../core/api';
import { EstadoLista } from '../../shared/estado-lista';
import { ListaCompras } from '../../shared/lista-compras';
import { Listado } from '../../shared/listado';

@Component({
  selector: 'app-compras',
  imports: [RouterLink, EstadoLista, ListaCompras],
  template: `
    <div class="encabezado">
      <div>
        <h1>Mis compras</h1>
        <p>Los precios son los que pagaste el día de cada compra.</p>
      </div>
      <a routerLink="/catalogo" class="btn btn-secundario">Ver catálogo</a>
    </div>
    <div class="panel">
      <app-estado-lista [cargando]="compras.cargando()" [error]="compras.error()" [vacia]="!compras.datos().length"
        mensajeVacia="Todavía no tienes compras. Agrega artículos desde el catálogo y confirma tu carrito." (reintentar)="compras.recargar()">
        <app-lista-compras [compras]="compras.datos()" [abierta]="abierta()" />
      </app-estado-lista>
    </div>
  `,
})
export class ComprasPage {
  readonly ver = input(0, { transform: numberAttribute });
  protected readonly abierta = computed(() => this.ver() || null);
  private readonly api = inject(ComprasApi);
  protected readonly compras = new Listado(() => this.api.mias());
}
