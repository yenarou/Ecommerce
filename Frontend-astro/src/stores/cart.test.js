import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, renderHook } from '@testing-library/react'

vi.mock('../api/cart', () => ({
  getActiveCart: vi.fn(),
  updateCart: vi.fn(),
}))

vi.mock('../lib/outbox', () => ({
  encolarCarrito: vi.fn(),
}))

import { useAuth } from './auth'
import { useCart, useCartStore } from './cart'
import { getActiveCart, updateCart } from '../api/cart'
import { encolarCarrito } from '../lib/outbox'

const product = { id: 'product-1', name: 'Figura', price: 20, stock: 5 }

afterEach(cleanup)

describe('useCartStore', () => {
  beforeEach(() => {
    vi.clearAllMocks()
    localStorage.clear()
    useCartStore.setState({ items: [], loadError: null })
    useAuth.getState().logout()
    updateCart.mockResolvedValue(undefined)
  })

  it('combines identical variants and caps additions at available stock', () => {
    const { addItem } = useCartStore.getState()

    addItem(product, 2, '  azul  ', false)
    addItem(product, 2, 'azul', false)
    addItem(product, 2, 'azul', true)
    addItem(product, 1, 'azul', false)

    const items = useCartStore.getState().items
    expect(items).toHaveLength(2)
    expect(items.map(({ quantity }) => quantity)).toEqual([4, 1])
    expect(items.map(({ wrap }) => wrap)).toEqual([false, true])
  })

  it('limits quantity by stock reserved in other variants and removes zero quantities', () => {
    const { addItem, updateQuantity } = useCartStore.getState()
    addItem(product, 2, '', false)
    addItem(product, 2, '', true)
    const [first, second] = useCartStore.getState().items

    updateQuantity(first.id, 10)
    expect(useCartStore.getState().items.find(({ id }) => id === first.id).quantity).toBe(3)

    updateQuantity(second.id, 0)
    expect(useCartStore.getState().items.map(({ id }) => id)).toEqual([first.id])
  })

  it('ignores quantity updates for unknown item IDs and updates stock for matching products', () => {
    const { addItem, updateProductStock, updateQuantity } = useCartStore.getState()
    addItem(product, 2, '', false)
    const [item] = useCartStore.getState().items

    updateQuantity('missing', 4)
    updateProductStock(product.id, 3)

    expect(useCartStore.getState().items).toEqual([
      { ...item, product: { ...product, stock: 3 } },
    ])
  })

  it('persists cart items but does not persist transient loading errors', () => {
    useCartStore.getState().addItem(product, 1, '', false)
    useCartStore.setState({ loadError: 'temporary failure' })

    const persisted = JSON.parse(localStorage.getItem('cart')).state
    expect(persisted.items).toHaveLength(1)
    expect(persisted).not.toHaveProperty('loadError')
  })

  it('calculates subtotal and item count from current quantities', () => {
    useCartStore.getState().addItem(product, 2, '', false)
    useCartStore.getState().addItem({ ...product, id: 'product-2', price: 12 }, 1, '', false)

    const { result } = renderHook(() => useCart())
    expect(result.current.totals).toEqual({ subtotal: 52, itemCount: 3 })
  })

  it('loads the server cart, keeps the greater local quantity, and syncs local changes', async () => {
    useAuth.getState().setUser({ token: 'session-token' })
    useCartStore.getState().addItem(product, 3, 'azul', false)
    getActiveCart.mockResolvedValue({
      activeCart: {
        id: 'server-cart',
        items: [{
          id: 'server-item',
          quantity: 1,
          product: {
            ...product,
            categoryId: 'category-1',
            categoryName: 'Figuras',
          },
          customization: { description: ' azul ', isWrap: false },
        }],
      },
    })

    await useCartStore.getState().loadFromServer()

    expect(useCartStore.getState().items).toHaveLength(1)
    expect(useCartStore.getState().items[0]).toMatchObject({
      id: 'server-item',
      cart_id: 'server-cart',
      product_id: product.id,
      customization_text: ' azul ',
      quantity: 3,
      product: { category: { id: 'category-1', name: 'Figuras' } },
    })
    expect(updateCart).toHaveBeenCalledWith(useCartStore.getState().items)
    expect(useCartStore.getState().loadError).toBeNull()
  })

  it('coalesces concurrent cart loads for the same token', async () => {
    useAuth.getState().setUser({ token: 'session-token' })
    let resolveRequest
    getActiveCart.mockImplementation(() => new Promise((resolve) => {
      resolveRequest = resolve
    }))

    const first = useCartStore.getState().loadFromServer()
    const second = useCartStore.getState().loadFromServer()
    expect(getActiveCart).toHaveBeenCalledTimes(1)

    resolveRequest({ activeCart: { id: 'server-cart', items: [] } })
    await Promise.all([first, second])
    expect(useCartStore.getState().items).toEqual([])
  })

  it('ignores cart responses that belong to a previous authenticated session', async () => {
    useAuth.getState().setUser({ token: 'old-token' })
    let resolveRequest
    getActiveCart.mockImplementation(() => new Promise((resolve) => {
      resolveRequest = resolve
    }))
    const loading = useCartStore.getState().loadFromServer()
    useAuth.getState().setUser({ token: 'new-token' })
    resolveRequest({
      activeCart: {
        id: 'old-cart',
        items: [{
          id: 'old-item',
          quantity: 1,
          product,
          customization: null,
        }],
      },
    })

    await loading

    expect(useCartStore.getState().items).toEqual([])
    expect(updateCart).not.toHaveBeenCalled()
  })

  it('records and rethrows server load failures, but skips requests without a token', async () => {
    await useCartStore.getState().loadFromServer()
    expect(getActiveCart).not.toHaveBeenCalled()

    useAuth.getState().setUser({ token: 'session-token' })
    getActiveCart.mockRejectedValue(new Error('Server unavailable'))

    await expect(useCartStore.getState().loadFromServer()).rejects.toThrow('Server unavailable')
    expect(useCartStore.getState().loadError).toBe('Server unavailable')
  })

  it('syncs authenticated carts and queues network failures for background sync', async () => {
    useAuth.getState().setUser({ token: 'session-token' })
    useCartStore.getState().addItem(product, 2, 'azul', true)
    updateCart.mockRejectedValue(new TypeError('Network unavailable'))
    encolarCarrito.mockResolvedValue(true)
    vi.spyOn(console, 'log').mockImplementation(() => {})

    await useCartStore.getState().sync()

    expect(updateCart).toHaveBeenCalledWith(useCartStore.getState().items)
    expect(encolarCarrito).toHaveBeenCalledWith({
      url: expect.any(String),
      token: 'session-token',
      items: useCartStore.getState().items,
    })
  })

  it('does not queue non-network sync errors and does nothing when unauthenticated', async () => {
    await useCartStore.getState().sync()
    expect(updateCart).not.toHaveBeenCalled()

    useAuth.getState().setUser({ token: 'session-token' })
    updateCart.mockRejectedValue(new Error('Invalid cart'))
    vi.spyOn(console, 'error').mockImplementation(() => {})

    await useCartStore.getState().sync()

    expect(encolarCarrito).not.toHaveBeenCalled()
    expect(console.error).toHaveBeenCalledWith('Error al sincronizar carrito:', expect.any(Error))
  })
})
