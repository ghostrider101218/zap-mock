import { HttpErrorResponse } from '@angular/common/http';

export function mensajeDe(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    const mensaje = error.error?.mensaje;
    if (typeof mensaje === 'string' && mensaje.trim())
      return mensaje;
    if (error.status === 0)
      return 'No hay conexión con el servidor.';
  }
  return 'No se pudo completar la operación.';
}
