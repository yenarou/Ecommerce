import { afterEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/auth', () => ({
  register: vi.fn(),
  resendVerification: vi.fn(),
}))
vi.mock('../stores/cart', () => ({
  useCartStore: { getState: vi.fn(() => ({ loadFromServer: vi.fn() })) },
}))
vi.mock('./GoogleButton.jsx', () => ({ default: () => null }))

import { register, resendVerification } from '../api/auth'
import RegisterForm from './RegisterForm'

afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

async function fillForm(password, confirm = password) {
  const user = userEvent.setup()
  render(<RegisterForm />)
  await user.type(screen.getByLabelText('Nombre de usuario'), 'Ada')
  await user.type(screen.getByLabelText('Correo'), 'ada@example.com')
  await user.type(screen.getByLabelText('Contraseña'), password)
  await user.type(screen.getByLabelText('Confirmar contraseña'), confirm)
  await user.click(screen.getByRole('button', { name: 'Crear cuenta' }))
}

describe('RegisterForm', () => {
  it('rejects passwords shorter than six characters before calling the API', async () => {
    await fillForm('short')

    expect(screen.getByRole('alert')).toHaveTextContent('La contraseña debe tener al menos 6 caracteres.')
    expect(register).not.toHaveBeenCalled()
  })

  it('rejects a password confirmation mismatch before calling the API', async () => {
    await fillForm('secret1', 'secret2')

    expect(screen.getByRole('alert')).toHaveTextContent('Las contraseñas no coinciden.')
    expect(register).not.toHaveBeenCalled()
  })

  it('shows registration API errors to the user', async () => {
    register.mockRejectedValue(new Error('Correo ya registrado'))
    await fillForm('secret1')

    expect(await screen.findByRole('alert')).toHaveTextContent('Correo ya registrado')
    expect(register).toHaveBeenCalledWith('Ada', 'ada@example.com', 'secret1')
  })

  it('shows the verification notice and can resend the email', async () => {
    const user = userEvent.setup()
    register.mockResolvedValue({ email: 'ada@example.com', requiresEmailVerification: true })
    resendVerification.mockResolvedValue({})
    await fillForm('secret1')

    expect(await screen.findByRole('heading', { name: 'Revisa tu correo' })).toBeInTheDocument()
    expect(screen.getByText(/ada@example\.com/)).toBeInTheDocument()

    await user.click(screen.getByRole('button', { name: 'Reenviar correo de verificación' }))

    expect(resendVerification).toHaveBeenCalledWith('ada@example.com')
    expect(await screen.findByText(/te enviamos un nuevo enlace/i)).toBeInTheDocument()
  })
})
