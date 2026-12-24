import { Component, OnInit, computed, inject, input, linkedSignal, numberAttribute, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ArticulosApi, InventarioApi, TiendasApi } from '../../core/api';
import { mensajeError } from '../../core/errores';
import { Articulo, Existencia, Tienda } from '../../core/modelos';
import { Avisos } from '../../shared/avisos';
import { Campo } from '../../shared/campo';
import { Confirmacion } from '../../shared/confirmacion';
import { EstadoLista } from '../../shared/estado-lista';
import { Icono } from '../../shared/icono';
import { Listado } from '../../shared/listado';
import { Modal } from '../../shared/modal';

@Component({
  selector: 'app-inventario',
  imports: [ReactiveFormsModule, Campo, EstadoLista, Icono, Modal],
  templateUrl: './inventario.html',
  styleUrl: './inventario.css',
})
export class InventarioPage implements OnInit {
  readonly tienda = input(0, { transform: numberAttribute });
  readonly buscar = input('');

  private readonly api = inject(InventarioApi);
  private readonly avisos = inject(Avisos);
  private readonly confirmacion = inject(Confirmacion);
  private readonly tiendasApi = inject(TiendasApi);
  private readonly articulosApi = inject(ArticulosApi);

  protected readonly idTienda = linkedSignal(() => this.tienda() || 0);
  protected readonly existencias = new Listado<Existencia>(() => this.api.listar(), (e) => `${e.codigo} ${e.descripcion}`);
  protected readonly tiendas = new Listado<Tienda>(() => this.tiendasApi.listar());
  protected readonly articulos = new Listado<Articulo>(() => this.articulosApi.listar());

  protected readonly filas = computed(() =>
    this.existencias.visibles().filter((e) => !this.idTienda() || e.idTienda === this.idTienda()),
  );

  protected readonly edicion = signal<{ existencia: Existencia; valor: number } | null>(null);
  protected readonly guardando = signal(false);

  protected readonly asignando = signal(false);
  protected readonly errorFormulario = signal<string | null>(null);
  protected readonly form = inject(NonNullableFormBuilder).group({
    idTienda: [null as number | null, Validators.required],
    idArticulo: [null as number | null, Validators.required],
    stock: [0, [Validators.required, Validators.min(0), Validators.max(1000000), Validators.pattern(/^\d+$/)]],
  });

  ngOnInit(): void {
    this.existencias.filtro.set(this.buscar() ?? '');
  }

  protected tiendasActivas = computed(() => this.tiendas.datos().filter((t) => t.activo));

  protected articulosDisponibles(): Articulo[] {
    const idTienda = this.form.controls.idTienda.value;
    const asignados = new Set(this.existencias.datos().filter((e) => e.idTienda === idTienda).map((e) => e.idArticulo));
    return this.articulos.datos().filter((a) => a.activo && !asignados.has(a.idArticulo));
  }

  protected editar(existencia: Existencia): void {
    this.edicion.set({ existencia, valor: existencia.stock });
  }

  protected enEdicion(existencia: Existencia): boolean {
    const actual = this.edicion()?.existencia;
    return actual?.idTienda === existencia.idTienda && actual.idArticulo === existencia.idArticulo;
  }

  protected guardarStock(entrada: HTMLInputElement): void {
    const edicion = this.edicion();
    const valor = entrada.valueAsNumber;
    if (!edicion || !entrada.reportValidity() || Number.isNaN(valor)) return;

    if (valor === edicion.existencia.stock) {
      this.edicion.set(null);
      return;
    }

    this.guardando.set(true);
    this.api.ajustar(edicion.existencia, valor).subscribe({
      next: () => {
        this.avisos.exito(`Stock actualizado: ${valor} en ${edicion.existencia.sucursal}.`);
        this.terminarEdicion();
      },
      error: (error) => {
        this.avisos.error(error);
        this.terminarEdicion();
      },
    });
  }

  protected abrirAsignacion(): void {
    this.form.reset({ idTienda: this.idTienda() || null });
    this.errorFormulario.set(null);
    this.asignando.set(true);
  }

  protected asignar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { idTienda, idArticulo, stock } = this.form.getRawValue();
    this.guardando.set(true);
    this.api.asignar(idTienda!, idArticulo!, stock).subscribe({
      next: (nueva) => {
        this.avisos.exito(`"${nueva.descripcion}" ya está disponible en ${nueva.sucursal}.`);
        this.guardando.set(false);
        this.asignando.set(false);
        this.existencias.recargar();
      },
      error: (error) => {
        this.errorFormulario.set(mensajeError(error));
        this.guardando.set(false);
      },
    });
  }

  protected async quitar(existencia: Existencia): Promise<void> {
    const acepta = await this.confirmacion.pedir({
      titulo: 'Quitar de la sucursal',
      mensaje: `"${existencia.descripcion}" dejará de ofrecerse en ${existencia.sucursal}. También se quitará de los carritos que lo tengan.`,
      accion: 'Quitar artículo',
      peligro: true,
    });
    if (!acepta) return;

    this.api.quitar(existencia).subscribe({
      next: () => {
        this.avisos.exito('Artículo quitado de la sucursal.');
        this.existencias.recargar();
      },
      error: (error) => {
        this.avisos.error(error);
        this.existencias.recargar();
      },
    });
  }

  private terminarEdicion(): void {
    this.guardando.set(false);
    this.edicion.set(null);
    this.existencias.recargar();
  }
}
