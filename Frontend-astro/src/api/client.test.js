import { afterEach, describe, expect, it, vi } from 'vitest'
import { API_URL, gql, normalizeImageUrls, resolveImageUrl } from './client'

const response = (body) => ({
  json: vi.fn().mockResolvedValue(body),
})

describe('GraphQL client', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('resolves legacy localhost image URLs against the public API origin', () => {
    expect(resolveImageUrl(
      'http://localhost:14001/images/products/shyguy.png',
      'https://ecommerce-api.up.railway.app/graphql',
    )).toBe('https://ecommerce-api.up.railway.app/images/products/shyguy.png')

    expect(resolveImageUrl(
      'https://cdn.example.com/product.png',
      'https://ecommerce-api.up.railway.app/graphql',
    )).toBe('https://cdn.example.com/product.png')
  })

  it('normalizes image URLs in nested GraphQL results', () => {
    expect(normalizeImageUrls({
      product: {
        images: [{ url: 'http://localhost:14001/images/products/shyguy.png' }],
        externalLink: 'https://example.com/product',
      },
    }, 'https://ecommerce-api.up.railway.app/graphql')).toEqual({
      product: {
        images: [{ url: 'https://ecommerce-api.up.railway.app/images/products/shyguy.png' }],
        externalLink: 'https://example.com/product',
      },
    })
  })

  it('posts the query, variables, and caller headers, then returns data', async () => {
    const fetchMock = vi.fn().mockResolvedValue(response({
      data: { products: [{ images: [{ url: 'http://localhost:14001/images/products/item.png' }] }] },
    }))
    vi.stubGlobal('fetch', fetchMock)
    const query = 'query Products { products { id } }'

    await expect(gql(query, { page: 2 }, { Authorization: 'Bearer test-token' }))
      .resolves.toEqual({
        products: [{ images: [{ url: 'http://localhost:14001/images/products/item.png' }] }],
      })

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
