import { afterEach, beforeEach, describe, expect, it } from 'vitest'
import { cleanup, render, screen, waitFor } from '@testing-library/react'
import { useCartStore } from '../stores/cart'
import PagoResultado from './PagoResultado'

const cartItem = {
  id: 'item-1',
  product_id: 'p-1',
  quantity: 1,
  product: { id: 'p-1', name: 'Figura', price: 20, stock: 1 },
}

beforeEach(() => {
  localStorage.clear()
  useCartStore.setState({ items: [cartItem] })
  window.history.replaceState(null, '', '/')
})

afterEach(() => {
  cleanup()
  window.history.replaceState(null, '', '/')
})

describe('PagoResultado', () => {
  it('confirms a successful payment and clears the cart', async () => {
    render(<PagoResultado estado="exito" />)

    expect(screen.getByRole('heading', { name: '¡Pago recibido!' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Volver al inicio' })).toHaveAttribute('href', '/')
    await waitFor(() => {
      expect(useCartStore.getState().items).toHaveLength(0)
    })
  })

  it('shows pending transfer details and only links to secure payment instructions', () => {
    window.history.replaceState(
      null,
      '',
      '/pago/pendiente?ref=123456789012345678&ticket=https%3A%2F%2Fpay.example%2Fticket',
    )
    render(<PagoResultado estado="pendiente" />)

    expect(screen.getByRole('heading', { name: 'Pago pendiente' })).toBeInTheDocument()
    expect(screen.getByText('CLABE para tu transferencia:')).toBeInTheDocument()
    expect(screen.getByText('123456789012345678')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Ver instrucciones de pago' })).toHaveAttribute(
      'href',
      'https://pay.example/ticket',
    )
    expect(useCartStore.getState().items).toHaveLength(0)
  })

  it('does not expose an unsafe ticket URL and explains payment errors', () => {
    window.history.replaceState(
      null,
      '',
      '/pago/error?motivo=security_code&ticket=javascript%3Aalert(1)',
    )
    render(<PagoResultado estado="error" />)

    expect(screen.getByRole('heading', { name: 'No se pudo completar el pago' })).toBeInTheDocument()
    expect(screen.getByText('El código de seguridad es incorrecto.')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Volver al carrito' })).toHaveAttribute('href', '/carrito')
    expect(screen.queryByRole('link', { name: 'Ver instrucciones de pago' })).not.toBeInTheDocument()
    expect(useCartStore.getState().items).toHaveLength(1)
  })
})
