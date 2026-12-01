import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { mensajeDe } from '../../core/errors';
import { ComunicadoListItem } from '../../core/models';

@Component({
  selector: 'app-admin-lista',
  imports: [DatePipe, RouterLink],
  templateUrl: './admin-lista.html'
})
export class AdminLista {
  private readonly api = inject(ApiService);

  protected readonly items = signal<ComunicadoListItem[]>([]);
  protected readonly error = signal('');

  constructor() {
    this.cargar();
  }

  protected eliminar(item: ComunicadoListItem): void {
    if (!confirm(`¿Eliminar «${item.titulo}»?`))
      return;

    this.api.eliminarComunicado(item.id).subscribe({
      next: () => this.cargar(),
      error: (error) => this.error.set(mensajeDe(error))
    });
  }

  private cargar(): void {
    this.api.comunicados('', '', 1).subscribe({
      next: (result) => {
        this.items.set(result.items);
        if (result.total > result.items.length)
          this.cargarResto(result.total, result.pageSize);
      },
      error: (error) => this.error.set(mensajeDe(error))
    });
  }

  private cargarResto(total: number, pageSize: number): void {
    const pages = Math.ceil(total / pageSize);
    for (let page = 2; page <= pages; page++) {
      this.api.comunicados('', '', page).subscribe({
        next: (result) => this.items.update((items) => [...items, ...result.items]),
        error: (error) => this.error.set(mensajeDe(error))
      });
    }
  }
}
