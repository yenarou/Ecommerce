import { beforeEach, describe, expect, it } from 'vitest'
import { useAuth } from './auth'

describe('useAuth', () => {
  beforeEach(() => {
    localStorage.clear()
    useAuth.getState().logout()
  })

  it('persists the current user and clears the session on logout', () => {
    const user = { userId: 'u-1', username: 'Ada', token: 'session-token' }
    useAuth.getState().setUser(user)

    expect(useAuth.getState().user).toEqual(user)
    expect(JSON.parse(localStorage.getItem('auth')).state.user).toEqual(user)

    useAuth.getState().logout()

    expect(useAuth.getState().user).toBeNull()
    expect(JSON.parse(localStorage.getItem('auth')).state.user).toBeNull()
  })
})
