import { afterEach, beforeEach, describe, expect, it } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { useAuth } from '../stores/auth'
import { useCartStore } from '../stores/cart'
import Cart from './Cart'

const product = {
  id: 'p-1',
  name: 'Figura',
  price: 20,
  currency: 'MXN',
  stock: 2,
  images: [{ url: '/figura.webp' }],
}

const item = {
  id: 'item-1',
  product_id: product.id,
  quantity: 1,
  customization_text: '',
  wrap: false,
  product,
}

beforeEach(() => {
  localStorage.clear()
  useAuth.getState().logout()
  useCartStore.setState({ items: [] })
})

afterEach(cleanup)

describe('Cart', () => {
  it('shows the empty state and a link back to collections', () => {
    render(<Cart />)

    expect(screen.getByText('Todavía no agregas ninguna pieza.')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Ver colecciones' })).toHaveAttribute('href', '/')
  })

  it('updates quantity and totals, respects stock, and removes an item', async () => {
    const user = userEvent.setup()
    useCartStore.setState({ items: [item] })
    render(<Cart />)

    const quantity = screen.getByRole('spinbutton')
    const increase = screen.getByRole('button', { name: 'Aumentar cantidad' })
    expect(quantity).toHaveValue(1)
    expect(screen.getByText('$20.00')).toBeInTheDocument()

    await user.click(increase)
    expect(quantity).toHaveValue(2)
    expect(increase).toBeDisabled()
    expect(screen.getByText('$40.00')).toBeInTheDocument()
    expect(screen.getByText('$40.00 MXN')).toBeInTheDocument()

    await user.click(screen.getByRole('button', { name: 'Disminuir cantidad' }))
    expect(quantity).toHaveValue(1)

    await user.click(screen.getByRole('button', { name: 'Quitar' }))
    expect(screen.getByText('Todavía no agregas ninguna pieza.')).toBeInTheDocument()
  })
})
