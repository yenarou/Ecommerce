import { afterEach, beforeEach, describe, expect, it } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { useAuth } from '../stores/auth'
import { useCartStore } from '../stores/cart'
import AddToCartForm from './AddToCartForm'
import CartCount from './CartCount'

const product = {
  id: 'p-1',
  name: 'Figura',
  price: 20,
  currency: 'MXN',
  stock: 3,
}

beforeEach(() => {
  localStorage.clear()
  useAuth.getState().logout()
  useCartStore.setState({ items: [] })
})

afterEach(cleanup)

function renderProductForm() {
  return render(
    <>
      <div id="product-stock" data-stock="3" />
      <AddToCartForm product={product} />
      <CartCount />
    </>,
  )
}

describe('AddToCartForm', () => {
  it('adds the selected quantity and product options to the cart', async () => {
    const user = userEvent.setup()
    renderProductForm()

    await user.type(screen.getByLabelText('Personalización'), 'Azul')
    await user.click(screen.getByLabelText('Envolver para regalo'))
    await user.click(screen.getByRole('button', { name: 'Aumentar cantidad' }))
    await user.click(screen.getByRole('button', { name: 'Aumentar cantidad' }))

    const quantity = screen.getByRole('spinbutton', { name: 'Cantidad' })
    expect(quantity).toHaveValue(3)
    expect(screen.getByRole('button', { name: 'Aumentar cantidad' })).toBeDisabled()

    await user.click(screen.getByRole('button', { name: /Agregar al carrito/ }))

    expect(screen.getByText('Se agregó al carrito.')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Ir al carrito' })).toHaveAttribute('href', '/carrito')
    expect(screen.getByText('3', { selector: 'span' })).toBeInTheDocument()
    expect(useCartStore.getState().items[0]).toMatchObject({
      product_id: product.id,
      quantity: 3,
      customization_text: 'Azul',
      wrap: true,
    })
  })

  it('disables adding when all available stock is already in the cart', () => {
    useCartStore.setState({
      items: [{
        id: 'existing',
        product_id: product.id,
        quantity: product.stock,
        customization_text: '',
        wrap: false,
        product,
      }],
    })
    renderProductForm()

    expect(screen.getByRole('button', { name: /Agregar al carrito/ })).toBeDisabled()
    expect(screen.getByText('3', { selector: 'span' })).toBeInTheDocument()
  })
})
