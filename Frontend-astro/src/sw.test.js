import { beforeEach, describe, expect, it, vi } from 'vitest'
import { IDBFactory } from 'fake-indexeddb'

const DB_NAME = 'hiloyalma-outbox'
const handlers = new Map()
const cachePut = vi.fn()
const cacheOpen = vi.fn()
const cacheMatch = vi.fn()

class FakeNotification {
  static permission = 'denied'
}

function openDatabase() {
  return new Promise((resolve, reject) => {
    const request = indexedDB.open(DB_NAME, 1)
    request.onupgradeneeded = () => {
      request.result.createObjectStore('cola', { keyPath: 'id' })
    }
    request.onerror = () => reject(request.error)
    request.onsuccess = () => resolve(request.result)
  })
}

async function seedPendingCart() {
  const db = await openDatabase()
  await new Promise((resolve, reject) => {
    const transaction = db.transaction('cola', 'readwrite')
    transaction.objectStore('cola').put({
      id: 'carrito',
      url: 'https://api.example/graphql',
      token: 'session-token',
      body: JSON.stringify({ query: 'mutation UpdateCart { updateCart }' }),
    })
    transaction.oncomplete = resolve
    transaction.onerror = () => reject(transaction.error)
  })
}

async function readEntry(id) {
  const db = await openDatabase()
  return new Promise((resolve, reject) => {
    const request = db.transaction('cola').objectStore('cola').get(id)
    request.onsuccess = () => resolve(request.result)
    request.onerror = () => reject(request.error)
  })
}

async function dispatchSync(tag = 'cola-pendientes') {
  let pending
  handlers.get('sync')({
    tag,
    waitUntil(promise) {
      pending = promise
    },
  })
  return pending
}

async function dispatchFetch(request) {
  let responsePromise
  const pending = []
  handlers.get('fetch')({
    request,
    respondWith(promise) {
      responsePromise = promise
    },
    waitUntil(promise) {
      pending.push(promise)
    },
  })
  const response = await responsePromise
  await Promise.all(pending)
  return response
}

describe('service worker background sync', () => {
  beforeEach(async () => {
    vi.resetModules()
    handlers.clear()
    cachePut.mockReset()
    cacheOpen.mockReset().mockResolvedValue({ put: cachePut })
    cacheMatch.mockReset()
    FakeNotification.permission = 'denied'
    vi.stubGlobal('indexedDB', new IDBFactory())
    vi.stubGlobal('Notification', FakeNotification)
    vi.stubGlobal('caches', {
      open: cacheOpen,
      match: cacheMatch,
      keys: vi.fn().mockResolvedValue([]),
      delete: vi.fn(),
    })
    vi.stubGlobal('self', {
      __WB_MANIFEST: [],
      registration: {
        scope: 'https://shop.example/',
        showNotification: vi.fn(),
      },
      addEventListener: (type, callback) => handlers.set(type, callback),
      skipWaiting: vi.fn(),
      clients: { claim: vi.fn() },
    })
    await import('./sw.js')
  })

  it('caches the cart page while keeping checkout out of the page cache', async () => {
    const response = { ok: true, redirected: false, clone: vi.fn(() => 'cached-page') }
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(response))

    await dispatchFetch({
      method: 'GET',
      mode: 'navigate',
      url: 'https://shop.example/en/carrito',
    })
    await dispatchFetch({
      method: 'GET',
      mode: 'navigate',
      url: 'https://shop.example/en/checkout',
    })

    expect(cacheOpen).toHaveBeenCalledTimes(1)
    expect(cacheOpen).toHaveBeenCalledWith('pages-v1')
    expect(cachePut).toHaveBeenCalledOnce()
    expect(cachePut).toHaveBeenCalledWith(
      expect.objectContaining({ url: 'https://shop.example/en/carrito' }),
      'cached-page',
    )
  })

  it('serves the cached cart offline but falls back for checkout', async () => {
    const cachedCart = { source: 'cached-cart' }
    const offlinePage = { source: 'offline-page' }
    cacheMatch.mockImplementation(async (request) =>
      request === '/offline.html' ? offlinePage : cachedCart,
    )
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('offline')))

    const cartResponse = await dispatchFetch({
      method: 'GET',
      mode: 'navigate',
      url: 'https://shop.example/carrito',
    })
    const checkoutResponse = await dispatchFetch({
      method: 'GET',
      mode: 'navigate',
      url: 'https://shop.example/checkout',
    })

    expect(cartResponse).toBe(cachedCart)
    expect(checkoutResponse).toBe(offlinePage)
    expect(cacheMatch).toHaveBeenCalledWith(expect.objectContaining({
      url: 'https://shop.example/carrito',
    }))
    expect(cacheMatch).toHaveBeenCalledWith('/offline.html')
  })

  it('sends the queued GraphQL request and removes it after a successful response', async () => {
    await seedPendingCart()
    const fetchMock = vi.fn().mockResolvedValue({
      status: 200,
      json: vi.fn().mockResolvedValue({ data: { updateCart: true } }),
    })
    vi.stubGlobal('fetch', fetchMock)

    await dispatchSync()

    expect(fetchMock).toHaveBeenCalledWith('https://api.example/graphql', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: 'Bearer session-token',
      },
      body: JSON.stringify({ query: 'mutation UpdateCart { updateCart }' }),
    })
    expect(await readEntry('carrito')).toBeUndefined()
    expect(await readEntry('diagnostico')).toMatchObject({
      texto: '4. registro borrado, permiso notificaciones: denied',
    })
  })

  it('retains the queued request and rejects background sync on server failures', async () => {
    await seedPendingCart()
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue({
      status: 503,
      json: vi.fn().mockResolvedValue({}),
    }))

    await expect(dispatchSync()).rejects.toThrow('Servidor no disponible, reintentar')
    expect(await readEntry('carrito')).toMatchObject({ token: 'session-token' })
    expect((await readEntry('diagnostico')).texto).toContain('ERROR: Servidor no disponible')
  })

  it('deletes a processed GraphQL error response without notifying the user', async () => {
    await seedPendingCart()
    const fetchMock = vi.fn().mockResolvedValue({
      status: 200,
      json: vi.fn().mockResolvedValue({ errors: [{ message: 'Invalid cart' }] }),
    })
    vi.stubGlobal('fetch', fetchMock)

    await dispatchSync()

    expect(await readEntry('carrito')).toBeUndefined()
    expect(self.registration.showNotification).not.toHaveBeenCalled()
  })

  it('notifies only after a successful response when notification permission is granted', async () => {
    await seedPendingCart()
    FakeNotification.permission = 'granted'
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue({
      status: 200,
      json: vi.fn().mockResolvedValue({ data: { updateCart: true } }),
    }))

    await dispatchSync()

    expect(self.registration.showNotification).toHaveBeenCalledWith('Hilo y Alma', expect.objectContaining({
      body: 'Tu carrito se sincronizó con el servidor.',
      data: { url: '/carrito' },
    }))
  })

  it('ignores background sync events for unrelated tags', async () => {
    const fetchMock = vi.fn()
    vi.stubGlobal('fetch', fetchMock)

    await dispatchSync('different-tag')

    expect(fetchMock).not.toHaveBeenCalled()
  })
})
