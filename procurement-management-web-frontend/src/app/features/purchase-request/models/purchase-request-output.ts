import { PurchaseRequestItemOutput } from './purchase-request-item-output';
import { PurchaseRequestStatus } from './purchase-request-status';

/** Выходная модель заявки на закупку. */
export interface PurchaseRequestOutput {
  /** Id заявки (он же отображаемый номер). */
  id: number;

  /** Id отдела создателя. */
  creatorDepartmentId: number;

  /** Наименование отдела создателя. Null, если связь не загружена. */
  departmentName: string | null;

  /** Id пользователя-создателя. */
  createdBy: number;

  /** ФИО создателя заявки. */
  creatorFullName: string;

  /** Статус согласования (строкой). */
  status: PurchaseRequestStatus;

  /** Дата и время создания (UTC). */
  createdAt: string;

  /** Id менеджера, принявшего решение. */
  decidedBy: number | null;

  /** Дата и время решения (UTC). */
  decidedAt: string | null;

  /**
   * ФИО менеджера, принявшего решение.
   */
  decidedFullName: string | null;

  /** Комментарий менеджера при отклонении. */
  decisionComment: string | null;

  /** Позиции заявки. */
  items: PurchaseRequestItemOutput[];

  /** Итоговая сумма заявки. */
  totalAmount: number;
}
