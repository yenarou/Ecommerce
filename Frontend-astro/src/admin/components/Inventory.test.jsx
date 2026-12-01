import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/admin', () => ({
  getAdminProducts: vi.fn(),
  getStockMovements: vi.fn(),
  adjustProductStock: vi.fn(),
}))

import { adjustProductStock, getAdminProducts, getStockMovements } from '../api/admin'
import Inventory from './Inventory'

const products = [
  { id: 'p-2', name: 'Llavero', categoryName: 'Accesorios', stock: 8 },
  { id: 'p-1', name: 'Figura', categoryName: 'Figuras', stock: 1 },
]

beforeEach(() => {
  vi.clearAllMocks()
  getAdminProducts.mockResolvedValue(products)
  getStockMovements.mockResolvedValue([{
    id: 'm-1',
    productName: 'Figura',
    quantity: -2,
    reason: 'Sale',
    createdBy: 'Ada',
    createdAt: '2026-01-01T10:00:00Z',
  }])
})

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

describe('admin inventory', () => {
  it('sorts products by stock and filters the movement history by selected product', async () => {
    const user = userEvent.setup()
    render(<Inventory />)
    const productTable = screen.getAllByRole('table')[0]

    await vi.waitFor(() => {
      expect(within(productTable).getAllByRole('row')).toHaveLength(3)
    })
    const productRows = within(productTable).getAllByRole('row').slice(1)
    expect(within(productRows[0]).getByRole('cell', { name: 'Figura' })).toBeInTheDocument()
    expect(within(productRows[1]).getByRole('cell', { name: 'Llavero' })).toBeInTheDocument()
    expect(screen.getByText('Venta')).toBeInTheDocument()

    await user.selectOptions(screen.getByRole('combobox'), 'p-2')
    await vi.waitFor(() => {
      expect(getStockMovements).toHaveBeenLastCalledWith('p-2', 100)
    })
  })

  it('rejects empty or zero stock adjustments without calling the API', async () => {
    const user = userEvent.setup()
    vi.stubGlobal('prompt', vi.fn().mockReturnValue('0'))
    render(<Inventory />)
    const productTable = screen.getAllByRole('table')[0]
    const productRow = await within(productTable).findByText('Figura')

    await user.click(within(productRow.closest('tr')).getByRole('button', { name: 'Ajustar' }))

    expect(await screen.findByText('Escribe un número entero distinto de cero.')).toBeInTheDocument()
    expect(adjustProductStock).not.toHaveBeenCalled()
  })

  it('applies a valid signed adjustment and reports API failures', async () => {
    const user = userEvent.setup()
    vi.stubGlobal('prompt', vi.fn().mockReturnValue('-3'))
    adjustProductStock.mockRejectedValue(new Error('Adjustment rejected'))
    render(<Inventory />)
    const productTable = screen.getAllByRole('table')[0]
    const productRow = await within(productTable).findByText('Figura')

    await user.click(within(productRow.closest('tr')).getByRole('button', { name: 'Ajustar' }))

    expect(adjustProductStock).toHaveBeenCalledWith('p-1', -3)
    expect(await screen.findByText('Adjustment rejected')).toBeInTheDocument()
  })
})
