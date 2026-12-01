import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { mensajeDe } from '../../core/errors';
import { CATEGORIAS } from '../../core/models';

@Component({
  selector: 'app-admin-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './admin-form.html'
})
export class AdminForm {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly categorias = CATEGORIAS;
  protected readonly error = signal('');
  protected readonly id = signal<number | null>(null);

  protected readonly form = new FormGroup({
    titulo: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(3), Validators.maxLength(200)]
    }),
    categoria: new FormControl<string>(CATEGORIAS[0], {
      nonNullable: true,
      validators: [Validators.required]
    }),
    contenido: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(10000)]
    })
  });

  constructor() {
    this.route.paramMap.pipe(takeUntilDestroyed()).subscribe((params) => {
      const raw = params.get('id');
      if (!raw) {
        this.id.set(null);
        return;
      }
      const id = Number(raw);
      this.id.set(id);
      this.api.detalle(id).subscribe({
        next: (comunicado) => this.form.patchValue({
          titulo: comunicado.titulo,
          categoria: comunicado.categoria,
          contenido: comunicado.contenido
        }),
        error: (error) => this.error.set(mensajeDe(error))
      });
    });
  }

  protected guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const body = this.form.getRawValue();
    const id = this.id();
    this.error.set('');
    const request = id
      ? this.api.editarComunicado(id, body)
      : this.api.crearComunicado(body);

    request.subscribe({
      next: () => void this.router.navigateByUrl('/admin'),
      error: (error) => this.error.set(mensajeDe(error))
    });
  }
}
