import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'

vi.mock('../api/admin', () => ({
  getAdminOrders: vi.fn(),
  getAdminProducts: vi.fn(),
}))
vi.mock('recharts', () => {
  const Chart = ({ children }) => <div>{children}</div>
  return {
    ResponsiveContainer: Chart,
    LineChart: Chart,
    Line: Chart,
    XAxis: Chart,
    YAxis: Chart,
    CartesianGrid: Chart,
    Tooltip: Chart,
    BarChart: Chart,
    Bar: Chart,
    PieChart: Chart,
    Pie: Chart,
    Cell: Chart,
    Legend: Chart,
  }
})

import { getAdminOrders, getAdminProducts } from '../api/admin'
import Graphs from './Graphs'

beforeEach(() => {
  vi.clearAllMocks()
  getAdminOrders.mockResolvedValue([
    {
      status: 'Delivered',
      total: 100,
      createdAt: '2026-01-02T10:00:00Z',
      items: [{ name: 'Figura', quantity: 2 }],
    },
    {
      status: 'Pending',
      total: 60,
      createdAt: '2026-01-01T10:00:00Z',
      items: [{ name: 'Figura', quantity: 1 }, { name: 'Llavero', quantity: 3 }],
    },
    {
      status: 'Cancelled',
      total: 500,
      createdAt: '2026-01-03T10:00:00Z',
      items: [{ name: 'Figura', quantity: 50 }],
    },
  ])
  getAdminProducts.mockResolvedValue([
    { name: 'Producto stock alto', stock: 10 },
    { name: 'Producto stock bajo', stock: 1 },
  ])
})

afterEach(cleanup)

describe('admin graphs', () => {
  it('excludes cancelled orders from revenue and product rankings but includes them in order count', async () => {
    render(<Graphs />)

    expect(await screen.findByText('Ventas por día')).toBeInTheDocument()
    expect(screen.getByRole('heading', { name: '$160.00', level: 2 })).toBeInTheDocument()
    expect(screen.getByRole('heading', { name: '3', level: 2 })).toBeInTheDocument()
    expect(screen.getByRole('heading', { name: '$80.00', level: 2 })).toBeInTheDocument()
    expect(screen.getByRole('heading', { name: '1', level: 2 })).toBeInTheDocument()
    expect(screen.queryByRole('heading', { name: '$500.00', level: 2 })).not.toBeInTheDocument()
  })

  it('renders empty chart states and surfaces data-loading errors', async () => {
    getAdminOrders.mockResolvedValue([])
    getAdminProducts.mockResolvedValue([])
    const { rerender } = render(<Graphs />)

    expect(await screen.findAllByText('Sin datos todavía.')).toHaveLength(4)

    getAdminOrders.mockRejectedValue(new Error('Admin API unavailable'))
    rerender(<Graphs key="failed-load" />)
    expect(await screen.findByText('Admin API unavailable')).toBeInTheDocument()
  })
})
