import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { mensajeDe } from '../../core/errors';

@Component({
  selector: 'app-contacto',
  imports: [ReactiveFormsModule],
  templateUrl: './contacto.html'
})
export class Contacto {
  private readonly api = inject(ApiService);

  protected readonly error = signal('');
  protected readonly enviado = signal(false);

  protected readonly form = new FormGroup({
    nombre: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
    correo: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email, Validators.maxLength(200)] }),
    asunto: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(150)] }),
    mensaje: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(2000)] })
  });

  protected enviar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.error.set('');
    const value = this.form.getRawValue();
    this.api.contacto({
      nombre: value.nombre.trim(),
      correo: value.correo.trim(),
      asunto: value.asunto.trim(),
      mensaje: value.mensaje.trim()
    }).subscribe({
      next: () => {
        this.enviado.set(true);
        this.form.reset();
      },
      error: (error) => this.error.set(mensajeDe(error))
    });
  }
}
