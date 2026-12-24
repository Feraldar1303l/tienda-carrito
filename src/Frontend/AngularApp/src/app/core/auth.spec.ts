import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, UrlTree, provideRouter } from '@angular/router';
import { environment } from '../../environments/environment';
import { Auth } from './auth';
import { authInterceptor } from './auth.interceptor';
import { adminGuard, sesionGuard } from './guards';
import { Rol, Sesion } from './modelos';

const sesion = (rol: Rol, minutos = 60): Sesion => ({
  token: 'token-prueba',
  expira: new Date(Date.now() + minutos * 60_000).toISOString(),
  cliente: { idCliente: 1, nombre: 'Ana Ruiz', correo: 'ana@example.com', rol },
});

function preparar(actual?: Sesion) {
  sessionStorage.clear();
  if (actual) sessionStorage.setItem('mostrador.sesion', JSON.stringify(actual));

  TestBed.configureTestingModule({
    providers: [provideRouter([]), provideHttpClient(withInterceptors([authInterceptor])), provideHttpClientTesting()],
  });
  return { http: TestBed.inject(HttpClient), servidor: TestBed.inject(HttpTestingController), auth: TestBed.inject(Auth) };
}

const ejecutar = (guard: typeof adminGuard) =>
  TestBed.runInInjectionContext(() => guard({} as never, { url: '/carrito' } as never));

describe('autenticación', () => {
  it('agrega el token a las llamadas a la API', () => {
    const { http, servidor } = preparar(sesion('Cliente'));
    http.get(`${environment.apiUrl}/carrito`).subscribe();

    expect(servidor.expectOne(`${environment.apiUrl}/carrito`).request.headers.get('Authorization')).toBe('Bearer token-prueba');
  });

  it('no envía el token a otros sitios', () => {
    const { http, servidor } = preparar(sesion('Cliente'));
    http.get('https://example.com/datos').subscribe();

    expect(servidor.expectOne('https://example.com/datos').request.headers.has('Authorization')).toBe(false);
  });

  it('cierra la sesión cuando la API responde 401', () => {
    const { http, servidor, auth } = preparar(sesion('Cliente'));
    const navegar = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    http.get(`${environment.apiUrl}/carrito`).subscribe({ error: () => {} });
    servidor.expectOne(`${environment.apiUrl}/carrito`).flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(auth.perfil()).toBeNull();
    expect(navegar).toHaveBeenCalledWith(['/login'], { queryParams: { sesion: 'vencida' } });
  });

  it('un token vencido no cuenta como sesión y se recuerda la ruta pedida', () => {
    preparar(sesion('Cliente', -1));

    expect(String(ejecutar(sesionGuard) as UrlTree)).toBe('/login?volver=%2Fcarrito');
  });

  it('solo un administrador pasa a las rutas de administración', () => {
    preparar(sesion('Cliente'));
    expect(String(ejecutar(adminGuard) as UrlTree)).toBe('/inicio');

    TestBed.resetTestingModule();
    preparar(sesion('Administrador'));
    expect(ejecutar(adminGuard)).toBe(true);
  });
});
