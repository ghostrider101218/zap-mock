import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { mensajeDe } from '../../core/errors';

@Component({
  selector: 'app-perfil',
  imports: [ReactiveFormsModule],
  templateUrl: './perfil.html'
})
export class Perfil {
  private readonly api = inject(ApiService);
  private readonly auth = inject(AuthService);

  protected readonly error = signal('');
  protected readonly ok = signal('');
  protected readonly correo = signal('');

  protected readonly form = new FormGroup({
    nombre: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(2), Validators.maxLength(100)]
    }),
    passwordActual: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(100)] }),
    passwordNueva: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(100)] })
  });

  constructor() {
    this.api.yo().subscribe({
      next: (perfil) => {
        this.correo.set(perfil.correo);
        this.form.controls.nombre.setValue(perfil.nombre);
      },
      error: (error) => this.error.set(mensajeDe(error))
    });
  }

  protected guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { nombre, passwordActual, passwordNueva } = this.form.getRawValue();
    if (passwordNueva && passwordNueva.length < 8) {
      this.error.set('La contraseña debe tener al menos 8 caracteres.');
      return;
    }
    if (passwordNueva && !passwordActual) {
      this.error.set('Escriba la contraseña actual para cambiarla.');
      return;
    }

    this.error.set('');
    this.ok.set('');
    this.api.actualizarPerfil({
      nombre: nombre.trim(),
      passwordActual: passwordActual || undefined,
      passwordNueva: passwordNueva || undefined
    }).subscribe({
      next: (session) => {
        this.auth.setSession(session);
        this.form.controls.passwordActual.setValue('');
        this.form.controls.passwordNueva.setValue('');
        this.ok.set('Perfil actualizado.');
      },
      error: (error) => this.error.set(mensajeDe(error))
    });
  }
}
