import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, input, linkedSignal, signal } from '@angular/core';
import { CarritoStore } from '../../core/carrito';
import { ArticuloCatalogo } from '../../core/modelos';
import { Avisos } from '../../shared/avisos';
import { ImagenArticulo } from '../../shared/imagen-articulo';

@Component({
  selector: 'app-tarjeta-articulo',
  imports: [CurrencyPipe, ImagenArticulo],
  templateUrl: './tarjeta-articulo.html',
  styleUrl: './tarjeta-articulo.css',
})
export class TarjetaArticulo {
  readonly articulo = input.required<ArticuloCatalogo>();

  private readonly carrito = inject(CarritoStore);
  private readonly avisos = inject(Avisos);

  protected readonly idTienda = linkedSignal(
    () => [...this.articulo().sucursales].sort((a, b) => b.stock - a.stock)[0]?.idTienda ?? 0,
  );
  protected readonly cantidad = signal(1);
  protected readonly agregando = signal(false);

  protected readonly hayExistencia = computed(() => this.articulo().sucursales.some((s) => s.stock > 0));

  protected readonly disponibles = computed(() => {
    const stock = this.articulo().sucursales.find((s) => s.idTienda === this.idTienda())?.stock ?? 0;
    const enCarrito =
      this.carrito.carrito()?.detalles.find((d) => d.idTienda === this.idTienda() && d.idArticulo === this.articulo().idArticulo)
        ?.cantidad ?? 0;
    return Math.max(0, stock - enCarrito);
  });

  protected readonly cantidadValida = computed(
    () => Number.isInteger(this.cantidad()) && this.cantidad() >= 1 && this.cantidad() <= this.disponibles(),
  );

  protected agregar(): void {
    if (!this.cantidadValida()) return;

    this.agregando.set(true);
    this.carrito.agregar(this.idTienda(), this.articulo().idArticulo, this.cantidad()).subscribe({
      next: () => {
        this.avisos.exito(`Agregado al carrito: ${this.articulo().descripcion}.`);
        this.cantidad.set(1);
        this.agregando.set(false);
      },
      error: (error) => {
        this.avisos.error(error);
        this.agregando.set(false);
      },
    });
  }
}
