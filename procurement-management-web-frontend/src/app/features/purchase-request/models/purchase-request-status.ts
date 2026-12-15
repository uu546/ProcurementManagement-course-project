/** Статус согласования заявки (строкой, как возвращает API). */
export type PurchaseRequestStatus = 'PendingApproval' | 'Approved' | 'Rejected';

/** Отображаемые названия статусов согласования заявки. */
export const PURCHASE_REQUEST_STATUS_LABELS: Record<PurchaseRequestStatus, string> = {
  PendingApproval: 'Ожидает согласования',
  Approved: 'Согласована',
  Rejected: 'Отклонена',
};
