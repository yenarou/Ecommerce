import { afterEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/auth', () => ({ login: vi.fn() }))
vi.mock('../stores/cart', () => ({
  useCartStore: { getState: vi.fn(() => ({ loadFromServer: vi.fn() })) },
}))
vi.mock('./GoogleButton.jsx', () => ({ default: () => null }))

import { login } from '../api/auth'
import LoginForm from './LoginForm'

afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

describe('LoginForm', () => {
  it('submits the entered credentials and displays API errors', async () => {
    const user = userEvent.setup()
    login.mockRejectedValue(new Error('Correo o contraseña incorrectos.'))
    render(<LoginForm />)
    await user.type(screen.getByLabelText('Correo'), 'ada@example.com')
    await user.type(screen.getByLabelText('Contraseña'), 'wrong-password')
    await user.click(screen.getByRole('button', { name: 'Entrar' }))

    const alert = await screen.findByRole('alert')
    expect(alert).toHaveTextContent('Correo o contraseña incorrectos.')
    expect(login).toHaveBeenCalledWith('ada@example.com', 'wrong-password')
    expect(screen.getByRole('button', { name: 'Entrar' })).toBeEnabled()
  })

  it('disables submission while authentication is pending', async () => {
    const user = userEvent.setup()
    login.mockReturnValue(new Promise(() => {}))
    render(<LoginForm locale="en" />)
    await user.type(screen.getByLabelText('Email'), 'ada@example.com')
    await user.type(screen.getByLabelText('Password'), 'secret')
    await user.click(screen.getByRole('button', { name: 'Sign in' }))

    expect(screen.getByRole('button', { name: 'Signing in...' })).toBeDisabled()
    expect(screen.getByRole('link', { name: 'Sign up' })).toHaveAttribute('href', '/en/registro')
  })
})
