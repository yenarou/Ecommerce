import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/auth', () => ({ getMe: vi.fn() }))

import { getMe } from '../api/auth'
import { useAuth } from '../stores/auth'
import { useCartStore } from '../stores/cart'
import AuthLinks from './AuthLinks'

beforeEach(() => {
  localStorage.clear()
  useAuth.getState().logout()
  useCartStore.setState({ items: [] })
  vi.clearAllMocks()
  getMe.mockResolvedValue({ username: 'Ada' })
})

afterEach(cleanup)

describe('AuthLinks', () => {
  it('shows localized sign-in, orders, and registration links when signed out', () => {
    render(<AuthLinks locale="en" />)

    expect(screen.getByRole('link', { name: 'Log in' })).toHaveAttribute('href', '/en/login')
    expect(screen.getByRole('link', { name: 'My orders' })).toHaveAttribute('href', '/en/ordenes')
    expect(screen.getByRole('link', { name: 'Sign up' })).toHaveAttribute('href', '/en/registro')
  })

  it('shows admin navigation and clears the cart when the user signs out', async () => {
    const user = userEvent.setup()
    useAuth.getState().setUser({
      username: 'Ada',
      token: 'session-token',
      rol: 'Admin',
    })
    useCartStore.setState({
      items: [{
        id: 'item-1',
        product_id: 'p-1',
        quantity: 1,
        product: { id: 'p-1', price: 20, stock: 1 },
      }],
    })
    render(<AuthLinks />)

    expect(screen.getByText('Hola, Ada')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Panel de administración' })).toHaveAttribute('href', '/admin')
    await user.click(screen.getByRole('button', { name: 'Salir' }))

    expect(screen.getByRole('link', { name: 'Iniciar sesión' })).toBeInTheDocument()
    expect(useAuth.getState().user).toBeNull()
    expect(useCartStore.getState().items).toHaveLength(0)
  })
})
