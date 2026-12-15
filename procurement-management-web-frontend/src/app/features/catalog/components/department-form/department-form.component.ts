import { Component, computed, effect, input, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { DepartmentFormValue } from '../../models/department-form-value';
import { DepartmentOutput } from '../../models/department-output';

/** Форма подразделения: создание и редактирование. */
@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-department-form',
  styleUrl: './department-form.component.scss',
  templateUrl: './department-form.component.html',
})
export class DepartmentFormComponent {
  /** Редактируемое подразделение или null при создании. */
  readonly department = input<DepartmentOutput | null>(null);

  /** Признак выполнения запроса. */
  readonly loading = input(false);

  /** Текст ошибки сервера или null. */
  readonly error = input<string | null>(null);

  /** Событие отправки валидных значений формы. */
  readonly submitted = output<DepartmentFormValue>();

  /** Событие закрытия формы. */
  readonly closed = output<void>();

  /** Признак режима редактирования. */
  protected readonly isEdit = computed(() => this.department() !== null);

  /** Группа контролов формы подразделения. */
  readonly form = new FormGroup({
    code: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/^[A-Z0-9_-]{2,20}$/)],
    }),
    name: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] }),
  });

  constructor() {
    effect(() => {
      const department = this.department();

      if (department) {
        this.form.patchValue({ code: department.code, name: department.name });
        this.form.controls.code.disable();
      } else {
        this.form.reset({ code: '', name: '' });
        this.form.controls.code.enable();
      }
    });
  }

  /** Обработчик отправки формы. */
  protected onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    this.submitted.emit({ code: value.code.trim().toUpperCase(), name: value.name.trim() });
  }

  /** Обработчик закрытия формы. */
  protected onClose(): void {
    this.closed.emit();
  }
}
