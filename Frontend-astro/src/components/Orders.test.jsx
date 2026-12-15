import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen, waitFor } from '@testing-library/react'

vi.mock('../api/orders', () => ({
  getOrders: vi.fn(),
  ORDER_HISTORY_PAGE_SIZE: 10,
}))

import { getOrders } from '../api/orders'
import { useAuth } from '../stores/auth'
import Orders from './Orders'

beforeEach(() => {
  localStorage.clear()
  useAuth.getState().logout()
  vi.clearAllMocks()
  getOrders.mockResolvedValue([])
})

afterEach(cleanup)

describe('Orders', () => {
  it('asks signed-out users to log in without requesting orders', () => {
    render(<Orders locale="en" />)

    expect(screen.getByText('Log in to see your order history.')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Log in' })).toHaveAttribute('href', '/en/login')
    expect(getOrders).not.toHaveBeenCalled()
  })

  it('shows order status, item details, customizations, and delivery address', async () => {
    getOrders.mockResolvedValue([{
      id: '12345678-abcd',
      createdAt: '2026-04-04T12:00:00Z',
      status: { value: 'Delivered' },
      items: [{
        id: 'item-1',
        quantity: 2,
        product: {
          name: 'Figura',
          price: 20,
          currency: 'MXN',
          images: [{ url: '/figura.webp', alt: 'Figura tejida' }],
        },
        customization: { description: 'Azul', isWrap: true },
      }],
      address: {
        street: '1 Main St',
        city: 'Guadalajara',
        state: 'Jalisco',
        zipCode: '44100',
        country: 'México',
      },
    }])
    useAuth.getState().setUser({ token: 'session-token' })
    render(<Orders />)

    expect(await screen.findByRole('heading', { name: 'Orden #12345678' })).toBeInTheDocument()
    expect(screen.getByText('Entregada')).toBeInTheDocument()
    expect(screen.getByRole('img', { name: 'Figura tejida' })).toHaveAttribute('src', '/figura.webp')
    expect(screen.getByText('Personalización: Azul')).toBeInTheDocument()
    expect(screen.getByText('Envolver para regalo')).toBeInTheDocument()
    expect(screen.getByText('Cantidad: 2')).toBeInTheDocument()
    expect(screen.getByText(/1 Main St, Guadalajara, Jalisco, 44100, México/)).toBeInTheDocument()
    expect(getOrders).toHaveBeenCalledWith('session-token', 0, 10)
  })

  it('loads additional order pages on demand', async () => {
    const makeOrder = (index) => ({
      id: `order-${index}`,
      createdAt: '2026-04-04T12:00:00Z',
      status: { value: 'Delivered' },
      items: [],
      address: {
        street: '1 Main St',
        city: 'Guadalajara',
        state: 'Jalisco',
        zipCode: '44100',
        country: 'México',
      },
      total: 0,
      currency: 'MXN',
    })
    getOrders
      .mockResolvedValueOnce(Array.from({ length: 10 }, (_, index) => makeOrder(index)))
      .mockResolvedValueOnce([])
    useAuth.getState().setUser({ token: 'session-token' })
    render(<Orders />)

    const loadMoreButton = await screen.findByRole('button', { name: 'Cargar más órdenes' })
    fireEvent.click(loadMoreButton)

    await waitFor(() => {
      expect(getOrders).toHaveBeenLastCalledWith('session-token', 10, 10)
      expect(screen.queryByRole('button', { name: 'Cargar más órdenes' })).not.toBeInTheDocument()
    })
  })

  it('shows an empty state and surfaces order-loading errors', async () => {
    useAuth.getState().setUser({ token: 'session-token' })
    const { rerender } = render(<Orders />)
    expect(await screen.findByText('Aún no tienes órdenes.')).toBeInTheDocument()

    getOrders.mockRejectedValue(new Error('Order history unavailable'))
    useAuth.getState().logout()
    useAuth.getState().setUser({ token: 'another-token' })
    rerender(<Orders key="failed-request" />)
    expect(await screen.findByRole('alert')).toHaveTextContent('Order history unavailable')
  })
})
