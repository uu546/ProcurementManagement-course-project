/** Входная модель обновления подразделения. */
export interface UpdateDepartmentInput {
  /** Id подразделения. */
  departmentId: number;

  /** Название подразделения. */
  name: string;
}
