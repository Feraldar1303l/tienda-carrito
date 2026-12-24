import { Routes } from '@angular/router';
import { adminGuard, invitadoGuard, sesionGuard } from './core/guards';
import { Shell } from './layout/shell';

export const routes: Routes = [
  {
    path: 'login',
    title: 'Iniciar sesión · Mostrador',
    canActivate: [invitadoGuard],
    loadComponent: () => import('./pages/login/login').then((m) => m.LoginPage),
  },
  {
    path: '',
    component: Shell,
    canActivate: [sesionGuard],
    canActivateChild: [sesionGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'inicio' },
      { path: 'inicio', title: 'Inicio · Mostrador', loadComponent: () => import('./pages/inicio/inicio').then((m) => m.InicioPage) },
      { path: 'catalogo', title: 'Catálogo · Mostrador', loadComponent: () => import('./pages/catalogo/catalogo').then((m) => m.CatalogoPage) },
      { path: 'carrito', title: 'Carrito · Mostrador', loadComponent: () => import('./pages/carrito/carrito').then((m) => m.CarritoPage) },
      { path: 'compras', title: 'Mis compras · Mostrador', loadComponent: () => import('./pages/compras/compras').then((m) => m.ComprasPage) },
      {
        path: '',
        canActivateChild: [adminGuard],
        children: [
          { path: 'tiendas', title: 'Tiendas · Mostrador', loadComponent: () => import('./pages/tiendas/tiendas').then((m) => m.TiendasPage) },
          { path: 'articulos', title: 'Artículos · Mostrador', loadComponent: () => import('./pages/articulos/articulos').then((m) => m.ArticulosPage) },
          { path: 'inventario', title: 'Inventario · Mostrador', loadComponent: () => import('./pages/inventario/inventario').then((m) => m.InventarioPage) },
          { path: 'clientes', title: 'Clientes · Mostrador', loadComponent: () => import('./pages/clientes/clientes').then((m) => m.ClientesPage) },
        ],
      },
    ],
  },
  { path: '**', redirectTo: 'inicio' },
];
