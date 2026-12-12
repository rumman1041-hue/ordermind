// File: mobile/src/utils/phone.js
// Owner: Mehreen
// Same rules as the server's PhoneNumber.cs, so the phone can show an error
// before sending anything. The server still checks again.

// "+92 300 1234567" -> "03001234567". Returns null if it is not a Pakistani mobile number.
export function normalizePhone(input) {
  if (!input || input.trim() === '') return null;

  let digits = input.replace(/\D/g, ''); // keep digits only

  if (digits.startsWith('0092')) digits = digits.substring(4);
  else if (digits.startsWith('92') && digits.length === 12) digits = digits.substring(2);

  if (digits.length === 10 && digits[0] === '3') digits = '0' + digits;

  return digits.length === 11 && digits.startsWith('03') ? digits : null;
}

// "03001234567" -> "0300 1234567" (easier to read)
export function formatPhone(phone) {
  if (!phone || phone.length !== 11) return phone ?? '';
  return `${phone.substring(0, 4)} ${phone.substring(4)}`;
}

// "03001234567" -> "923001234567" (WhatsApp links need the country code, no 0)
export function toInternational(phone) {
  return '92' + phone.substring(1);
}
