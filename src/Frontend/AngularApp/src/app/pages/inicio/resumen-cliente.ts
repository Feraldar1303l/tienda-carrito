import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ComprasApi } from '../../core/api';
import { Auth } from '../../core/auth';
import { CarritoStore } from '../../core/carrito';
import { EstadoLista } from '../../shared/estado-lista';
import { ListaCompras } from '../../shared/lista-compras';
import { Listado } from '../../shared/listado';

@Component({
  selector: 'app-resumen-cliente',
  imports: [CurrencyPipe, RouterLink, EstadoLista, ListaCompras],
  template: `
    <div class="encabezado">
      <div>
        <h1>Hola, {{ nombre() }}</h1>
        @if (carrito.carrito(); as c) {
          <p>
            @if (c.piezas) {
              Tienes {{ c.piezas }} {{ c.piezas === 1 ? 'pieza' : 'piezas' }} en el carrito por <span class="precio">{{ c.total | currency }}</span>
            } @else {
              Tu carrito está vacío.
            }
          </p>
        }
      </div>
      <div class="d-flex gap-2">
        <a routerLink="/catalogo" class="btn" [class.btn-primary]="!carrito.piezas()" [class.btn-secundario]="carrito.piezas()">Ver catálogo</a>
        @if (carrito.piezas()) { <a routerLink="/carrito" class="btn btn-primary">Ir al carrito</a> }
      </div>
    </div>

    <section class="panel">
      <div class="panel-cabecera"><h2>Tus últimas compras</h2><a routerLink="/compras">Ver todas</a></div>
      <app-estado-lista [cargando]="compras.cargando()" [error]="compras.error()" [vacia]="!compras.datos().length"
        mensajeVacia="Cuando confirmes una compra aparecerá aquí." (reintentar)="compras.recargar()">
        <app-lista-compras [compras]="compras.datos().slice(0, 3)" />
      </app-estado-lista>
    </section>
  `,
})
export class ResumenCliente {
  private readonly api = inject(ComprasApi);
  private readonly auth = inject(Auth);
  protected readonly carrito = inject(CarritoStore);
  protected readonly compras = new Listado(() => this.api.mias());
  protected readonly nombre = computed(() => this.auth.perfil()?.nombre.split(' ')[0]);
}
