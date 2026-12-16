import { Component, input, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { SignInFormValue } from '../../models/sign-in-form-value';

/** Форма входа: email и пароль. */
@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-sign-in-form',
  styleUrl: './sign-in-form.component.scss',
  templateUrl: './sign-in-form.component.html',
})
export class SignInFormComponent {
  /** Признак выполнения запроса. */
  readonly loading = input(false);

  /** Текст ошибки сервера или null. */
  readonly error = input<string | null>(null);

  /** Событие отправки валидных значений формы. */
  readonly submitted = output<SignInFormValue>();

  /** Группа контролов формы входа. */
  readonly form = new FormGroup({
    email: new FormControl('employee.it@demo.local', {
      nonNullable: true,
      validators: [Validators.required, Validators.email],
    }),
    password: new FormControl('demo', { nonNullable: true, validators: [Validators.required] }),
  });

  /** Обработчик отправки формы. */
  protected onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitted.emit(this.form.getRawValue());
  }
}
