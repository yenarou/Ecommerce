import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'

vi.mock('../api/auth', () => ({ verifyEmail: vi.fn() }))

import { verifyEmail } from '../api/auth'
import VerifyEmail from './VerifyEmail'

beforeEach(() => {
  vi.clearAllMocks()
  window.history.replaceState({}, '', '/verificar-correo')
})

afterEach(cleanup)

describe('VerifyEmail', () => {
  it('verifies the token from the link and offers the login page', async () => {
    window.history.replaceState({}, '', '/verificar-correo?token=abc123')
    verifyEmail.mockResolvedValue({ message: 'Tu correo quedó verificado.' })
    render(<VerifyEmail />)

    expect(await screen.findByText('Tu correo quedó verificado.')).toBeInTheDocument()
    expect(verifyEmail).toHaveBeenCalledWith('abc123')
    expect(screen.getByRole('link', { name: 'Inicia sesión' })).toHaveAttribute('href', '/login')
  })

  it('shows an error when the link has no token', async () => {
    render(<VerifyEmail />)

    expect(await screen.findByRole('alert')).toHaveTextContent('no incluye un token')
    expect(verifyEmail).not.toHaveBeenCalled()
  })

  it('shows the API error when verification fails', async () => {
    window.history.replaceState({}, '', '/verificar-correo?token=expired')
    verifyEmail.mockRejectedValue(new Error('El enlace expiró.'))
    render(<VerifyEmail locale="en" />)

    expect(await screen.findByRole('alert')).toHaveTextContent('El enlace expiró.')
    expect(verifyEmail).toHaveBeenCalledWith('expired')
  })
})
