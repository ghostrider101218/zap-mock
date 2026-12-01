export interface AuthResponse {
  token: string;
  nombre: string;
  correo: string;
  rol: string;
}

export interface Perfil {
  id: number;
  nombre: string;
  correo: string;
  rol: string;
  fechaRegistro: string;
}

export interface ComunicadoListItem {
  id: number;
  titulo: string;
  categoria: string;
  fechaPublicacion: string;
  autorNombre: string;
  extracto: string;
}

export interface Paged<T> {
  items: T[];
  page: number;
  pageSize: number;
  total: number;
}

export interface Comentario {
  id: number;
  texto: string;
  fecha: string;
  autorNombre: string;
}

export interface ComunicadoDetalle {
  id: number;
  titulo: string;
  contenido: string;
  categoria: string;
  fechaPublicacion: string;
  autorNombre: string;
  comentarios: Comentario[];
}

export interface MensajeContacto {
  id: number;
  nombre: string;
  correo: string;
  asunto: string;
  mensaje: string;
  fecha: string;
}

export const CATEGORIAS = ['Institucional', 'Seguridad', 'Capacitación'] as const;
