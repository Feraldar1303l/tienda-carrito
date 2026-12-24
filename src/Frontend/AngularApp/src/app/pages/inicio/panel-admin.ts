import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { map } from 'rxjs';
import { ComprasApi } from '../../core/api';
import { EstadoLista } from '../../shared/estado-lista';
import { Listado } from '../../shared/listado';

@Component({
  selector: 'app-panel-admin',
  imports: [CurrencyPipe, DatePipe, RouterLink, EstadoLista],
  templateUrl: './panel-admin.html',
  styleUrl: './panel-admin.css',
})
export class PanelAdmin {
  private readonly api = inject(ComprasApi);
  protected readonly consulta = new Listado(() => this.api.panel().pipe(map((resumen) => [resumen])));
  protected readonly resumen = computed(() => this.consulta.datos()[0]);
}
