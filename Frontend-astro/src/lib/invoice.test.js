import { describe, expect, it } from 'vitest'
import { buildOrderInvoiceHtml } from './invoice'

const order = {
  id: '11111111-2222-3333-4444-555555555555',
  createdAt: '2026-05-01T12:00:00Z',
  status: { value: 'Confirmed' },
  total: 730,
  currency: 'MXN',
  address: {
    street: 'Calle <Principal> 10',
    city: 'Guadalajara',
    state: 'Jalisco',
    zipCode: '44100',
    country: 'México',
  },
  items: [
    {
      quantity: 1,
      product: { name: 'Amigurumi "Luna"', price: 500 },
      customization: { description: 'Listón rosa', isWrap: true, additionalPrice: 50 },
    },
    {
      quantity: 2,
      product: { name: 'Llavero sol', price: 90 },
      customization: null,
    },
  ],
}

const money = (amount, locale = 'es-MX', currency = 'MXN') =>
  new Intl.NumberFormat(locale, {
    style: 'currency',
    currency,
    minimumFractionDigits: 2,
  }).format(amount)

describe('invoice builder', () => {
  it('renders the order, customization charges and total', () => {
    const html = buildOrderInvoiceHtml(order, {
      locale: 'es',
      customerName: 'Ana <Pérez>',
      customerEmail: 'ana@example.com',
    })

    expect(html).toContain('Amigurumi &quot;Luna&quot;')
    expect(html).toContain('Listón rosa')
    expect(html).toContain('Envolver para regalo')
    expect(html).toContain('Cargo adicional')
    expect(html).toContain(money(550))
    expect(html).toContain(money(730))
    expect(html).toContain('HYA-11111111')
    expect(html).toContain('Ana &lt;Pérez&gt;')
    expect(html).toContain('Calle &lt;Principal&gt; 10')
    expect(html).toContain('Confirmada')
  })

  it('falls back to the sum of the lines and the item currency', () => {
    const html = buildOrderInvoiceHtml({
      ...order,
      total: undefined,
      currency: undefined,
    })

    expect(html).toContain(money(730))
    expect(html).toContain('lang="es"')
  })

  it('uses English labels when requested', () => {
    const html = buildOrderInvoiceHtml(order, { locale: 'en' })

    expect(html).toContain('Simplified invoice')
    expect(html).toContain('Delivery address')
    expect(html).toContain('Confirmed')
    expect(html).toContain('lang="en"')
  })
})
