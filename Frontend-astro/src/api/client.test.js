import { afterEach, describe, expect, it, vi } from 'vitest'
import { API_URL, gql } from './client'

const response = (body) => ({
  json: vi.fn().mockResolvedValue(body),
})

describe('GraphQL client', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('posts the query, variables, and caller headers, then returns data', async () => {
    const fetchMock = vi.fn().mockResolvedValue(response({ data: { products: [] } }))
    vi.stubGlobal('fetch', fetchMock)
    const query = 'query Products { products { id } }'

    await expect(gql(query, { page: 2 }, { Authorization: 'Bearer test-token' }))
      .resolves.toEqual({ products: [] })

    expect(fetchMock).toHaveBeenCalledWith(API_URL, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: 'Bearer test-token',
      },
      body: JSON.stringify({ query, variables: { page: 2 } }),
    })
  })

  it('rejects GraphQL error responses with the server message', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(
      response({ errors: [{ message: 'No autorizado' }], data: null }),
    ))

    await expect(gql('query Private { privateData }')).rejects.toThrow('No autorizado')
  })

  it('propagates transport and invalid JSON errors', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('Network unavailable')))
    await expect(gql('query { products }')).rejects.toThrow('Network unavailable')

    vi.stubGlobal('fetch', vi.fn().mockResolvedValue({
      json: vi.fn().mockRejectedValue(new SyntaxError('Invalid JSON')),
    }))
    await expect(gql('query { products }')).rejects.toThrow('Invalid JSON')
  })
})
