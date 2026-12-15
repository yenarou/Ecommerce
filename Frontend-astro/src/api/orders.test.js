import { beforeEach, describe, expect, it, vi } from 'vitest'

vi.mock('./client', () => ({ gql: vi.fn() }))
vi.mock('./catalog', () => ({ fetchProductById: vi.fn() }))

import { gql } from './client'
import { fetchProductById } from './catalog'
import { useAuth } from '../stores/auth'
import { createOrder, getOrders, ORDER_HISTORY_PAGE_SIZE, payOrder } from './orders'

beforeEach(() => {
  vi.clearAllMocks()
  useAuth.getState().logout()
})

describe('orders API', () => {
  it('requires a token and enriches order lines while fetching each product once', async () => {
    await expect(getOrders()).rejects.toThrow('Debes iniciar sesión')
    expect(gql).not.toHaveBeenCalled()

    useAuth.getState().setUser({ token: 'session-token' })
    gql.mockResolvedValue({
      orders: [
        { id: 'o-1', items: [{ productId: 'p-1' }, { productId: 'p-2' }] },
        { id: 'o-2', items: [{ productId: 'p-1' }] },
      ],
    })
    fetchProductById.mockImplementation(async (id) => ({ id, name: `Product ${id}` }))

    const orders = await getOrders()

    expect(gql).toHaveBeenCalledWith(
      expect.any(String),
      { skip: 0, take: ORDER_HISTORY_PAGE_SIZE },
      { Authorization: 'Bearer session-token' },
    )
    expect(gql.mock.calls[0][0]).toContain('orders(skip: $skip, take: $take)')
    expect(fetchProductById.mock.calls.map(([id]) => id)).toEqual(['p-1', 'p-2'])
    expect(orders[0].items[0].product).toEqual({ id: 'p-1', name: 'Product p-1' })
    expect(orders[1].items[0].product.id).toBe('p-1')
  })

  it('returns an empty order list without product lookups', async () => {
    gql.mockResolvedValue({ orders: [] })

    await expect(getOrders('token')).resolves.toEqual([])
    expect(fetchProductById).not.toHaveBeenCalled()
  })

  it('maps address fields and conditionally authenticates order creation', async () => {
    const address = {
      street: '1 Main St',
      city: 'Guadalajara',
      state: 'Jalisco',
      zipCode: '44100',
      country: 'México',
      ignored: 'not sent',
    }

    await createOrder(address)
    expect(gql.mock.calls[0][1]).toEqual({
      request: { address: {
        street: address.street,
        city: address.city,
        state: address.state,
        zipCode: address.zipCode,
        country: address.country,
      } },
    })
    expect(gql.mock.calls[0][2]).toEqual({})

    useAuth.getState().setUser({ token: 'session-token' })
    await createOrder(address)
    expect(gql.mock.calls[1][2]).toEqual({ Authorization: 'Bearer session-token' })
  })

  it('sends payment details with a nullable card and the current bearer token', async () => {
    useAuth.getState().setUser({ token: 'session-token' })
    const request = {
      orderId: 'o-1',
      paymentOption: 'spei',
      payer: { email: 'person@example.com' },
    }

    await payOrder(request)

    expect(gql).toHaveBeenCalledWith(
      expect.any(String),
      { request: { ...request, card: null } },
      { Authorization: 'Bearer session-token' },
    )
  })
})
