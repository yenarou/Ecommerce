import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/cart', () => ({
  getActiveCart: vi.fn(),
  updateCart: vi.fn(),
}))
vi.mock('../api/orders', () => ({
  createOrder: vi.fn(),
  payOrder: vi.fn(),
}))
vi.mock('../api/auth', () => ({ getMe: vi.fn() }))
vi.mock('../lib/outbox', () => ({ encolarCarrito: vi.fn() }))
vi.mock('@mercadopago/sdk-react', () => ({
  initMercadoPago: vi.fn(),
  CardPayment: ({ initialization, onSubmit }) => (
    <div data-testid="card-payment" data-amount={initialization.amount}>
      <button type="button" onClick={() => void onSubmit({
        token: 'card-token',
        payment_method_id: 'visa',
        installments: 1,
        payer: { identification: { type: 'DNI', number: '12345' } },
      }, { paymentTypeId: 'credit_card' })}>Pagar tarjeta</button>
    </div>
  ),
}))

import { initMercadoPago } from '@mercadopago/sdk-react'
import { updateCart } from '../api/cart'
import { createOrder, payOrder } from '../api/orders'
import Checkout from './Checkout'
import { useAuth } from '../stores/auth'
import { useCartStore } from '../stores/cart'
import { saveAddress } from '../lib/savedAddresses'

const product = {
  id: 'p-1',
  name: 'Figura',
  price: 21.75,
  currency: 'MXN',
  stock: 5,
}

const cartItem = {
  id: 'item-1',
  product_id: product.id,
  quantity: 2,
  customization_text: '',
  wrap: false,
  product,
}

const address = {
  street: '1 Main St',
  city: 'Guadalajara',
  state: 'Jalisco',
  zipCode: '44100',
  country: 'México',
}

beforeEach(() => {
  localStorage.clear()
  useAuth.getState().logout()
  useCartStore.setState({ items: [], loadError: null })
  vi.clearAllMocks()
  vi.stubEnv('PUBLIC_MP_PUBLIC_KEY', 'APP_USR-test-key')
  vi.stubGlobal('alert', vi.fn())
  updateCart.mockResolvedValue(undefined)
  createOrder.mockResolvedValue({ createOrder: { id: 'order-1', total: '43.50' } })
})

afterEach(() => {
  cleanup()
  window.history.replaceState(null, '', '/')
  vi.unstubAllGlobals()
  vi.unstubAllEnvs()
})

function renderCheckout({ user = { id: 'user-1', token: 'token' }, items = [cartItem] } = {}) {
  if (user) useAuth.getState().setUser(user)
  useCartStore.setState({ items, loadError: null })
  return render(<Checkout />)
}

async function fillPayerFields(user) {
  await user.type(screen.getByLabelText('Nombre completo'), 'Ada Lovelace')
  await user.type(screen.getByLabelText('Correo'), 'ada@example.com')
  await user.type(screen.getByLabelText('Teléfono'), '1234567890')
}

async function fillNewAddressForm(user) {
  await fillPayerFields(user)
  const values = [
    ['Dirección', address.street],
    ['Ciudad', address.city],
    ['Estado', address.state],
    ['Código Postal', address.zipCode],
    ['País', address.country],
  ]
  for (const [label, value] of values) {
    const field = screen.getByLabelText(label)
    await user.clear(field)
    await user.type(field, value)
  }
}

describe('Checkout', () => {
  it('shows login and empty-cart states without making order requests', () => {
    const { rerender } = renderCheckout({ user: null })
    expect(screen.getByText('Para confirmar tu pedido necesitas iniciar sesión.')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Iniciar sesión' })).toHaveAttribute('href', '/login')

    useAuth.getState().setUser({ id: 'user-1', token: 'token' })
    useCartStore.setState({ items: [], loadError: null })
    rerender(<Checkout />)

    expect(screen.getByText('Tu carrito está vacío.')).toBeInTheDocument()
    expect(createOrder).not.toHaveBeenCalled()
  })

  it('blocks checkout when the cart quantity exceeds current stock', async () => {
    const user = userEvent.setup()
    renderCheckout({ items: [{ ...cartItem, quantity: 6 }] })
    await fillNewAddressForm(user)
    await user.click(screen.getByRole('button', { name: /Confirmar pedido/ }))

    expect(window.alert).toHaveBeenCalledWith('No hay suficiente stock de "Figura"')
    expect(updateCart).not.toHaveBeenCalled()
    expect(createOrder).not.toHaveBeenCalled()
  })

  it('creates an order from entered address and initializes card payment with the server total', async () => {
    const user = userEvent.setup()
    renderCheckout()
    await fillNewAddressForm(user)
    await user.click(screen.getByRole('button', { name: /Confirmar pedido/ }))

    const payment = await screen.findByTestId('card-payment')
    expect(initMercadoPago).toHaveBeenCalledWith('APP_USR-test-key', { locale: 'es-MX' })
    expect(updateCart).toHaveBeenCalledWith([cartItem])
    expect(createOrder).toHaveBeenCalledWith(address)
    expect(payment).toHaveAttribute('data-amount', '43.5')
    expect(screen.getByText(/43\.50 MXN/)).toBeInTheDocument()
  })

  it('uses the selected saved address and reports order creation failures', async () => {
    const user = userEvent.setup()
    saveAddress('user-1', address)
    renderCheckout()
    await fillPayerFields(user)
    createOrder.mockRejectedValue(new Error('Order rejected'))

    await user.click(screen.getByRole('button', { name: /Confirmar pedido/ }))

    await vi.waitFor(() => {
      expect(window.alert).toHaveBeenCalledWith('Order rejected')
    })
    expect(createOrder).toHaveBeenCalledWith(address)
  })

  it('submits the tokenized card with payer identity details', async () => {
    const user = userEvent.setup()
    renderCheckout()
    await fillNewAddressForm(user)
    payOrder.mockResolvedValue({ payOrder: { paid: true } })
    await user.click(screen.getByRole('button', { name: /Confirmar pedido/ }))
    await screen.findByTestId('card-payment')

    window.history.replaceState(null, '', '/pago/exito')
    await user.click(screen.getByRole('button', { name: 'Pagar tarjeta' }))

    await vi.waitFor(() => {
      expect(payOrder).toHaveBeenCalledWith({
        orderId: 'order-1',
        paymentOption: 'card',
        payer: {
          email: 'ada@example.com',
          firstName: 'Ada',
          lastName: 'Lovelace',
          identificationType: 'DNI',
          identificationNumber: '12345',
        },
        card: {
          token: 'card-token',
          paymentMethodId: 'visa',
          paymentMethodType: 'credit_card',
          installments: 1,
        },
      })
    })
  })

  it('creates a non-card payment using the selected payment method and payer name', async () => {
    const user = userEvent.setup()
    renderCheckout()
    await fillNewAddressForm(user)
    await user.selectOptions(screen.getByLabelText('Método de pago'), 'spei')
    payOrder.mockResolvedValue({
      payOrder: {
        status: 'pending',
        reference: 'ref-1',
        ticketUrl: 'https://pay.example/ticket',
      },
    })
    window.history.replaceState(
      null,
      '',
      '/pago/pendiente?ref=ref-1&ticket=https%3A%2F%2Fpay.example%2Fticket',
    )

    await user.click(screen.getByRole('button', { name: /Confirmar pedido/ }))

    await vi.waitFor(() => {
      expect(payOrder).toHaveBeenCalledWith({
        orderId: 'order-1',
        paymentOption: 'spei',
        payer: {
          email: 'ada@example.com',
          firstName: 'Ada',
          lastName: 'Lovelace',
        },
      })
    })
  })
})
