import { Component, input, output } from '@angular/core';
import { DepartmentOutput } from '../../models/department-output';

/** Таблица подразделений с действиями менеджера. */
@Component({
  imports: [],
  selector: 'app-department-table',
  styleUrl: './department-table.component.scss',
  templateUrl: './department-table.component.html',
})
export class DepartmentTableComponent {
  /** Список подразделений. */
  readonly departments = input.required<DepartmentOutput[]>();

  /** Признак доступности действий менеджера. */
  readonly canManage = input(false);

  /** Событие запроса редактирования подразделения. */
  readonly edit = output<DepartmentOutput>();

  /** Событие запроса удаления подразделения. */
  readonly remove = output<DepartmentOutput>();

  /**
   * Обработчик запроса редактирования.
   * @param department Выходная модель подразделения.
   */
  protected onEdit(department: DepartmentOutput): void {
    this.edit.emit(department);
  }

  /**
   * Обработчик запроса удаления.
   * @param department Выходная модель подразделения.
   */
  protected onRemove(department: DepartmentOutput): void {
    this.remove.emit(department);
  }
}
