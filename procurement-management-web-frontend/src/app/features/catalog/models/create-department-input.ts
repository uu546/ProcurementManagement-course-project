/** Входная модель создания подразделения. */
export interface CreateDepartmentInput {
  /** Код подразделения (неизменяемый после создания). */
  code: string;

  /** Название подразделения. */
  name: string;
}
