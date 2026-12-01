import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'

vi.mock('../api/auth', () => ({ getGoogleUrl: vi.fn() }))

import { getGoogleUrl } from '../api/auth'
import GoogleButton from './GoogleButton'

beforeEach(() => {
  vi.clearAllMocks()
})

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

describe('GoogleButton', () => {
  it('explains when Google sign-in is unavailable', async () => {
    const user = userEvent.setup()
    getGoogleUrl.mockResolvedValue(null)
    render(<GoogleButton />)

    await user.click(screen.getByRole('button', { name: 'Continuar con Google' }))

    expect(await screen.findByRole('alert')).toHaveTextContent(
      'El inicio con Google aún no está disponible.',
    )
  })

  it('shows authentication service errors', async () => {
    const user = userEvent.setup()
    getGoogleUrl.mockRejectedValue(new Error('Google authentication unavailable'))
    render(<GoogleButton />)

    await user.click(screen.getByRole('button', { name: 'Continuar con Google' }))

    expect(await screen.findByRole('alert')).toHaveTextContent(
      'Google authentication unavailable',
    )
  })

  it('redirects to the URL returned by the authentication service', async () => {
    const user = userEvent.setup()
    const url = 'https://accounts.google.com/oauth/authorize'
    const location = { href: 'http://localhost/' }
    getGoogleUrl.mockResolvedValue(url)
    render(<GoogleButton />)
    vi.stubGlobal('window', { location })

    await user.click(screen.getByRole('button', { name: 'Continuar con Google' }))

    expect(getGoogleUrl).toHaveBeenCalledOnce()
    expect(location.href).toBe(url)
    expect(screen.queryByRole('alert')).not.toBeInTheDocument()
  })
})
