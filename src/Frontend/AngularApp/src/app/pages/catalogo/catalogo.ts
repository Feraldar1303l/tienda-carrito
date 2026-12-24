import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { catchError, debounceTime, of, switchMap } from 'rxjs';
import { ArticulosApi } from '../../core/api';
import { mensajeError } from '../../core/errores';
import { ArticuloCatalogo, Disponibilidad } from '../../core/modelos';
import { EstadoLista } from '../../shared/estado-lista';
import { Icono } from '../../shared/icono';
import { TarjetaArticulo } from './tarjeta-articulo';

@Component({
  selector: 'app-catalogo',
  imports: [EstadoLista, Icono, TarjetaArticulo],
  templateUrl: './catalogo.html',
  styleUrl: './catalogo.css',
})
export class CatalogoPage {
  private readonly api = inject(ArticulosApi);

  protected readonly buscar = signal('');
  protected readonly idTienda = signal<number | null>(null);
  private readonly intento = signal(0);

  protected readonly articulos = signal<ArticuloCatalogo[]>([]);
  protected readonly sucursales = signal<Disponibilidad[]>([]);
  protected readonly cargando = signal(true);
  protected readonly error = signal<string | null>(null);

  constructor() {
    const filtros = computed(() => ({ buscar: this.buscar().trim(), idTienda: this.idTienda(), intento: this.intento() }));

    toObservable(filtros)
      .pipe(
        debounceTime(200),
        switchMap(({ buscar, idTienda }) =>
          this.api.catalogo(buscar, idTienda).pipe(
            catchError((error) => {
              this.error.set(mensajeError(error));
              this.cargando.set(false);
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((articulos) => {
        if (!articulos) return;
        this.error.set(null);
        this.articulos.set(articulos);
        this.cargando.set(false);

        if (!this.sucursales().length) {
          const porId = new Map(articulos.flatMap((a) => a.sucursales).map((s) => [s.idTienda, s]));
          this.sucursales.set([...porId.values()].sort((a, b) => a.sucursal.localeCompare(b.sucursal)));
        }
      });
  }

  protected recargar(): void {
    this.cargando.set(true);
    this.intento.update((n) => n + 1);
  }
}
