import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import InstallButton from './InstallButton'

beforeEach(() => {
  vi.clearAllMocks()
  vi.stubGlobal('matchMedia', () => ({ matches: false }))
})

afterEach(() => {
  cleanup()
  delete window.__pwaPrompt
  vi.unstubAllGlobals()
})

describe('InstallButton', () => {
  it('prompts to install the app and hides itself after the choice', async () => {
    const user = userEvent.setup()
    const prompt = vi.fn()
    window.__pwaPrompt = {
      prompt,
      userChoice: Promise.resolve({ outcome: 'accepted' }),
    }
    render(<InstallButton />)

    const installButton = await screen.findByRole('button', { name: 'Instalar app' })
    await user.click(installButton)

    expect(prompt).toHaveBeenCalledOnce()
    expect(screen.queryByRole('button', { name: 'Instalar app' })).not.toBeInTheDocument()
    expect(window.__pwaPrompt).toBeNull()
  })
})
