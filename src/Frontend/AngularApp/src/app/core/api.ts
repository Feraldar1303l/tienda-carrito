import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../environments/environment';
import {
  Articulo, ArticuloCatalogo, ArticuloDatos, Cliente, ClienteDatos, Compra, Existencia, ResumenPanel, Tienda, TiendaDatos,
} from './modelos';

abstract class ApiCrud<T, D> {
  protected readonly http = inject(HttpClient);
  protected readonly url: string;

  constructor(recurso: string) {
    this.url = `${environment.apiUrl}/${recurso}`;
  }

  listar = () => this.http.get<T[]>(this.url);
  crear = (datos: D) => this.http.post<T>(this.url, datos);
  actualizar = (id: number, datos: D) => this.http.put<T>(`${this.url}/${id}`, datos);
  desactivar = (id: number) => this.http.delete<void>(`${this.url}/${id}`);
}

@Injectable({ providedIn: 'root' })
export class TiendasApi extends ApiCrud<Tienda, TiendaDatos> {
  constructor() {
    super('tiendas');
  }
}

@Injectable({ providedIn: 'root' })
export class ArticulosApi extends ApiCrud<Articulo, ArticuloDatos> {
  constructor() {
    super('articulos');
  }

  catalogo(buscar: string, idTienda: number | null) {
    const params: Record<string, string | number> = {};
    if (buscar) params['buscar'] = buscar;
    if (idTienda) params['idTienda'] = idTienda;
    return this.http.get<ArticuloCatalogo[]>(`${environment.apiUrl}/catalogo`, { params });
  }
}

@Injectable({ providedIn: 'root' })
export class ClientesApi extends ApiCrud<Cliente, ClienteDatos> {
  constructor() {
    super('clientes');
  }

  compras = (id: number) => this.http.get<Compra[]>(`${this.url}/${id}/compras`);
}

@Injectable({ providedIn: 'root' })
export class InventarioApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/inventario`;

  listar = () => this.http.get<Existencia[]>(this.url);

  asignar = (idTienda: number, idArticulo: number, stock: number) =>
    this.http.post<Existencia>(this.url, { idTienda, idArticulo, stock });

  ajustar = (existencia: Existencia, stockNuevo: number) =>
    this.http.put<void>(`${this.url}/${existencia.idTienda}/${existencia.idArticulo}`, {
      stockAnterior: existencia.stock,
      stockNuevo,
    });

  quitar = (existencia: Existencia) =>
    this.http.delete<void>(`${this.url}/${existencia.idTienda}/${existencia.idArticulo}`);
}

@Injectable({ providedIn: 'root' })
export class ComprasApi {
  private readonly http = inject(HttpClient);

  mias = () => this.http.get<Compra[]>(`${environment.apiUrl}/compras`);
  panel = () => this.http.get<ResumenPanel>(`${environment.apiUrl}/panel`);
}
