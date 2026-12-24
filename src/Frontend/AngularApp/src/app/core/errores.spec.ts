import { HttpErrorResponse } from '@angular/common/http';
import { mensajeError } from './errores';

describe('mensajeError', () => {
  const con = (status: number, error: unknown = null) => mensajeError(new HttpErrorResponse({ status, error }));

  it('usa el detalle que envía la API', () => {
    expect(con(409, { detail: 'Solo hay 2 piezas.' })).toBe('Solo hay 2 piezas.');
  });

  it('une los mensajes de validación por campo', () => {
    expect(con(400, { errors: { Precio: ['Precio no válido.'], Codigo: ['Falta el código.'] } })).toBe(
      'Precio no válido. Falta el código.',
    );
  });

  it('distingue la falta de conexión', () => {
    expect(con(0)).toContain('No hay conexión');
  });

  it('da un mensaje genérico si la respuesta no trae detalle', () => {
    expect(con(500)).toContain('Intenta de nuevo');
  });
});
