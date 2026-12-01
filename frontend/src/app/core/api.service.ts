import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import {
  AuthResponse,
  Comentario,
  ComunicadoDetalle,
  ComunicadoListItem,
  MensajeContacto,
  Paged,
  Perfil
} from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);

  registro(body: { nombre: string; correo: string; password: string }) {
    return this.http.post<AuthResponse>('/api/auth/registro', body);
  }

  login(body: { correo: string; password: string }) {
    return this.http.post<AuthResponse>('/api/auth/login', body);
  }

  yo() {
    return this.http.get<Perfil>('/api/auth/yo');
  }

  actualizarPerfil(body: { nombre: string; passwordActual?: string; passwordNueva?: string }) {
    return this.http.put<AuthResponse>('/api/perfil', body);
  }

  recientes() {
    return this.http.get<ComunicadoListItem[]>('/api/comunicados/recientes');
  }

  comunicados(q: string, categoria: string, page: number) {
    let params = new HttpParams().set('page', page);
    if (q)
      params = params.set('q', q);
    if (categoria)
      params = params.set('categoria', categoria);
    return this.http.get<Paged<ComunicadoListItem>>('/api/comunicados', { params });
  }

  detalle(id: number) {
    return this.http.get<ComunicadoDetalle>(`/api/comunicados/${id}`);
  }

  crearComunicado(body: { titulo: string; contenido: string; categoria: string }) {
    return this.http.post<ComunicadoDetalle>('/api/comunicados', body);
  }

  editarComunicado(id: number, body: { titulo: string; contenido: string; categoria: string }) {
    return this.http.put<ComunicadoDetalle>(`/api/comunicados/${id}`, body);
  }

  eliminarComunicado(id: number) {
    return this.http.delete(`/api/comunicados/${id}`);
  }

  comentar(id: number, texto: string) {
    return this.http.post<Comentario>(`/api/comunicados/${id}/comentarios`, { texto });
  }

  contacto(body: { nombre: string; correo: string; asunto: string; mensaje: string }) {
    return this.http.post<MensajeContacto>('/api/contacto', body);
  }

  mensajes() {
    return this.http.get<MensajeContacto[]>('/api/contacto');
  }
}
