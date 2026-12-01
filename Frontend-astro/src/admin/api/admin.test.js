import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'

vi.mock('./client', () => ({ gql: vi.fn() }))

import { gql } from './client'
import { useAuth } from '../../stores/auth'
import {
  adjustProductStock,
  createCategory,
  createProduct,
  deleteCategory,
  deleteProduct,
  getAdminOrder,
  getAdminOrders,
  getAdminProducts,
  getCategories,
  getStockMovements,
  setProductPublication,
  updateCategory,
  updateProduct,
  updateProductPrice,
  updateOrderStatus,
  uploadProductImage,
} from './admin'

beforeEach(() => {
  vi.clearAllMocks()
  useAuth.getState().logout()
})

afterEach(() => {
  vi.unstubAllGlobals()
})

describe('admin API', () => {
  it('normalizes missing product lists and returns stock movements with requested filters', async () => {
    gql
      .mockResolvedValueOnce({ adminProducts: null })
      .mockResolvedValueOnce({ adminStockMovements: [{ id: 'm-1' }] })

    await expect(getAdminProducts()).resolves.toEqual([])
    await expect(getStockMovements('p-1', 25)).resolves.toEqual([{ id: 'm-1' }])
    expect(gql.mock.calls[1][1]).toEqual({ productId: 'p-1', take: 25 })
  })

  it('passes stock adjustment arguments to the mutation', async () => {
    gql.mockResolvedValue({ adjustProductStock: { id: 'p-1', stock: 5 } })

    await expect(adjustProductStock('p-1', 3)).resolves.toEqual({ id: 'p-1', stock: 5 })
    expect(gql).toHaveBeenCalledWith(expect.stringContaining('adjustProductStock'), {
      productId: 'p-1',
      quantity: 3,
    })
  })

  it('passes product and publication updates to their mutations', async () => {
    const input = { name: 'Figure', price: 20, stock: 3, categoryId: 'c-1' }
    gql
      .mockResolvedValueOnce({ createProduct: { id: 'p-1' } })
      .mockResolvedValueOnce({ updateProduct: { id: 'p-1' } })
      .mockResolvedValueOnce({ updateProductPrice: { id: 'p-1', price: 30 } })
      .mockResolvedValueOnce({ setProductPublication: { id: 'p-1', isPublished: false } })
      .mockResolvedValueOnce({ deleteProduct: true })

    await expect(createProduct(input)).resolves.toEqual({ id: 'p-1' })
    await updateProduct('p-1', { ...input, stock: 4 })
    await updateProductPrice('p-1', 30, 'MXN')
    await setProductPublication('p-1', false)
    await expect(deleteProduct('p-1')).resolves.toEqual({ deleteProduct: true })

    expect(gql.mock.calls.map(([, variables]) => variables)).toEqual([
      { input },
      { productId: 'p-1', input: { ...input, stock: 4 } },
      { productId: 'p-1', price: 30, currency: 'MXN' },
      { productId: 'p-1', published: false },
      { productId: 'p-1' },
    ])
  })

  it('handles category and order queries and mutations', async () => {
    gql
      .mockResolvedValueOnce({ categories: null })
      .mockResolvedValueOnce({ createCategory: { id: 'c-1' } })
      .mockResolvedValueOnce({ updateCategory: { id: 'c-1' } })
      .mockResolvedValueOnce({ deleteCategory: true })
      .mockResolvedValueOnce({ adminOrders: null })
      .mockResolvedValueOnce({ adminOrder: { id: 'o-1' } })
      .mockResolvedValueOnce({ updateOrderStatus: true })

    await expect(getCategories()).resolves.toEqual([])
    await expect(createCategory({ slug: 'figures', name: 'Figures' }))
      .resolves.toEqual({ id: 'c-1' })
    await updateCategory('c-1', { name: 'Figuras', description: 'Hechas a mano' })
    await expect(deleteCategory('c-1')).resolves.toEqual({ deleteCategory: true })
    await expect(getAdminOrders()).resolves.toEqual([])
    await expect(getAdminOrder('o-1')).resolves.toEqual({ id: 'o-1' })
    await expect(updateOrderStatus('o-1', 'Shipped')).resolves.toBe(true)

    expect(gql.mock.calls[2][1]).toEqual({
      categoryId: 'c-1',
      input: { name: 'Figuras', description: 'Hechas a mano' },
    })
    expect(gql.mock.calls[4][0]).toContain('items { name quantity }')
    expect(gql.mock.calls[5][0]).toContain('items { id name quantity unitPrice customization { description isWrap additionalPrice } }')
    expect(gql.mock.calls[6][1]).toEqual({ orderId: 'o-1', status: 'Shipped' })
  })

  it('uploads multipart GraphQL data with the auth token and propagates upload errors', async () => {
    useAuth.getState().setUser({ token: 'admin-token' })
    const file = new File(['image bytes'], 'product.png', { type: 'image/png' })
    const fetchMock = vi.fn()
      .mockResolvedValueOnce({
        json: vi.fn().mockResolvedValue({ data: { uploadProductImage: '/images/product.png' } }),
      })
      .mockResolvedValueOnce({
        json: vi.fn().mockResolvedValue({ errors: [{ message: 'Upload rejected' }] }),
      })
    vi.stubGlobal('fetch', fetchMock)

    await expect(uploadProductImage(file)).resolves.toBe('/images/product.png')
    const [url, options] = fetchMock.mock.calls[0]
    expect(url).toContain('/graphql')
    expect(options.headers).toMatchObject({
      'GraphQL-preflight': '1',
      Authorization: 'Bearer admin-token',
    })
    expect(options.body.get('operations')).toContain('"file":null')
    expect(options.body.get('map')).toContain('"variables.file"')
    expect(options.body.get('0').name).toBe('product.png')

    await expect(uploadProductImage(file)).rejects.toThrow('Upload rejected')
  })
})
