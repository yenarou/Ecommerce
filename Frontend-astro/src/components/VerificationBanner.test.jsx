import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/auth', () => ({ resendVerification: vi.fn() }))

import { resendVerification } from '../api/auth'
import { useAuth } from '../stores/auth'
import VerificationBanner from './VerificationBanner'

beforeEach(() => {
  localStorage.clear()
  useAuth.getState().logout()
  vi.clearAllMocks()
})

afterEach(cleanup)

describe('VerificationBanner', () => {
  it('is hidden for guests and verified accounts', () => {
    render(<VerificationBanner />)
    expect(screen.queryByRole('status')).not.toBeInTheDocument()

    useAuth.getState().setUser({
      username: 'Ada',
      email: 'ada@example.com',
      token: 'session-token',
      emailVerified: true,
    })
    render(<VerificationBanner />)
    expect(screen.queryByRole('status')).not.toBeInTheDocument()
  })

  it('warns unverified accounts and can resend the verification email', async () => {
    const user = userEvent.setup()
    useAuth.getState().setUser({
      username: 'Ada',
      email: 'ada@example.com',
      token: 'session-token',
      emailVerified: false,
    })
    resendVerification.mockResolvedValue({})
    render(<VerificationBanner />)

    expect(screen.getByRole('status')).toHaveTextContent('Tu correo aún no está verificado')
    await user.click(screen.getByRole('button', { name: 'Reenviar correo de verificación' }))

    expect(resendVerification).toHaveBeenCalledWith('ada@example.com')
    expect(await screen.findByText(/te enviamos un nuevo enlace/i)).toBeInTheDocument()
  })
})
