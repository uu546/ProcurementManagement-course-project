import { Component, input, OnInit, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { SignInFormValue } from '../../models/sign-in-form-value';

/** Форма входа: email и пароль. */
@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-sign-in-form',
  styleUrl: './sign-in-form.component.scss',
  templateUrl: './sign-in-form.component.html',
})
export class SignInFormComponent implements OnInit {
  /** Признак выполнения запроса. */
  readonly loading = input(false);

  /** Текст ошибки сервера или null. */
  readonly error = input<string | null>(null);

  /** Событие отправки валидных значений формы. */
  readonly submitted = output<SignInFormValue>();

  ngOnInit(): void {
    this.form.controls.email.setValue('employee.it@demo.local');
    this.form.controls.password.setValue('demo');
  }

  /** Группа контролов формы входа. */
  readonly form = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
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
