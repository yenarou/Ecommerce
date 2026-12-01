import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/admin', () => ({
  getAdminOrder: vi.fn(),
  getAdminOrders: vi.fn(),
  updateOrderStatus: vi.fn(),
}))

import { getAdminOrder, getAdminOrders, updateOrderStatus } from '../api/admin'
import Orders from './Orders'

beforeEach(() => {
  vi.clearAllMocks()
  getAdminOrders.mockResolvedValue([{
    id: 'o-1',
    customerEmail: 'ada@example.com',
    createdAt: '2026-01-01T10:00:00Z',
    updatedAt: '2026-01-01T10:30:00Z',
    total: 43.5,
    currency: 'MXN',
    status: 'Pending',
    items: [{
      id: 'item-1',
      name: 'Figura',
      quantity: 2,
      unitPrice: 20,
      customization: {
        description: 'Colores azul y oro',
        isWrap: true,
        additionalPrice: 1.75,
      },
    }],
  }])
  getAdminOrder.mockResolvedValue({
    id: 'o-1',
    customerName: 'Ada',
    customerEmail: 'ada@example.com',
    updatedAt: '2026-01-01T10:30:00Z',
    total: 43.5,
    currency: 'MXN',
    items: [{
      id: 'item-1',
      name: 'Figura',
      quantity: 2,
      unitPrice: 20,
      customization: {
        description: 'Colores azul y oro',
        isWrap: true,
        additionalPrice: 1.75,
      },
    }],
  })
  updateOrderStatus.mockResolvedValue(true)
})

afterEach(cleanup)

describe('admin orders', () => {
  it('shows order details and updates status before refreshing the list', async () => {
    const user = userEvent.setup()
    render(<Orders />)

    expect(await screen.findByText('ada@example.com')).toBeInTheDocument()
    expect(screen.getByText('Figura x2')).toBeInTheDocument()
    await user.click(screen.getByRole('button', { name: 'Ver detalle' }))
    expect(getAdminOrder).toHaveBeenCalledWith('o-1')
    expect(await screen.findByText('Colores azul y oro')).toBeInTheDocument()
    expect(screen.getByText('Envolver para regalo')).toBeInTheDocument()
    expect(screen.getByText('Costo adicional: $1.75')).toBeInTheDocument()
    await user.selectOptions(screen.getByRole('combobox'), 'Shipped')

    await vi.waitFor(() => {
      expect(updateOrderStatus).toHaveBeenCalledWith('o-1', 'Shipped')
    })
    expect(getAdminOrders).toHaveBeenCalledTimes(2)
  })

  it('collapses the detailed order view when requested', async () => {
    const user = userEvent.setup()
    render(<Orders />)

    await user.click(await screen.findByRole('button', { name: 'Ver detalle' }))
    expect(await screen.findByText('Colores azul y oro')).toBeInTheDocument()

    await user.click(screen.getByRole('button', { name: 'Ocultar detalle' }))
    expect(screen.queryByText('Colores azul y oro')).not.toBeInTheDocument()
  })

  it('shows an error when the detail request fails', async () => {
    const user = userEvent.setup()
    getAdminOrder.mockRejectedValue(new Error('Order detail rejected'))
    render(<Orders />)

    await user.click(await screen.findByRole('button', { name: 'Ver detalle' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Order detail rejected')
  })

  it('shows an error when a status update fails', async () => {
    const user = userEvent.setup()
    updateOrderStatus.mockRejectedValue(new Error('Status update rejected'))
    render(<Orders />)
    await screen.findByText('ada@example.com')

    await user.selectOptions(screen.getByRole('combobox'), 'Confirmed')

    expect(await screen.findByText('Status update rejected')).toBeInTheDocument()
  })
})
