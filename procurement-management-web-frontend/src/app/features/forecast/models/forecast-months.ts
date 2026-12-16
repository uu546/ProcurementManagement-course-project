
export const MONTH_NAMES:  string[] = [
  'Январь', 'Февраль', 'Март', 'Апрель', 'Май', 'Июнь',
  'Июль', 'Август', 'Сентябрь', 'Октябрь', 'Ноябрь', 'Декабрь',
];

/** Метод получает название месяца по его номеру. */
export function monthName(month: number): string {
  return MONTH_NAMES[month - 1] ?? '';
}
