import { beforeEach, describe, expect, it } from 'vitest'
import { getSavedAddresses, removeAddress, saveAddress } from './savedAddresses'

const address = {
  street: '  10 Main St ',
  city: 'Guadalajara',
  state: 'Jalisco',
  zipCode: '44100',
  country: 'México',
}

describe('saved addresses', () => {
  beforeEach(() => {
    localStorage.clear()
  })

  it('trims fields and replaces a duplicate regardless of case', () => {
    saveAddress('user-1', address)
    const firstId = getSavedAddresses('user-1')[0].id
    saveAddress('user-1', { ...address, street: '10 MAIN ST', city: ' guadalajara ' })

    const saved = getSavedAddresses('user-1')
    expect(saved).toHaveLength(1)
    expect(saved[0]).toMatchObject({ ...address, street: '10 MAIN ST', city: 'guadalajara' })
    expect(saved[0].id).not.toBe(firstId)
  })

  it('keeps only the five most recently saved distinct addresses', () => {
    for (let index = 1; index <= 6; index += 1) {
      saveAddress('user-1', { ...address, street: `${index} Main St` })
    }

    expect(getSavedAddresses('user-1')).toHaveLength(5)
    expect(getSavedAddresses('user-1')[0].street).toBe('6 Main St')
    expect(getSavedAddresses('user-1').at(-1).street).toBe('2 Main St')
  })

  it('isolates addresses by user and removes only the requested address', () => {
    saveAddress('user-1', address)
    saveAddress('user-2', { ...address, street: '20 Main St' })
    const [saved] = getSavedAddresses('user-1')

    removeAddress('user-1', saved.id)

    expect(getSavedAddresses('user-1')).toEqual([])
    expect(getSavedAddresses('user-2')).toHaveLength(1)
  })

  it('returns an empty list for malformed or non-list storage data', () => {
    localStorage.setItem('checkout_addresses:guest', '{invalid')
    expect(getSavedAddresses(null)).toEqual([])

    localStorage.setItem('checkout_addresses:guest', JSON.stringify({ address }))
    expect(getSavedAddresses(null)).toEqual([])
  })
})
