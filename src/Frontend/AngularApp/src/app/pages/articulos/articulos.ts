import { CurrencyPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ArticulosApi } from '../../core/api';
import { mensajeError } from '../../core/errores';
import { Articulo } from '../../core/modelos';
import { Avisos } from '../../shared/avisos';
import { Campo } from '../../shared/campo';
import { Confirmacion } from '../../shared/confirmacion';
import { EstadoLista } from '../../shared/estado-lista';
import { Icono } from '../../shared/icono';
import { ImagenArticulo } from '../../shared/imagen-articulo';
import { Listado } from '../../shared/listado';
import { Modal } from '../../shared/modal';
import { textoObligatorio } from '../../shared/validadores';

@Component({
  selector: 'app-articulos',
  imports: [CurrencyPipe, ReactiveFormsModule, RouterLink, Campo, EstadoLista, Icono, ImagenArticulo, Modal],
  templateUrl: './articulos.html',
  styles: `
    .articulo { display: flex; align-items: center; gap: 0.75rem; }
    .articulo app-imagen-articulo { width: 2.75rem; height: 2.75rem; }
    .vista-previa { width: 6rem; height: 6rem; }
  `,
})
export class ArticulosPage {
  private readonly api = inject(ArticulosApi);
  private readonly avisos = inject(Avisos);
  private readonly confirmacion = inject(Confirmacion);

  protected readonly articulos = new Listado<Articulo>(() => this.api.listar(), (a) => `${a.codigo} ${a.descripcion}`);

  protected readonly editando = signal<Articulo | null | undefined>(undefined);
  protected readonly guardando = signal(false);
  protected readonly errorFormulario = signal<string | null>(null);

  protected readonly form = inject(NonNullableFormBuilder).group({
    codigo: ['', textoObligatorio(30)],
    descripcion: ['', textoObligatorio(200)],
    precio: [null as number | null, [
      Validators.required, Validators.min(0.01), Validators.max(9999999.99), Validators.pattern(/^\d+(\.\d{1,2})?$/),
    ]],
    imagenUrl: ['', [Validators.maxLength(500), Validators.pattern(/^(https?:\/\/|\/(?!\/))\S+$/)]],
    activo: true,
  });

  protected abrir(articulo: Articulo | null): void {
    this.form.reset(articulo ? { ...articulo, imagenUrl: articulo.imagenUrl ?? '' } : undefined);
    this.errorFormulario.set(null);
    this.editando.set(articulo);
  }

  protected guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const valores = this.form.getRawValue();
    const datos = { ...valores, precio: valores.precio!, imagenUrl: valores.imagenUrl || null };
    const actual = this.editando();
    this.guardando.set(true);

    (actual ? this.api.actualizar(actual.idArticulo, datos) : this.api.crear(datos)).subscribe({
      next: () => {
        this.avisos.exito(actual ? 'Artículo actualizado.' : 'Artículo creado. Asígnalo a una sucursal para venderlo.');
        this.guardando.set(false);
        this.editando.set(undefined);
        this.articulos.recargar();
      },
      error: (error) => {
        this.errorFormulario.set(mensajeError(error));
        this.guardando.set(false);
      },
    });
  }

  protected async desactivar(articulo: Articulo): Promise<void> {
    const acepta = await this.confirmacion.pedir({
      titulo: 'Desactivar artículo',
      mensaje: `"${articulo.descripcion}" dejará de venderse en todas las sucursales. Las compras ya registradas no cambian.`,
      accion: 'Desactivar artículo',
      peligro: true,
    });
    if (!acepta) return;

    this.api.desactivar(articulo.idArticulo).subscribe({
      next: () => {
        this.avisos.exito('Artículo desactivado.');
        this.articulos.recargar();
      },
      error: (error) => this.avisos.error(error),
    });
  }
}
