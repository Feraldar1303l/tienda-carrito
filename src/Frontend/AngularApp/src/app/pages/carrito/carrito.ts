import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CarritoStore } from '../../core/carrito';
import { mensajeError } from '../../core/errores';
import { CarritoDetalle } from '../../core/modelos';
import { Avisos } from '../../shared/avisos';
import { Confirmacion } from '../../shared/confirmacion';
import { EstadoLista } from '../../shared/estado-lista';
import { Icono } from '../../shared/icono';
import { ImagenArticulo } from '../../shared/imagen-articulo';

@Component({
  selector: 'app-carrito',
  imports: [CurrencyPipe, RouterLink, EstadoLista, Icono, ImagenArticulo],
  templateUrl: './carrito.html',
  styleUrl: './carrito.css',
})
export class CarritoPage {
  protected readonly store = inject(CarritoStore);
  private readonly avisos = inject(Avisos);
  private readonly confirmacion = inject(Confirmacion);
  private readonly router = inject(Router);

  protected readonly cargando = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly ocupado = signal(false);
  protected readonly detalles = computed(() => this.store.carrito()?.detalles ?? []);
  protected readonly hayNoDisponibles = computed(() => this.detalles().some((d) => !d.disponible));

  constructor() {
    this.cargar();
  }

  protected cargar(): void {
    this.cargando.set(true);
    this.error.set(null);
    this.store.cargar().subscribe({
      next: () => this.cargando.set(false),
      error: (error) => {
        this.error.set(mensajeError(error));
        this.cargando.set(false);
      },
    });
  }

  protected cambiarCantidad(detalle: CarritoDetalle, entrada: HTMLInputElement): void {
    const cantidad = entrada.valueAsNumber;
    if (!entrada.reportValidity() || !Number.isInteger(cantidad)) {
      entrada.value = String(detalle.cantidad);
      return;
    }

    this.ocupado.set(true);
    this.store.cambiarCantidad(detalle.idDetalle, cantidad).subscribe({
      next: () => this.ocupado.set(false),
      error: (error) => {
        entrada.value = String(detalle.cantidad);
        this.fallar(error);
      },
    });
  }

  protected quitar(detalle: CarritoDetalle): void {
    this.ocupado.set(true);
    this.store.quitar(detalle.idDetalle).subscribe({
      next: () => this.ocupado.set(false),
      error: (error) => this.fallar(error),
    });
  }

  protected async vaciar(): Promise<void> {
    const acepta = await this.confirmacion.pedir({
      titulo: 'Vaciar carrito',
      mensaje: 'Se quitarán todos los artículos de tu carrito.',
      accion: 'Vaciar carrito',
      peligro: true,
    });
    if (acepta) this.store.vaciar().subscribe({ error: (error) => this.avisos.error(error) });
  }

  protected async confirmar(total: number, totalTexto: string | null): Promise<void> {
    const acepta = await this.confirmacion.pedir({
      titulo: 'Confirmar compra',
      mensaje: `Vas a comprar ${this.store.piezas()} ${this.store.piezas() === 1 ? 'pieza' : 'piezas'} por ${totalTexto}.`,
      accion: 'Confirmar compra',
    });
    if (!acepta) return;

    this.ocupado.set(true);
    this.store.confirmar(total).subscribe({
      next: (compra) => {
        this.avisos.exito(`Compra #${compra.idCompra} registrada.`);
        this.router.navigate(['/compras'], { queryParams: { ver: compra.idCompra } });
      },
      error: (error) => this.fallar(error),
    });
  }

  private fallar(error: unknown): void {
    this.ocupado.set(false);
    this.avisos.error(error);
    this.store.cargar().subscribe({ error: () => {} });
  }
}
