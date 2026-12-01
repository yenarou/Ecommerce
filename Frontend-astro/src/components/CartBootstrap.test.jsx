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

  it('keeps the locally saved cart and does not show server-load failures in the page chrome', async () => {
    const product = { id: 'product-1', name: 'Figura', price: 20, stock: 5 }
    useCartStore.getState().addItem(product, 2, '', false)
    loadFromServer.mockRejectedValue(new Error('Cart service unavailable'))
    useAuth.getState().setUser({ token: 'session-token' })
    vi.spyOn(console, 'error').mockImplementation(() => {})
    render(<CartBootstrap />)

    await vi.waitFor(() => expect(loadFromServer).toHaveBeenCalledOnce())
    expect(screen.queryByRole('alert')).not.toBeInTheDocument()
    expect(screen.queryByText(/No se pudo cargar el carrito guardado/)).not.toBeInTheDocument()
    expect(useCartStore.getState().items).toHaveLength(1)
    expect(loadFromServer).toHaveBeenCalledOnce()
  })
})
