const RFC_PATTERN = /^[A-Z&Ñ]{3,4}([0-9]{6})[A-Z0-9]{3}$/
const DICTIONARY = '0123456789ABCDEFGHIJKLMN&OPQRSTUVWXYZ Ñ'
const GENERIC_RFCS = new Set(['XAXX010101000', 'XEXX010101000'])

function hasValidDate(date) {
  const year = 2000 + Number(date.slice(0, 2))
  const month = Number(date.slice(2, 4))
  const day = Number(date.slice(4, 6))
  if (month < 1 || month > 12 || day < 1) return false
  return day <= new Date(year, month, 0).getDate()
}

function hasValidVerificationDigit(rfc) {
  let body = rfc.slice(0, -1)
  // Legal entities (12 characters) are padded with a space before calculating.
  if (rfc.length === 12) body = ` ${body}`

  let sum = 0
  for (let i = 0; i < body.length; i++) {
    const value = DICTIONARY.indexOf(body[i])
    if (value < 0) return false
    sum += value * (13 - i)
  }

  const expected = 11 - (sum % 11)
  const checkDigit = expected === 11 ? '0' : expected === 10 ? 'A' : String(expected)
  return rfc[rfc.length - 1] === checkDigit
}

export function isValidRfc(value) {
  if (typeof value !== 'string') return false

  const rfc = value.trim().toUpperCase()
  const match = rfc.match(RFC_PATTERN)
  if (!match) return false
  if (GENERIC_RFCS.has(rfc)) return true

  return hasValidDate(match[1]) && hasValidVerificationDigit(rfc)
}
