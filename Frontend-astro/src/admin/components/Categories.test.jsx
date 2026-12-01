import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/admin', () => ({
  createCategory: vi.fn(),
  deleteCategory: vi.fn(),
  getCategories: vi.fn(),
  updateCategory: vi.fn(),
}))

import { createCategory, deleteCategory, getCategories, updateCategory } from '../api/admin'
import Categories from './Categories'

const category = {
  id: 'c-1',
  slug: 'figuras',
  name: 'Figuras',
  description: 'Hechas a mano',
}

beforeEach(() => {
  vi.clearAllMocks()
  getCategories.mockResolvedValue([category])
  createCategory.mockResolvedValue({ id: 'c-2' })
  updateCategory.mockResolvedValue({ id: 'c-1' })
})

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

describe('admin categories', () => {
  it('creates categories from the form and refreshes the list', async () => {
    const user = userEvent.setup()
    getCategories.mockResolvedValueOnce([category]).mockResolvedValue([category, {
      id: 'c-2',
      slug: 'llaveros',
      name: 'Llaveros',
    }])
    render(<Categories />)
    await screen.findByText('Figuras')
    const [slugInput, nameInput, descriptionInput] = screen.getAllByRole('textbox')

    await user.type(slugInput, 'llaveros')
    await user.type(nameInput, 'Llaveros')
    await user.type(descriptionInput, 'Accesorios')
    await user.click(screen.getByRole('button', { name: 'Guardar' }))

    await screen.findByText('Llaveros')
    expect(createCategory).toHaveBeenCalledWith({
      slug: 'llaveros',
      name: 'Llaveros',
      description: 'Accesorios',
    })
  })

  it('updates a category without allowing its slug to change', async () => {
    const user = userEvent.setup()
    render(<Categories />)
    await screen.findByText('Figuras')
    await user.click(screen.getByRole('button', { name: 'Editar' }))
    const [slugInput, nameInput] = screen.getAllByRole('textbox')

    expect(slugInput).toBeDisabled()
    await user.clear(nameInput)
    await user.type(nameInput, 'Figuras tejidas')
    await user.click(screen.getByRole('button', { name: 'Guardar' }))

    await vi.waitFor(() => {
      expect(updateCategory).toHaveBeenCalledWith('c-1', {
        name: 'Figuras tejidas',
        description: 'Hechas a mano',
      })
    })
    expect(getCategories).toHaveBeenCalledTimes(2)
  })

  it('deletes a category after confirmation and refreshes the list', async () => {
    const user = userEvent.setup()
    vi.stubGlobal('confirm', vi.fn().mockReturnValue(true))
    getCategories.mockResolvedValueOnce([category]).mockResolvedValue([])
    render(<Categories />)
    await screen.findByText('Figuras')

    await user.click(screen.getByRole('button', { name: 'Eliminar' }))

    expect(deleteCategory).toHaveBeenCalledWith('c-1')
    await vi.waitFor(() => {
      expect(getCategories).toHaveBeenCalledTimes(2)
    })
    expect(screen.queryByText('Figuras')).not.toBeInTheDocument()
  })
})
