import { Component, computed, input, output } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { RejectFormValue } from '../../models/reject-form-value';

/**
 * Валидатор запрещает комментарий из одних пробелов.
 * @param control Контрол комментария.
 * @returns Ошибка required или null.
 */
function notBlankValidator(control: AbstractControl): ValidationErrors | null {
  return typeof control.value === 'string' && control.value.trim().length > 0 ? null : { required: true };
}

/** Форма ввода обязательного комментария для отклонения заявки. */
@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-reject-form',
  styleUrl: './reject-form.component.scss',
  templateUrl: './reject-form.component.html',
})
export class RejectFormComponent {
  /** Id заявки, которую отклоняют. */
  readonly purchaseRequestId = input.required<number>();

  /** Признак отправки решения. */
  readonly loading = input(false);

  /** Ошибка отправки решения. */
  readonly error = input<string | null>(null);

  /** Событие отправки валидного комментария. */
  readonly submitted = output<RejectFormValue>();

  /** Событие отмены отклонения заявки. */
  readonly cancelled = output<void>();

  /** Форма с обязательным комментарием длиной до 500 символов. */
  readonly form = new FormGroup({
    comment: new FormControl('', {
      nonNullable: true,
      validators: [notBlankValidator, Validators.maxLength(500)],
    }),
  });

  /** Источник изменения комментария для вычисления его длины. */
  private readonly _formValue$ = toSignal(this.form.controls.comment.valueChanges, { initialValue: '' });

  /** Длина комментария без пробелов по краям. */
  protected readonly commentLength = computed(() => this._formValue$().trim().length);

  /** Метод проверяет форму и отправляет комментарий родительскому компоненту. */
  protected onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitted.emit({ comment: this.form.getRawValue().comment.trim() });
  }

  /** Метод сообщает родительскому компоненту об отмене формы. */
  protected onCancel(): void {
    this.cancelled.emit();
  }
}
