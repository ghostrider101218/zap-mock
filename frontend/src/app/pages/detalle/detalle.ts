import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { mensajeDe } from '../../core/errors';
import { ComunicadoDetalle } from '../../core/models';

@Component({
  selector: 'app-detalle',
  imports: [DatePipe, ReactiveFormsModule, RouterLink],
  templateUrl: './detalle.html'
})
export class Detalle {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  protected readonly auth = inject(AuthService);

  protected readonly comunicado = signal<ComunicadoDetalle | null>(null);
  protected readonly error = signal('');
  protected readonly comentarioError = signal('');

  protected readonly form = new FormGroup({
    texto: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(1000)]
    })
  });

  constructor() {
    this.route.paramMap.pipe(takeUntilDestroyed()).subscribe((params) => {
      const id = Number(params.get('id'));
      this.cargar(id);
    });
  }

  protected publicar(): void {
    const actual = this.comunicado();
    if (!actual || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.comentarioError.set('');
    this.api.comentar(actual.id, this.form.controls.texto.value.trim()).subscribe({
      next: (comentario) => {
        this.comunicado.set({
          ...actual,
          comentarios: [...actual.comentarios, comentario]
        });
        this.form.reset();
      },
      error: (error) => this.comentarioError.set(mensajeDe(error))
    });
  }

  private cargar(id: number): void {
    if (!Number.isInteger(id) || id < 1) {
      this.error.set('Comunicado no encontrado.');
      this.comunicado.set(null);
      return;
    }

    this.error.set('');
    this.api.detalle(id).subscribe({
      next: (comunicado) => this.comunicado.set(comunicado),
      error: (error) => {
        this.comunicado.set(null);
        this.error.set(mensajeDe(error));
      }
    });
  }
}
