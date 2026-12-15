import { describe, expect, it } from 'vitest'
import { isValidRfc } from './rfc'

describe('isValidRfc', () => {
  it.each([
    'GODE561231GR8',
    'ABC010101AB1',
    'XAXX010101000',
    'XEXX010101000',
    ' gode561231gr8 ',
  ])('accepts valid RFC %s', (rfc) => {
    expect(isValidRfc(rfc)).toBe(true)
  })

  it.each([
    'INVALID',
    'GODE561231GR9',
    'GODE561331GR8',
    'ABC010101AB2',
    'XAXX01010100',
    '',
    null,
  ])('rejects invalid RFC %s', (rfc) => {
    expect(isValidRfc(rfc)).toBe(false)
  })
})
