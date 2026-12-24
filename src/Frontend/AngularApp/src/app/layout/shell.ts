import { Component, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Auth } from '../core/auth';
import { CarritoStore } from '../core/carrito';
import { Icono, NombreIcono } from '../shared/icono';

interface Enlace {
  ruta: string;
  texto: string;
  icono: NombreIcono;
}

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, Icono],
  templateUrl: './shell.html',
  styleUrl: './shell.css',
})
export class Shell {
  protected readonly auth = inject(Auth);
  protected readonly carrito = inject(CarritoStore);
  protected readonly menuAbierto = signal(false);

  protected readonly compra: Enlace[] = [
    { ruta: '/catalogo', texto: 'Catálogo', icono: 'catalogo' },
    { ruta: '/carrito', texto: 'Carrito', icono: 'carrito' },
    { ruta: '/compras', texto: 'Mis compras', icono: 'recibo' },
  ];

  protected readonly administracion: Enlace[] = [
    { ruta: '/tiendas', texto: 'Tiendas', icono: 'tienda' },
    { ruta: '/articulos', texto: 'Artículos', icono: 'etiqueta' },
    { ruta: '/inventario', texto: 'Inventario', icono: 'inventario' },
    { ruta: '/clientes', texto: 'Clientes', icono: 'clientes' },
  ];

  constructor() {
    this.carrito.olvidar();
    this.carrito.cargar().subscribe({ error: () => {} });

    inject(Router)
      .events.pipe(takeUntilDestroyed())
      .subscribe((evento) => {
        if (evento instanceof NavigationEnd) this.menuAbierto.set(false);
      });
  }
}
