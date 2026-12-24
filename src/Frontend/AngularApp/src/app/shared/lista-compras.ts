import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { Compra } from '../core/modelos';
import { Icono } from './icono';

@Component({
  selector: 'app-lista-compras',
  imports: [CurrencyPipe, DatePipe, Icono],
  template: `
    @for (compra of compras(); track compra.idCompra) {
      <details [open]="compra.idCompra === abierta()">
        <summary>
          <app-icono nombre="flecha" />
          <span class="folio">Compra #{{ compra.idCompra }}</span>
          <span class="suave fecha">{{ compra.fechaCompra | date: 'd MMM y, HH:mm' }}</span>
          <span class="suave piezas">{{ compra.piezas }} {{ compra.piezas === 1 ? 'pieza' : 'piezas' }}</span>
          <strong class="numero">{{ compra.total | currency }}</strong>
        </summary>
        <table class="tabla">
          <thead>
            <tr><th>Artículo</th><th>Sucursal</th><th class="numero">Precio</th><th class="numero">Cantidad</th><th class="numero">Subtotal</th></tr>
          </thead>
          <tbody>
            @for (detalle of compra.detalles; track $index) {
              <tr>
                <td class="principal"><div>{{ detalle.descripcion }}<div class="codigo">{{ detalle.codigo }}</div></div></td>
                <td data-etiqueta="Sucursal">{{ detalle.sucursal }}</td>
                <td class="numero" data-etiqueta="Precio">{{ detalle.precioUnitario | currency }}</td>
                <td class="numero" data-etiqueta="Cantidad">{{ detalle.cantidad }}</td>
                <td class="numero" data-etiqueta="Subtotal">{{ detalle.subtotal | currency }}</td>
              </tr>
            }
          </tbody>
        </table>
      </details>
    }
  `,
  styles: `
    details { border-bottom: 1px solid var(--linea); }
    details:last-child { border-bottom: 0; }
    summary { display: grid; grid-template-columns: auto 1fr auto auto 7.5rem; gap: 0.25rem 1rem; align-items: center; padding: 0.875rem 1rem; list-style: none; cursor: pointer; }
    summary::-webkit-details-marker { display: none; }
    summary:hover { background: #f8faf9; }
    summary:focus-visible { outline-offset: -2px; }
    summary app-icono { transition: transform 150ms ease-out; color: var(--tinta-2); }
    details[open] summary app-icono { transform: rotate(90deg); }
    .folio { font-weight: 600; }
    details .tabla { background: #f8faf9; border-top: 1px solid var(--linea); }
    @media (max-width: 767.98px) {
      summary { grid-template-columns: auto 1fr auto; }
      .fecha { grid-column: 2; grid-row: 2; }
      .piezas { grid-column: 3; grid-row: 2; text-align: right; }
    }
  `,
})
export class ListaCompras {
  readonly compras = input.required<Compra[]>();
  readonly abierta = input<number | null>(null);
}
