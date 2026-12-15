/** Входная модель отклонения заявки. */
export interface RejectPurchaseRequestInput {
  /** Комментарий менеджера (обязателен, 1–500 символов). */
  comment: string;
}
