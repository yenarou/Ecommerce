import { afterEach, describe, expect, it, vi } from 'vitest'
import { useAuth } from '../../stores/auth'
import { GRAPHQL_URL } from '../lib/config'
import { gql } from './client'

const response = (body, status = 200) => ({
  ok: status >= 200 && status < 300,
  status,
  json: vi.fn().mockResolvedValue(body),
})

describe('admin GraphQL client', () => {
  afterEach(() => {
    useAuth.getState().logout()
    vi.unstubAllGlobals()
  })

  it('includes the session token and posts query variables', async () => {
    useAuth.getState().setUser({ token: 'admin-token' })
    const fetchMock = vi.fn().mockResolvedValue(response({ data: { products: [] } }))
    vi.stubGlobal('fetch', fetchMock)

    await expect(gql('query Products { products }', { page: 1 }))
      .resolves.toEqual({ products: [] })
    expect(fetchMock).toHaveBeenCalledWith(GRAPHQL_URL, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: 'Bearer admin-token',
      },
      body: JSON.stringify({ query: 'query Products { products }', variables: { page: 1 } }),
    })
  })

  it('includes backend exception details in GraphQL errors', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(response({
      errors: [{
        message: 'Mutation failed',
        extensions: { exception: { message: 'Stock cannot be negative' } },
      }],
    })))

    await expect(gql('mutation { adjustStock }'))
      .rejects.toThrow('Mutation failed: Stock cannot be negative')
  })

  it('reports HTTP status when the response is not JSON and rejects non-success status', async () => {
    vi.stubGlobal('fetch', vi.fn()
      .mockResolvedValueOnce({ status: 502, json: vi.fn().mockRejectedValue(new Error('bad json')) })
      .mockResolvedValueOnce(response({ message: 'Service unavailable' }, 503)))

    await expect(gql('query { products }')).rejects.toThrow('HTTP 502')
    await expect(gql('query { products }')).rejects.toThrow('Service unavailable')
  })
})
