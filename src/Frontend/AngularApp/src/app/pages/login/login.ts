import { Component, inject, input, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../../core/auth';
import { mensajeError } from '../../core/errores';
import { Campo } from '../../shared/campo';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, Campo],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class LoginPage {
  readonly volver = input<string>();
  readonly sesion = input<string>();

  private readonly auth = inject(Auth);
  private readonly router = inject(Router);
  protected readonly enviando = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = inject(NonNullableFormBuilder).group({
    correo: ['', [Validators.required, Validators.email]],
    contrasena: ['', Validators.required],
  });

  protected entrar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.enviando.set(true);
    this.error.set(null);
    const { correo, contrasena } = this.form.getRawValue();

    this.auth.iniciar(correo, contrasena).subscribe({
      next: () => this.router.navigateByUrl(this.volver() ?? '/inicio'),
      error: (error) => {
        this.error.set(mensajeError(error));
        this.enviando.set(false);
      },
    });
  }
}
