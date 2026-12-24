import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TiendasApi } from '../../core/api';
import { mensajeError } from '../../core/errores';
import { Tienda } from '../../core/modelos';
import { Avisos } from '../../shared/avisos';
import { Campo } from '../../shared/campo';
import { Confirmacion } from '../../shared/confirmacion';
import { EstadoLista } from '../../shared/estado-lista';
import { Icono } from '../../shared/icono';
import { Listado } from '../../shared/listado';
import { Modal } from '../../shared/modal';
import { textoObligatorio } from '../../shared/validadores';

@Component({
  selector: 'app-tiendas',
  imports: [DatePipe, ReactiveFormsModule, RouterLink, Campo, EstadoLista, Icono, Modal],
  templateUrl: './tiendas.html',
})
export class TiendasPage {
  private readonly api = inject(TiendasApi);
  private readonly avisos = inject(Avisos);
  private readonly confirmacion = inject(Confirmacion);

  protected readonly tiendas = new Listado<Tienda>(() => this.api.listar(), (t) => `${t.sucursal} ${t.direccion}`);

  protected readonly editando = signal<Tienda | null | undefined>(undefined);
  protected readonly guardando = signal(false);
  protected readonly errorFormulario = signal<string | null>(null);

  protected readonly form = inject(NonNullableFormBuilder).group({
    sucursal: ['', textoObligatorio(100)],
    direccion: ['', textoObligatorio(250)],
    activo: true,
  });

  protected abrir(tienda: Tienda | null): void {
    this.form.reset(tienda ?? undefined);
    this.errorFormulario.set(null);
    this.editando.set(tienda);
  }

  protected guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const datos = this.form.getRawValue();
    const actual = this.editando();
    this.guardando.set(true);

    (actual ? this.api.actualizar(actual.idTienda, datos) : this.api.crear(datos)).subscribe({
      next: () => {
        this.avisos.exito(actual ? 'Tienda actualizada.' : 'Tienda creada.');
        this.guardando.set(false);
        this.editando.set(undefined);
        this.tiendas.recargar();
      },
      error: (error) => {
        this.errorFormulario.set(mensajeError(error));
        this.guardando.set(false);
      },
    });
  }

  protected async desactivar(tienda: Tienda): Promise<void> {
    const acepta = await this.confirmacion.pedir({
      titulo: `Desactivar ${tienda.sucursal}`,
      mensaje: 'La sucursal dejará de aparecer en el catálogo. Su inventario y su historial se conservan y puedes reactivarla al editarla.',
      accion: 'Desactivar tienda',
      peligro: true,
    });
    if (!acepta) return;

    this.api.desactivar(tienda.idTienda).subscribe({
      next: () => {
        this.avisos.exito('Tienda desactivada.');
        this.tiendas.recargar();
      },
      error: (error) => this.avisos.error(error),
    });
  }
}
