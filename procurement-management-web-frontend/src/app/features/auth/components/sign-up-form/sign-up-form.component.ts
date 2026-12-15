import { Component, input, output } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { DepartmentLookup } from '../../../../core/auth/department-lookup';
import { SignUpFormValue } from '../../models/sign-up-form-value';

/**
 * Валидатор совпадения пароля и подтверждения.
 * @param group Группа контролов формы регистрации.
 * @returns Ошибка passwordsMismatch или null.
 */
function passwordsMatchValidator(group: AbstractControl): ValidationErrors | null {
  const password = group.get('password')?.value as string | undefined;
  const passwordConfirm = group.get('passwordConfirm')?.value as string | undefined;

  if (!password || !passwordConfirm) {
    return null;
  }

  return password === passwordConfirm ? null : { passwordsMismatch: true };
}

/** Форма регистрации сотрудника: ФИО, email, пароль с подтверждением и отдел. */
@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-sign-up-form',
  styleUrl: './sign-up-form.component.scss',
  templateUrl: './sign-up-form.component.html',
})
export class SignUpFormComponent {
  /** Справочник подразделений. */
  readonly departments = input<DepartmentLookup[]>([]);

  /** Признак выполнения запроса. */
  readonly loading = input(false);

  /** Текст ошибки сервера или null. */
  readonly error = input<string | null>(null);

  /** Событие отправки валидных значений формы. */
  readonly submitted = output<SignUpFormValue>();

  /** Группа контролов формы регистрации. */
  readonly form = new FormGroup(
    {
      email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
      password: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.minLength(1)],
      }),
      passwordConfirm: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
      firstName: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(100)],
      }),
      lastName: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(100)],
      }),
      departmentId: new FormControl<number | null>(null, { validators: [Validators.required] }),
    },
    { validators: passwordsMatchValidator },
  );

  /** Обработчик отправки формы. */
  protected onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    this.submitted.emit({
      email: value.email,
      password: value.password,
      passwordConfirm: value.passwordConfirm,
      firstName: value.firstName,
      lastName: value.lastName,
      departmentId: value.departmentId as number,
    });
  }
}
