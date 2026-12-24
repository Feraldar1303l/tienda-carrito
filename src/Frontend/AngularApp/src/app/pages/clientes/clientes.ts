import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ClientesApi } from '../../core/api';
import { Auth } from '../../core/auth';
import { mensajeError } from '../../core/errores';
import { Cliente, Compra, Rol } from '../../core/modelos';
import { Avisos } from '../../shared/avisos';
import { Campo } from '../../shared/campo';
import { Confirmacion } from '../../shared/confirmacion';
import { EstadoLista } from '../../shared/estado-lista';
import { Icono } from '../../shared/icono';
import { ListaCompras } from '../../shared/lista-compras';
import { Listado } from '../../shared/listado';
import { Modal } from '../../shared/modal';
import { textoObligatorio } from '../../shared/validadores';

@Component({
  selector: 'app-clientes',
  imports: [DatePipe, ReactiveFormsModule, Campo, EstadoLista, Icono, ListaCompras, Modal],
  templateUrl: './clientes.html',
})
export class ClientesPage {
  private readonly api = inject(ClientesApi);
  private readonly auth = inject(Auth);
  private readonly avisos = inject(Avisos);
  private readonly confirmacion = inject(Confirmacion);

  protected readonly clientes = new Listado<Cliente>(
    () => this.api.listar(),
    (c) => `${c.nombre} ${c.apellidos} ${c.correo}`,
  );

  protected readonly editando = signal<Cliente | null | undefined>(undefined);
  protected readonly guardando = signal(false);
  protected readonly errorFormulario = signal<string | null>(null);
  protected readonly historial = signal<{ cliente: Cliente; compras: Compra[] } | null>(null);

  protected readonly form = inject(NonNullableFormBuilder).group({
    nombre: ['', textoObligatorio(100)],
    apellidos: ['', textoObligatorio(150)],
    direccion: ['', textoObligatorio(250)],
    correo: ['', [Validators.required, Validators.email, Validators.maxLength(254)]],
    contrasena: '',
    rol: 'Cliente' as Rol,
    activo: true,
  });

  protected esPropia(cliente: Cliente | null | undefined): boolean {
    return !!cliente && cliente.idCliente === this.auth.perfil()?.idCliente;
  }

  protected abrir(cliente: Cliente | null): void {
    this.form.reset(cliente ?? undefined);

    const reglas = [Validators.minLength(8), Validators.maxLength(100)];
    this.form.controls.contrasena.setValidators(cliente ? reglas : [Validators.required, ...reglas]);
    this.form.controls.contrasena.updateValueAndValidity();

    this.errorFormulario.set(null);
    this.editando.set(cliente);
  }

  protected guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const valores = this.form.getRawValue();
    const datos = { ...valores, contrasena: valores.contrasena || null };
    const actual = this.editando();
    this.guardando.set(true);

    (actual ? this.api.actualizar(actual.idCliente, datos) : this.api.crear(datos)).subscribe({
      next: () => {
        this.avisos.exito(actual ? 'Cliente actualizado.' : 'Cliente creado.');
        this.guardando.set(false);
        this.editando.set(undefined);
        this.clientes.recargar();
      },
      error: (error) => {
        this.errorFormulario.set(mensajeError(error));
        this.guardando.set(false);
      },
    });
  }

  protected verCompras(cliente: Cliente): void {
    this.api.compras(cliente.idCliente).subscribe({
      next: (compras) => this.historial.set({ cliente, compras }),
      error: (error) => this.avisos.error(error),
    });
  }

  protected async desactivar(cliente: Cliente): Promise<void> {
    const acepta = await this.confirmacion.pedir({
      titulo: 'Desactivar cliente',
      mensaje: `${cliente.nombre} ${cliente.apellidos} ya no podrá iniciar sesión. Su historial de compras se conserva.`,
      accion: 'Desactivar cliente',
      peligro: true,
    });
    if (!acepta) return;

    this.api.desactivar(cliente.idCliente).subscribe({
      next: () => {
        this.avisos.exito('Cliente desactivado.');
        this.clientes.recargar();
      },
      error: (error) => this.avisos.error(error),
    });
  }
}
