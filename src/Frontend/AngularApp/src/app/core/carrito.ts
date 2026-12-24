import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { Carrito, Compra } from './modelos';

@Injectable({ providedIn: 'root' })
export class CarritoStore {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/carrito`;
  private readonly estado = signal<Carrito | null>(null);

  readonly carrito = this.estado.asReadonly();
  readonly piezas = computed(() => this.estado()?.piezas ?? 0);

  cargar = () => this.http.get<Carrito>(this.url).pipe(this.guardar());

  agregar = (idTienda: number, idArticulo: number, cantidad: number) =>
    this.http.post<Carrito>(`${this.url}/detalles`, { idTienda, idArticulo, cantidad }).pipe(this.guardar());

  cambiarCantidad = (idDetalle: number, cantidad: number) =>
    this.http.put<Carrito>(`${this.url}/detalles/${idDetalle}`, { cantidad }).pipe(this.guardar());

  quitar = (idDetalle: number) => this.http.delete<Carrito>(`${this.url}/detalles/${idDetalle}`).pipe(this.guardar());

  vaciar = () => this.http.delete<void>(this.url).pipe(tap(() => this.limpiar()));

  confirmar = (totalEsperado: number) =>
    this.http.post<Compra>(`${this.url}/confirmar`, { totalEsperado }).pipe(tap(() => this.limpiar()));

  olvidar(): void {
    this.estado.set(null);
  }

  private limpiar(): void {
    this.estado.set({ detalles: [], piezas: 0, total: 0 });
  }

  private guardar() {
    return tap<Carrito>((carrito) => this.estado.set(carrito));
  }
}
