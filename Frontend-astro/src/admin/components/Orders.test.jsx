import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/admin', () => ({
  getAdminOrders: vi.fn(),
  updateOrderStatus: vi.fn(),
}))

import { getAdminOrders, updateOrderStatus } from '../api/admin'
import Orders from './Orders'

beforeEach(() => {
  vi.clearAllMocks()
  getAdminOrders.mockResolvedValue([{
    id: 'o-1',
    customerEmail: 'ada@example.com',
    createdAt: '2026-01-01T10:00:00Z',
    total: 43.5,
    status: 'Pending',
    items: [{ name: 'Figura', quantity: 2 }],
  }])
  updateOrderStatus.mockResolvedValue(true)
})

afterEach(cleanup)

describe('admin orders', () => {
  it('shows order details and updates status before refreshing the list', async () => {
    const user = userEvent.setup()
    render(<Orders />)

    expect(await screen.findByText('ada@example.com')).toBeInTheDocument()
    expect(screen.getByText('Figura x2')).toBeInTheDocument()
    await user.selectOptions(screen.getByRole('combobox'), 'Shipped')

    await vi.waitFor(() => {
      expect(updateOrderStatus).toHaveBeenCalledWith('o-1', 'Shipped')
    })
    expect(getAdminOrders).toHaveBeenCalledTimes(2)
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
