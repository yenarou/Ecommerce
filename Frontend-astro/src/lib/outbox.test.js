import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { IDBFactory } from 'fake-indexeddb'
import { encolarCarrito, pedirVaciado } from './outbox'

const DB_NAME = 'hiloyalma-outbox'

function readQueuedCart() {
  return new Promise((resolve, reject) => {
    const request = indexedDB.open(DB_NAME, 1)
    request.onerror = () => reject(request.error)
    request.onsuccess = () => {
      const read = request.result.transaction('cola').objectStore('cola').get('carrito')
      read.onerror = () => reject(read.error)
      read.onsuccess = () => resolve(read.result)
    }
  })
}

describe('offline cart outbox', () => {
  beforeEach(() => {
    vi.stubGlobal('indexedDB', new IDBFactory())
  })

  afterEach(() => {
    delete navigator.serviceWorker
    vi.unstubAllGlobals()
  })

  it('stores the GraphQL mutation and registers background sync', async () => {
    const register = vi.fn().mockResolvedValue(undefined)
    Object.defineProperty(navigator, 'serviceWorker', {
      configurable: true,
      value: { ready: Promise.resolve({ sync: { register } }) },
    })
    const items = [{
      product_id: 'p-1',
      quantity: 2,
      customization_text: '  blue ',
      wrap: true,
    }]

    await expect(encolarCarrito({
      url: 'https://api.example/graphql',
      token: 'session-token',
      items,
    })).resolves.toBe(true)

    const queued = await readQueuedCart()
    expect(queued).toMatchObject({
      id: 'carrito',
      url: 'https://api.example/graphql',
      token: 'session-token',
    })
    expect(JSON.parse(queued.body).variables.request.items).toEqual([{
      productId: 'p-1',
      quantity: 2,
      customization: { personalizationDescription: 'blue', wrap: true },
    }])
    expect(register).toHaveBeenCalledWith('cola-pendientes')
  })

  it('retains the queued request when Background Sync is unavailable', async () => {
    Object.defineProperty(navigator, 'serviceWorker', {
      configurable: true,
      value: { ready: Promise.resolve({}) },
    })

    await expect(encolarCarrito({
      url: 'https://api.example/graphql',
      token: 'token',
      items: [],
    })).resolves.toBe(false)
    expect(await readQueuedCart()).toMatchObject({ id: 'carrito' })
  })

  it('propagates sync registration errors without discarding the saved request', async () => {
    Object.defineProperty(navigator, 'serviceWorker', {
      configurable: true,
      value: { ready: Promise.resolve({ sync: { register: vi.fn().mockRejectedValue(
        new Error('Permission denied'),
      ) } }) },
    })

    await expect(encolarCarrito({
      url: 'https://api.example/graphql',
      token: 'token',
      items: [],
    })).rejects.toThrow('Permission denied')
    expect(await readQueuedCart()).toMatchObject({ id: 'carrito' })
  })

  it('asks the active service worker to process pending work', async () => {
    const postMessage = vi.fn()
    Object.defineProperty(navigator, 'serviceWorker', {
      configurable: true,
      value: { ready: Promise.resolve({ active: { postMessage } }) },
    })

    await pedirVaciado()

    expect(postMessage).toHaveBeenCalledWith('vaciar-cola')
  })
})
