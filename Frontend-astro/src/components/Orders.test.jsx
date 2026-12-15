import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen, waitFor } from '@testing-library/react'

vi.mock('../api/orders', () => ({
  getOrders: vi.fn(),
  requestCfdi: vi.fn(),
  ORDER_HISTORY_PAGE_SIZE: 10,
}))

import { getOrders, requestCfdi } from '../api/orders'
import { useAuth } from '../stores/auth'
import Orders from './Orders'

beforeEach(() => {
  localStorage.clear()
  useAuth.getState().logout()
  vi.clearAllMocks()
  getOrders.mockResolvedValue([])
  requestCfdi.mockResolvedValue({
    orderId: '12345678-abcd',
    provider: 'Simulation',
    status: 'SimulationOnly',
    isSimulation: true,
    folio: 'SIM-12345678ABCD',
    uuid: null,
    issuedAt: null,
    subtotal: 100,
    taxAmount: 16,
    total: 116,
    xml: null,
    pdfUrl: null,
    message: 'CFDI preview only. Not stamped by a PAC or SAT.',
  })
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

  it('requests a CFDI preview with the customer tax details for a paid order', async () => {
    const order = {
      id: '12345678-abcd',
      createdAt: '2026-04-04T12:00:00Z',
      status: { value: 'Confirmed' },
      items: [],
      address: {
        street: '1 Main St',
        city: 'Guadalajara',
        state: 'Jalisco',
        zipCode: '44100',
        country: 'México',
      },
      total: 116,
      currency: 'MXN',
    }
    getOrders.mockResolvedValue([order])
    useAuth.getState().setUser({ token: 'session-token' })
    render(<Orders />)

    fireEvent.click(await screen.findByRole('button', { name: 'Solicitar CFDI' }))
    fireEvent.change(screen.getByLabelText('RFC'), { target: { value: 'XAXX010101000' } })
    fireEvent.change(screen.getByLabelText('Razón social (como aparece en el SAT)'), { target: { value: 'Cliente de prueba' } })
    fireEvent.change(screen.getByLabelText('Régimen fiscal'), { target: { value: '616' } })
    fireEvent.change(screen.getByLabelText('Código postal fiscal'), { target: { value: '44100' } })
    fireEvent.change(screen.getByLabelText('Uso del CFDI'), { target: { value: 'G03' } })
    fireEvent.change(screen.getByLabelText('Forma de pago registrada'), { target: { value: '03' } })
    fireEvent.change(screen.getByLabelText('Correo para recibir la factura'), { target: { value: 'cliente@example.com' } })
    fireEvent.click(screen.getByRole('button', { name: 'Continuar solicitud' }))

    expect(await screen.findByText('Previsualización fiscal')).toBeInTheDocument()
    expect(screen.getByText('Previsualización informativa. La factura con validez fiscal estará disponible después de su timbrado por un PAC autorizado.')).toBeInTheDocument()
    expect(requestCfdi).toHaveBeenCalledWith({
      orderId: '12345678-abcd',
      rfc: 'XAXX010101000',
      legalName: 'Cliente de prueba',
      taxRegime: '616',
      postalCode: '44100',
      cfdiUse: 'G03',
      paymentForm: '03',
      email: 'cliente@example.com',
    })
  })

  it('rejects an RFC with an invalid verification digit before requesting the CFDI', async () => {
    const order = {
      id: '12345678-abcd',
      createdAt: '2026-04-04T12:00:00Z',
      status: { value: 'Confirmed' },
      items: [],
      address: {
        street: '1 Main St',
        city: 'Guadalajara',
        state: 'Jalisco',
        zipCode: '44100',
        country: 'México',
      },
      total: 116,
      currency: 'MXN',
    }
    getOrders.mockResolvedValue([order])
    useAuth.getState().setUser({ token: 'session-token' })
    render(<Orders />)

    fireEvent.click(await screen.findByRole('button', { name: 'Solicitar CFDI' }))
    fireEvent.change(screen.getByLabelText('RFC'), { target: { value: 'GODE561231GR9' } })
    fireEvent.change(screen.getByLabelText('Razón social (como aparece en el SAT)'), { target: { value: 'Cliente de prueba' } })
    fireEvent.change(screen.getByLabelText('Régimen fiscal'), { target: { value: '616' } })
    fireEvent.change(screen.getByLabelText('Código postal fiscal'), { target: { value: '44100' } })
    fireEvent.change(screen.getByLabelText('Uso del CFDI'), { target: { value: 'G03' } })
    fireEvent.change(screen.getByLabelText('Forma de pago registrada'), { target: { value: '03' } })
    fireEvent.change(screen.getByLabelText('Correo para recibir la factura'), { target: { value: 'cliente@example.com' } })
    fireEvent.click(screen.getByRole('button', { name: 'Continuar solicitud' }))

    expect(await screen.findByText('El RFC no es válido. Verifica el formato, la fecha y el dígito verificador.')).toBeInTheDocument()
    expect(requestCfdi).not.toHaveBeenCalled()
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
