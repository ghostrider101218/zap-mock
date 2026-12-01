import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { mensajeDe } from '../../core/errors';
import { MensajeContacto } from '../../core/models';

@Component({
  selector: 'app-admin-mensajes',
  imports: [DatePipe, RouterLink],
  templateUrl: './admin-mensajes.html'
})
export class AdminMensajes {
  private readonly api = inject(ApiService);

  protected readonly mensajes = signal<MensajeContacto[]>([]);
  protected readonly error = signal('');

  constructor() {
    this.api.mensajes().subscribe({
      next: (mensajes) => this.mensajes.set(mensajes),
      error: (error) => this.error.set(mensajeDe(error))
    });
  }
}
