import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import { useAuth } from '../stores/auth'
import { useCartStore } from '../stores/cart'
import CartBootstrap from './CartBootstrap'

const originalLoadFromServer = useCartStore.getState().loadFromServer
const loadFromServer = vi.fn()

beforeEach(() => {
  localStorage.clear()
  useAuth.getState().logout()
  useCartStore.setState({ items: [], loadFromServer })
  vi.clearAllMocks()
})

afterEach(() => {
  cleanup()
  useAuth.getState().logout()
  useCartStore.setState({ items: [], loadFromServer: originalLoadFromServer })
})

describe('CartBootstrap', () => {
  it('does not load a server cart for a signed-out user', () => {
    render(<CartBootstrap />)

    expect(loadFromServer).not.toHaveBeenCalled()
    expect(screen.queryByRole('alert')).not.toBeInTheDocument()
  })

  it('surfaces cart-loading failures to the user', async () => {
    loadFromServer.mockRejectedValue(new Error('Cart service unavailable'))
    useAuth.getState().setUser({ token: 'session-token' })
    render(<CartBootstrap />)

    expect(await screen.findByRole('alert')).toHaveTextContent(
      'No se pudo cargar el carrito guardado: Cart service unavailable',
    )
    expect(loadFromServer).toHaveBeenCalledOnce()
  })
})
