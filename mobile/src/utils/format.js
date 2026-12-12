// File: mobile/src/utils/format.js
// Owner: Mehreen

// 7500 -> "Rs 7,500.00"
export function formatMoney(value) {
  return 'Rs ' + Number(value).toLocaleString('en-PK', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  });
}

// "2026-12-12T10:30:00Z" -> "12 Dec 2026" (shown in the phone's own time zone)
export function formatDate(isoText) {
  const date = new Date(isoText);
  const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
  return `${date.getDate()} ${months[date.getMonth()]} ${date.getFullYear()}`;
}
