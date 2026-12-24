import { Validators } from '@angular/forms';

export const textoObligatorio = (maximo: number) => [
  Validators.required,
  Validators.pattern(/\S/),
  Validators.maxLength(maximo),
];
