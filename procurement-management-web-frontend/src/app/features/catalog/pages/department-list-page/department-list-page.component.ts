import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ApiError } from '../../../../core/api/api-error';
import { AuthService } from '../../../../core/auth/auth.service';
import { DepartmentFormComponent } from '../../components/department-form/department-form.component';
import { DepartmentTableComponent } from '../../components/department-table/department-table.component';
import { DepartmentFormValue } from '../../models/department-form-value';
import { DepartmentOutput } from '../../models/department-output';
import { DepartmentService } from '../../services/department.service';
import { timer } from 'rxjs';

/** Страница справочника подразделений: список и CRUD менеджера. */
@Component({
  imports: [DepartmentTableComponent, DepartmentFormComponent],
  selector: 'app-department-list-page',
  styleUrl: './department-list-page.component.scss',
  templateUrl: './department-list-page.component.html',
})
export class DepartmentListPageComponent {
  /** Сервис справочника подразделений. */
  private readonly departmentService = inject(DepartmentService);

  /** Сервис аутентификации. */
  private readonly auth = inject(AuthService);

  /** Список подразделений как сигнал компонента. */
  protected readonly departments = toSignal(this.departmentService.departments$, { initialValue: [] });

  /** Признак загрузки как сигнал компонента. */
  protected readonly loading = toSignal(this.departmentService.loading$, { initialValue: false });

  /** Ошибка загрузки как сигнал компонента. */
  protected readonly error = toSignal(this.departmentService.error$, { initialValue: null });

  /** Сессия пользователя как сигнал компонента. */
  private readonly session = toSignal(this.auth.session$, { initialValue: this.auth.getSession() });

  /** Признак роли менеджера. */
  protected readonly canManage = computed(() => this.session()?.roles.includes('DepartmentManager') ?? false);

  /** Признак открытой формы. */
  protected readonly formOpen = signal(false);

  /** Редактируемое подразделение или null. */
  protected readonly editing = signal<DepartmentOutput | null>(null);

  /** Признак выполнения мутации. */
  protected readonly saving = signal(false);

  /** Текст ошибки мутации или null. */
  protected readonly formError = signal<string | null>(null);

  /** Текст ошибки операции со списком или null. */
  protected readonly actionError = signal<string | null>(null);

  constructor() {
    this.departmentService.loadDepartments();
  }

  /** Обработчик открытия формы создания. */
  protected onOpenCreate(): void {
    this.editing.set(null);
    this.formError.set(null);
    this.actionError.set(null);
    this.formOpen.set(true);
  }

  /**
   * Обработчик открытия формы редактирования.
   * @param department Выходная модель подразделения.
   */
  protected onOpenEdit(department: DepartmentOutput): void {
    this.editing.set(department);
    this.formError.set(null);
    this.actionError.set(null);
    this.formOpen.set(true);
  }

  /** Обработчик закрытия формы. */
  protected onCloseForm(): void {
    this.formOpen.set(false);
    this.editing.set(null);
    this.formError.set(null);
  }

  /**
   * Обработчик отправки формы подразделения.
   * @param value Значения формы подразделения.
   */
  protected onSubmit(value: DepartmentFormValue): void {
    const editing = this.editing();
    this.saving.set(true);
    this.formError.set(null);

    const request$ = editing
      ? this.departmentService.updateDepartment({ departmentId: editing.id, name: value.name })
      : this.departmentService.createDepartment(value);

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.onCloseForm();
      },
      error: (err: ApiError) => {
        this.formError.set(err.message);
        this.saving.set(false);
      },
    });
  }

  /**
   * Обработчик удаления подразделения.
   * @param department Выходная модель подразделения.
   */
  protected onDelete(department: DepartmentOutput): void {
    if (!confirm(`Удалить отдел «${department.name}»?`)) {
      return;
    }

    this.actionError.set(null);
this.formOpen.set(false);

    this.departmentService.deleteDepartment(department.id).subscribe({
      error: (err: ApiError) => this.actionError.set(err.message),
    });
  }
}
