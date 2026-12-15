import { afterEach, describe, expect, it, vi } from 'vitest'
import { getGoogleUrl, getMe, login, register, resendVerification, verifyEmail } from './auth'

const response = (status, body = {}) => ({
  ok: status >= 200 && status < 300,
  status,
  json: vi.fn().mockResolvedValue(body),
})

describe('authentication API', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('sends login credentials to the local auth endpoint', async () => {
    const fetchMock = vi.fn().mockResolvedValue(response(200, { token: 't' }))
    vi.stubGlobal('fetch', fetchMock)

    await expect(login('person@example.com', 'secret')).resolves.toEqual({ token: 't' })
    expect(fetchMock).toHaveBeenCalledWith('/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email: 'person@example.com', password: 'secret' }),
    })
  })

  it('maps duplicate-registration and rate-limit responses to actionable errors', async () => {
    const fetchMock = vi.fn()
      .mockResolvedValueOnce(response(409))
      .mockResolvedValueOnce(response(429))
    vi.stubGlobal('fetch', fetchMock)

    await expect(register('User', 'person@example.com', 'secret'))
      .rejects.toThrow('Ya existe una cuenta')
    await expect(login('person@example.com', 'secret'))
      .rejects.toThrow('Demasiados intentos')
  })

  it('returns null for expired sessions and sends the token for valid-session checks', async () => {
    const fetchMock = vi.fn()
      .mockResolvedValueOnce(response(401))
      .mockResolvedValueOnce(response(200, { username: 'User' }))
    vi.stubGlobal('fetch', fetchMock)

    await expect(getMe('expired')).resolves.toBeNull()
    await expect(getMe('valid-token')).resolves.toEqual({ username: 'User' })
    expect(fetchMock.mock.calls[1][1].headers).toEqual({
      Authorization: 'Bearer valid-token',
    })
  })

  it('returns the Google authorization URL and reports a failed provider response', async () => {
    const fetchMock = vi.fn()
      .mockResolvedValueOnce(response(200, { url: 'https://accounts.example/oauth' }))
      .mockResolvedValueOnce(response(503))
    vi.stubGlobal('fetch', fetchMock)

    await expect(getGoogleUrl()).resolves.toBe('https://accounts.example/oauth')
    await expect(getGoogleUrl()).rejects.toThrow('No se pudo obtener el enlace de Google')
  })

  it('translates network failures into the user-facing connection error', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('offline')))
    vi.spyOn(console, 'error').mockImplementation(() => {})

    await expect(login('person@example.com', 'secret'))
      .rejects.toThrow('No se pudo conectar con el servidor')
    expect(console.error).toHaveBeenCalledWith('Error de red o CORS:', expect.any(TypeError))
  })

  it('reports unverified accounts with a dedicated error that keeps the email', async () => {
    const fetchMock = vi.fn().mockResolvedValue(
      response(403, { detail: 'Debes verificar tu correo antes de iniciar sesión.' }),
    )
    vi.stubGlobal('fetch', fetchMock)

    await expect(login('person@example.com', 'secret')).rejects.toMatchObject({
      name: 'EmailNotVerifiedError',
      code: 'email_not_verified',
      email: 'person@example.com',
      message: 'Debes verificar tu correo antes de iniciar sesión.',
    })
  })

  it('posts verification and resend requests to the local auth endpoints', async () => {
    const fetchMock = vi.fn()
      .mockResolvedValueOnce(response(200, { message: 'ok' }))
      .mockResolvedValueOnce(response(200, { message: 'sent' }))
    vi.stubGlobal('fetch', fetchMock)

    await expect(verifyEmail('token-123')).resolves.toEqual({ message: 'ok' })
    await expect(resendVerification('person@example.com')).resolves.toEqual({ message: 'sent' })

    expect(fetchMock).toHaveBeenNthCalledWith(1, '/api/auth/verify-email', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ token: 'token-123' }),
    })
    expect(fetchMock).toHaveBeenNthCalledWith(2, '/api/auth/resend-verification', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email: 'person@example.com' }),
    })
  })
})
