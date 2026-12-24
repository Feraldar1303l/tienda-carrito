export type Rol = 'Cliente' | 'Administrador';

export interface Perfil {
  idCliente: number;
  nombre: string;
  correo: string;
  rol: Rol;
}

export interface Sesion {
  token: string;
  expira: string;
  cliente: Perfil;
}

export interface Cliente {
  idCliente: number;
  nombre: string;
  apellidos: string;
  direccion: string;
  correo: string;
  rol: Rol;
  fechaRegistro: string;
  activo: boolean;
}

export interface ClienteDatos {
  nombre: string;
  apellidos: string;
  direccion: string;
  correo: string;
  rol: Rol;
  activo: boolean;
  contrasena: string | null;
}

export interface Tienda {
  idTienda: number;
  sucursal: string;
  direccion: string;
  fechaRegistro: string;
  activo: boolean;
}

export type TiendaDatos = Pick<Tienda, 'sucursal' | 'direccion' | 'activo'>;

export interface Articulo {
  idArticulo: number;
  codigo: string;
  descripcion: string;
  precio: number;
  imagenUrl: string | null;
  stock: number;
  fechaRegistro: string;
  activo: boolean;
}

export type ArticuloDatos = Pick<Articulo, 'codigo' | 'descripcion' | 'precio' | 'imagenUrl' | 'activo'>;

export interface Existencia {
  idTienda: number;
  sucursal: string;
  idArticulo: number;
  codigo: string;
  descripcion: string;
  stock: number;
  fechaAsignacion: string;
}

export interface Disponibilidad {
  idTienda: number;
  sucursal: string;
  stock: number;
}

export interface ArticuloCatalogo {
  idArticulo: number;
  codigo: string;
  descripcion: string;
  precio: number;
  imagenUrl: string | null;
  sucursales: Disponibilidad[];
}

export interface CarritoDetalle {
  idDetalle: number;
  idArticulo: number;
  codigo: string;
  descripcion: string;
  imagenUrl: string | null;
  idTienda: number;
  sucursal: string;
  precioUnitario: number;
  cantidad: number;
  subtotal: number;
  stockDisponible: number;
  disponible: boolean;
}

export interface Carrito {
  detalles: CarritoDetalle[];
  piezas: number;
  total: number;
}

export interface CompraDetalle {
  idArticulo: number;
  codigo: string;
  descripcion: string;
  sucursal: string;
  cantidad: number;
  precioUnitario: number;
  subtotal: number;
}

export interface Compra {
  idCompra: number;
  fechaCompra: string;
  total: number;
  piezas: number;
  detalles: CompraDetalle[];
}

export interface ResumenPanel {
  clientesActivos: number;
  tiendasActivas: number;
  articulosActivos: number;
  comprasDelMes: number;
  ventasDelMes: number;
  existenciasBajas: { idTienda: number; sucursal: string; idArticulo: number; codigo: string; descripcion: string; stock: number }[];
  comprasRecientes: { idCompra: number; cliente: string; fechaCompra: string; piezas: number; total: number }[];
}
