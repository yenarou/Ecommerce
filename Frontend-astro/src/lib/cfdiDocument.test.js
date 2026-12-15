import { describe, expect, it } from 'vitest'
import { buildCfdiPdf } from './cfdiDocument'

const result = {
  orderId: 'd8ba2b0f-3bb5-4b9b-aa43-5afef5e31044',
  folio: 'SIM-D8BA2B0F3BB5',
  uuid: '3f2504e0-4f89-41d3-9a0c-0305e82c3301',
  issuedAt: '2026-12-15T17:56:44Z',
  subtotal: 100,
  taxAmount: 16,
  total: 116,
}

const order = {
  currency: 'MXN',
  items: [
    {
      quantity: 1,
      product: { name: 'Producto tejido', price: 116 },
      customization: { description: 'Azul', isWrap: true, additionalPrice: 0 },
    },
  ],
}

const form = {
  legalName: 'Cliente de prueba',
  rfc: 'XAXX010101000',
  taxRegime: '616',
  postalCode: '44100',
  cfdiUse: 'G03',
  paymentForm: '03',
}

describe('buildCfdiPdf', () => {
  it('builds a PDF representation of the simulated CFDI', () => {
    const doc = buildCfdiPdf(result, { order, form, locale: 'es' })
    const output = doc.output('arraybuffer')

    expect(output.byteLength).toBeGreaterThan(1000)
    expect(new TextDecoder('latin1').decode(new Uint8Array(output)).startsWith('%PDF')).toBe(true)
  })
})
