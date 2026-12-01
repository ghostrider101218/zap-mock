import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { mensajeDe } from '../../core/errors';
import { ComunicadoListItem } from '../../core/models';

@Component({
  selector: 'app-home',
  imports: [RouterLink, DatePipe],
  templateUrl: './home.html'
})
export class Home {
  private readonly api = inject(ApiService);

  protected readonly avisos = signal<ComunicadoListItem[]>([]);
  protected readonly error = signal('');
  protected readonly cargando = signal(true);

  constructor() {
    this.api.recientes().subscribe({
      next: (avisos) => {
        this.avisos.set(avisos);
        this.cargando.set(false);
      },
      error: (error) => {
        this.error.set(mensajeDe(error));
        this.cargando.set(false);
      }
    });
  }
}
