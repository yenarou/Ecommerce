import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'

const mocks = vi.hoisted(() => ({
  setUser: vi.fn(),
  loadFromServer: vi.fn(),
}))

vi.mock('../stores/auth', () => ({
  useAuth: { getState: () => ({ setUser: mocks.setUser }) },
}))
vi.mock('../stores/cart', () => ({
  useCartStore: { getState: () => ({ loadFromServer: mocks.loadFromServer }) },
}))

import GoogleCallback from './GoogleCallback'

beforeEach(() => {
  vi.clearAllMocks()
  window.history.replaceState(null, '', '/')
  vi.spyOn(console, 'error').mockImplementation(() => {})
})

afterEach(() => {
  cleanup()
  window.history.replaceState(null, '', '/')
})

describe('GoogleCallback', () => {
  it('stores callback credentials and loads the authenticated cart', async () => {
    mocks.loadFromServer.mockReturnValue(new Promise(() => {}))
    window.history.replaceState(
      null,
      '',
      '/api/auth/callback?userId=u-1&username=Ada#token=session-token',
    )
    render(<GoogleCallback />)

    expect(await screen.findByText('Iniciando sesión...')).toBeInTheDocument()
    await vi.waitFor(() => {
      expect(mocks.loadFromServer).toHaveBeenCalledOnce()
    })
    expect(mocks.setUser).toHaveBeenCalledWith({
      userId: 'u-1',
      username: 'Ada',
      token: 'session-token',
    })
  })

  it('does not establish a session when callback parameters are incomplete', async () => {
    window.history.replaceState(null, '', '/login?error=google_auth')
    render(<GoogleCallback />)

    await vi.waitFor(() => {
      expect(mocks.setUser).not.toHaveBeenCalled()
    })
    expect(mocks.loadFromServer).not.toHaveBeenCalled()
  })
})
