import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import NotifyButton from './NotifyButton'

const requestPermission = vi.fn()
const showNotification = vi.fn()
let serviceWorkerDescriptor

beforeEach(() => {
  vi.clearAllMocks()
  requestPermission.mockResolvedValue('granted')
  vi.stubGlobal('Notification', {
    permission: 'default',
    requestPermission,
  })
  serviceWorkerDescriptor = Object.getOwnPropertyDescriptor(navigator, 'serviceWorker')
  Object.defineProperty(navigator, 'serviceWorker', {
    configurable: true,
    value: {
      ready: Promise.resolve({ showNotification }),
    },
  })
})

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
  if (serviceWorkerDescriptor) {
    Object.defineProperty(navigator, 'serviceWorker', serviceWorkerDescriptor)
  } else {
    delete navigator.serviceWorker
  }
})

describe('NotifyButton', () => {
  it('requests notification permission and notifies the user when granted', async () => {
    const user = userEvent.setup()
    render(<NotifyButton />)

    await user.click(await screen.findByRole('button', { name: 'Activar avisos' }))

    expect(requestPermission).toHaveBeenCalledOnce()
    expect(showNotification).toHaveBeenCalledWith('Hilo y Alma', {
      body: 'Avisos activados. Te avisaremos cuando se sincronice tu carrito.',
      icon: '/icons/icon-192.png',
    })
    expect(screen.queryByRole('button', { name: 'Activar avisos' })).not.toBeInTheDocument()
  })

  it('hides the action after notification permission is denied', async () => {
    const user = userEvent.setup()
    requestPermission.mockResolvedValue('denied')
    render(<NotifyButton />)

    await user.click(await screen.findByRole('button', { name: 'Activar avisos' }))

    expect(requestPermission).toHaveBeenCalledOnce()
    expect(showNotification).not.toHaveBeenCalled()
    expect(screen.queryByRole('button', { name: 'Activar avisos' })).not.toBeInTheDocument()
  })
})
