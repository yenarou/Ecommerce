import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'

vi.mock('./client', () => ({
  gql: vi.fn(),
  getGraphQLWebSocketUrl: vi.fn(),
}))

import { getGraphQLWebSocketUrl, gql } from './client'
import { fetchCategoryBySlug, fetchProducts, subscribeToStockUpdates } from './catalog'

const sockets = []

class FakeWebSocket {
  static OPEN = 1
  static CONNECTING = 0

  constructor(url, protocol) {
    this.url = url
    this.protocol = protocol
    this.readyState = FakeWebSocket.CONNECTING
    this.listeners = new Map()
    this.sent = []
    sockets.push(this)
  }

  addEventListener(type, callback) {
    const listeners = this.listeners.get(type) ?? []
    listeners.push(callback)
    this.listeners.set(type, listeners)
  }

  send(value) {
    this.sent.push(JSON.parse(value))
  }

  close() {
    this.readyState = 3
    this.closed = true
  }

  emit(type, event = {}) {
    for (const listener of this.listeners.get(type) ?? []) listener(event)
  }
}

function acknowledge(socket) {
  socket.readyState = FakeWebSocket.OPEN
  socket.emit('open')
  socket.emit('message', { data: JSON.stringify({ type: 'connection_ack' }) })
}

beforeEach(() => {
  sockets.length = 0
  vi.clearAllMocks()
  getGraphQLWebSocketUrl.mockReturnValue('wss://shop.example/graphql')
  vi.stubGlobal('WebSocket', FakeWebSocket)
})

afterEach(() => {
  vi.useRealTimers()
  vi.unstubAllGlobals()
})

describe('catalog API', () => {
  it('uses default pagination and normalizes product fields', async () => {
    gql.mockResolvedValue({
      products: {
        total: 1,
        totalPages: 1,
        page: 1,
        pageSize: 12,
        items: [{
          id: 'p-1',
          categoryId: 'c-1',
          name: 'Figura',
          price: 100,
          stock: 2,
          categoryName: 'Figuras',
        }],
      },
    })

    const result = await fetchProducts()

    expect(gql).toHaveBeenCalledWith(expect.any(String), {
      page: 1,
      pageSize: 12,
      categorySlug: undefined,
      search: undefined,
      minPrice: undefined,
      maxPrice: undefined,
    })
    expect(result.items[0]).toMatchObject({
      id: 'p-1',
      currency: 'MXN',
      images: [],
      category: { name: 'Figuras' },
    })
  })

  it('loads all product pages for a category and excludes products from other categories', async () => {
    gql
      .mockResolvedValueOnce({
        category: { id: 'c-1', slug: 'figuras', name: 'Figuras', description: '' },
      })
      .mockResolvedValueOnce({
        products: {
          totalPages: 2,
          items: [{ id: 'p-1', categoryId: 'c-1', name: 'A', stock: 1 }],
        },
      })
      .mockResolvedValueOnce({
        products: {
          totalPages: 2,
          items: [{ id: 'p-2', categoryId: 'c-2', name: 'B', stock: 1 }],
        },
      })

    const result = await fetchCategoryBySlug('figuras')

    expect(result.products.map(({ id }) => id)).toEqual(['p-1'])
    expect(gql).toHaveBeenCalledTimes(3)
    expect(gql.mock.calls[1][1]).toMatchObject({ page: 1, pageSize: 50 })
    expect(gql.mock.calls[2][1]).toMatchObject({ page: 2, pageSize: 50 })
  })

  it('does not request products when the category does not exist', async () => {
    gql.mockResolvedValue({ category: null })

    await expect(fetchCategoryBySlug('missing')).resolves.toBeNull()
    expect(gql).toHaveBeenCalledTimes(1)
  })

  it('initializes a stock subscription and forwards valid updates and ping responses', () => {
    const onStockUpdated = vi.fn()
    const onError = vi.fn()
    const dispose = subscribeToStockUpdates('p-1', onStockUpdated, onError)
    const socket = sockets[0]

    expect(socket.url).toBe('wss://shop.example/graphql')
    expect(socket.protocol).toBe('graphql-transport-ws')
    acknowledge(socket)
    expect(socket.sent[0]).toEqual({ type: 'connection_init' })
    expect(socket.sent[1]).toMatchObject({
      id: 'product-stock',
      type: 'subscribe',
      payload: { variables: { productId: 'p-1' } },
    })

    socket.emit('message', { data: JSON.stringify({
      type: 'next',
      id: 'product-stock',
      payload: { data: { stockUpdated: { productId: 'p-1', stock: 7 } } },
    }) })
    socket.emit('message', { data: JSON.stringify({ type: 'ping', payload: { nonce: 1 } }) })

    expect(onStockUpdated).toHaveBeenCalledWith({ productId: 'p-1', stock: 7 })
    expect(socket.sent.at(-1)).toEqual({ type: 'pong', payload: { nonce: 1 } })
    expect(onError).not.toHaveBeenCalled()
    dispose()
  })

  it('reports malformed messages and subscription errors without emitting invalid stock', () => {
    const onStockUpdated = vi.fn()
    const onError = vi.fn()
    subscribeToStockUpdates('p-1', onStockUpdated, onError)
    const socket = sockets[0]
    acknowledge(socket)

    socket.emit('message', { data: '{' })
    socket.emit('message', { data: JSON.stringify({
      type: 'next',
      id: 'product-stock',
      payload: { errors: [{ message: 'Subscription failed' }] },
    }) })
    socket.emit('message', { data: JSON.stringify({
      type: 'error',
      id: 'product-stock',
      payload: [{ message: 'Connection rejected' }],
    }) })

    expect(onStockUpdated).not.toHaveBeenCalled()
    expect(onError).toHaveBeenCalledTimes(3)
    expect(onError.mock.calls.map(([error]) => error.message)).toEqual([
      'El servidor envió un mensaje de suscripción inválido.',
      'Subscription failed',
      'Connection rejected',
    ])
  })

  it('reconnects after an unexpected close and cancels pending reconnects on disposal', async () => {
    vi.useFakeTimers()
    const onError = vi.fn()
    const dispose = subscribeToStockUpdates('p-1', vi.fn(), onError)

    sockets[0].emit('close', { code: 1006 })
    expect(onError).toHaveBeenCalledWith(expect.objectContaining({
      message: 'La conexión de inventario se cerró inesperadamente (1006).',
    }))
    await vi.advanceTimersByTimeAsync(1000)
    expect(sockets).toHaveLength(2)

    dispose()
    sockets[1].emit('close', { code: 1006 })
    await vi.advanceTimersByTimeAsync(5000)
    expect(sockets).toHaveLength(2)
    expect(onError).toHaveBeenCalledTimes(1)
  })

  it('sends completion and closes an open socket when disposed', () => {
    const onError = vi.fn()
    const dispose = subscribeToStockUpdates('p-1', vi.fn(), onError)
    const socket = sockets[0]
    acknowledge(socket)

    dispose()
    socket.emit('error')

    expect(socket.sent.at(-1)).toEqual({ id: 'product-stock', type: 'complete' })
    expect(socket.closed).toBe(true)
    expect(onError).not.toHaveBeenCalled()
  })
})
