import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/admin', () => ({
  createProduct: vi.fn(),
  deleteProduct: vi.fn(),
  getAdminProducts: vi.fn(),
  setProductPublication: vi.fn(),
  updateProduct: vi.fn(),
  updateProductPrice: vi.fn(),
  updateProductStock: vi.fn(),
  getCategories: vi.fn(),
  uploadProductImage: vi.fn(),
  updateProductImage: vi.fn(),
}))

import {
  createProduct,
  deleteProduct,
  getAdminProducts,
  getCategories,
  updateProduct,
} from '../api/admin'
import Products from './Products'

const product = {
  id: 'p-1',
  name: 'Flor del Sol',
  description: 'Figura tejida',
  categoryId: 'c-1',
  categoryName: 'Figuras',
  price: 20,
  currency: 'MXN',
  stock: 2,
}

beforeEach(() => {
  vi.clearAllMocks()
  getAdminProducts.mockResolvedValue([
    product,
    { id: 'p-2', name: 'Shy-Guy', categoryName: 'Figuras', price: 50, stock: 1 },
  ])
  getCategories.mockResolvedValue([{ id: 'c-1', name: 'Figuras' }])
})

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

async function fillProductForm(user, { name, description, price, stock }) {
  const [, nameInput, descriptionInput] = screen.getAllByRole('textbox')
  const [priceInput, stockInput] = screen.getAllByRole('spinbutton')

  await user.clear(nameInput)
  await user.type(nameInput, name)
  await user.clear(descriptionInput)
  await user.type(descriptionInput, description)
  await user.clear(priceInput)
  await user.type(priceInput, String(price))
  await user.clear(stockInput)
  await user.type(stockInput, String(stock))
}

describe('admin products', () => {
  it('filters product names without regard to case and shows an empty result message', async () => {
    const user = userEvent.setup()
    render(<Products />)
    expect(await screen.findByText('Flor del Sol')).toBeInTheDocument()
    expect(screen.getByText('Shy-Guy')).toBeInTheDocument()

    const search = screen.getByRole('textbox')
    await user.type(search, 'SHY')

    expect(screen.getByText('Shy-Guy')).toBeInTheDocument()
    expect(screen.queryByText('Flor del Sol')).not.toBeInTheDocument()

    await user.clear(search)
    await user.type(search, 'not found')
    expect(await screen.findByText('No hay productos.')).toBeInTheDocument()
  })

  it('creates a product with the entered details and refreshes the list', async () => {
    const user = userEvent.setup()
    const createdProduct = { ...product, name: 'Llavero nuevo', price: 24.5, stock: 8 }
    getAdminProducts.mockResolvedValueOnce([]).mockResolvedValue([createdProduct])
    render(<Products />)
    await screen.findByText('No hay productos.')
    await user.click(screen.getByRole('button', { name: '+ Nuevo producto' }))
    await screen.findByRole('option', { name: 'Figuras' })
    await fillProductForm(user, {
      name: 'Llavero nuevo',
      description: 'Tejido a mano',
      price: 24.5,
      stock: 8,
    })
    await user.click(screen.getByRole('button', { name: 'Guardar' }))

    expect(createProduct).toHaveBeenCalledWith({
      name: 'Llavero nuevo',
      description: 'Tejido a mano',
      price: 24.5,
      currency: 'MXN',
      stock: 8,
      categoryId: 'c-1',
      imageUrls: [],
    })
    expect(await screen.findByText('Llavero nuevo')).toBeInTheDocument()
  })

  it('saves edited product details and reloads the updated product', async () => {
    const user = userEvent.setup()
    const updatedProduct = { ...product, name: 'Flor renovada', price: 25, stock: 4 }
    getAdminProducts.mockResolvedValueOnce([product]).mockResolvedValue([updatedProduct])
    render(<Products />)
    await screen.findByText('Flor del Sol')
    await user.click(screen.getByRole('button', { name: 'Editar' }))
    await screen.findByRole('option', { name: 'Figuras' })
    await fillProductForm(user, {
      name: 'Flor renovada',
      description: 'Edición actualizada',
      price: 25,
      stock: 4,
    })
    await user.click(screen.getByRole('button', { name: 'Guardar' }))

    expect(updateProduct).toHaveBeenCalledWith('p-1', {
      name: 'Flor renovada',
      description: 'Edición actualizada',
      price: 25,
      currency: 'MXN',
      stock: 4,
      categoryId: 'c-1',
    })
    expect(await screen.findByText('Flor renovada')).toBeInTheDocument()
  })

  it('deletes a product after confirmation and refreshes the list', async () => {
    const user = userEvent.setup()
    vi.stubGlobal('confirm', vi.fn().mockReturnValue(true))
    getAdminProducts.mockResolvedValueOnce([product]).mockResolvedValue([])
    render(<Products />)
    await screen.findByText('Flor del Sol')

    await user.click(screen.getByRole('button', { name: 'Eliminar' }))

    expect(deleteProduct).toHaveBeenCalledWith('p-1')
    expect(await screen.findByText('No hay productos.')).toBeInTheDocument()
  })
})
