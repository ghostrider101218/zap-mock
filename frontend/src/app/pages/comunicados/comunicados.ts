import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { mensajeDe } from '../../core/errors';
import { CATEGORIAS, ComunicadoListItem } from '../../core/models';

@Component({
  selector: 'app-comunicados',
  imports: [ReactiveFormsModule, RouterLink, DatePipe],
  templateUrl: './comunicados.html'
})
export class Comunicados {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly categorias = CATEGORIAS;
  protected readonly items = signal<ComunicadoListItem[]>([]);
  protected readonly total = signal(0);
  protected readonly page = signal(1);
  protected readonly pageSize = signal(10);
  protected readonly error = signal('');
  protected readonly cargando = signal(true);

  protected readonly form = new FormGroup({
    q: new FormControl('', { nonNullable: true }),
    categoria: new FormControl('', { nonNullable: true })
  });

  constructor() {
    this.route.queryParamMap.pipe(takeUntilDestroyed()).subscribe((params) => {
      const page = Math.max(1, Number(params.get('page') ?? '1') || 1);
      this.page.set(page);
      this.form.patchValue({
        q: params.get('q') ?? '',
        categoria: params.get('categoria') ?? ''
      }, { emitEvent: false });
      this.cargar(params.get('q') ?? '', params.get('categoria') ?? '', page);
    });
  }

  protected buscar(): void {
    const { q, categoria } = this.form.getRawValue();
    void this.router.navigate(['/comunicados'], {
      queryParams: {
        q: q.trim() || null,
        categoria: categoria || null,
        page: 1
      }
    });
  }

  protected ir(page: number): void {
    const { q, categoria } = this.form.getRawValue();
    void this.router.navigate(['/comunicados'], {
      queryParams: {
        q: q.trim() || null,
        categoria: categoria || null,
        page
      }
    });
  }

  protected get paginas(): number {
    return Math.max(1, Math.ceil(this.total() / this.pageSize()));
  }

  private cargar(q: string, categoria: string, page: number): void {
    this.error.set('');
    this.cargando.set(true);
    this.api.comunicados(q.trim(), categoria, page).subscribe({
      next: (result) => {
        this.items.set(result.items);
        this.total.set(result.total);
        this.pageSize.set(result.pageSize);
        this.cargando.set(false);
      },
      error: (error) => {
        this.error.set(mensajeDe(error));
        this.cargando.set(false);
      }
    });
  }
}
