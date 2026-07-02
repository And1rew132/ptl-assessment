import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError, createWallet, getApiErrorMessage, getWallets, getWalletTransactions, modifyWalletBalance } from './api'

const fetchMock = vi.fn()

vi.stubGlobal('fetch', fetchMock)

afterEach(() => {
  fetchMock.mockReset()
})

describe('api client', () => {
  it('requests wallet data from the API', async () => {
    fetchMock.mockResolvedValueOnce(
      new Response(JSON.stringify([{ id: 'wallet-1', currency: 'EUR', balance: 10 }]), {
        headers: { 'Content-Type': 'application/json' },
        status: 200,
      }),
    )

    await expect(getWallets()).resolves.toEqual([{ id: 'wallet-1', currency: 'EUR', balance: 10 }])
    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5062/api/wallets',
      expect.objectContaining({
        headers: expect.any(Headers),
      }),
    )
  })

  it('prefers runtime config for the API base URL', async () => {
    vi.resetModules()
    window.__PTL_CONFIG__ = { apiBaseUrl: 'https://ptl-assesment.andrewazzopardi.dev/' }
    fetchMock.mockResolvedValueOnce(
      new Response(JSON.stringify([{ id: 'wallet-1', currency: 'EUR', balance: 10 }]), {
        headers: { 'Content-Type': 'application/json' },
        status: 200,
      }),
    )

    const { getWallets: getWalletsWithRuntimeConfig } = await import('./api')

    await getWalletsWithRuntimeConfig()

    expect(fetchMock).toHaveBeenCalledWith(
      'https://ptl-assesment.andrewazzopardi.dev/api/wallets',
      expect.objectContaining({
        headers: expect.any(Headers),
      }),
    )
    window.__PTL_CONFIG__ = undefined
  })

  it('sends JSON for wallet creation', async () => {
    fetchMock.mockResolvedValueOnce(
      new Response(JSON.stringify({ id: 'wallet-1', currency: 'GBP', balance: 25 }), {
        headers: { 'Content-Type': 'application/json' },
        status: 200,
      }),
    )

    await createWallet(25, 'GBP')

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5062/api/wallets',
      expect.objectContaining({
        body: JSON.stringify({ initialBalance: 25, currency: 'GBP' }),
        method: 'POST',
      }),
    )
  })

  it('encodes balance modification query parameters', async () => {
    fetchMock.mockResolvedValueOnce(
      new Response(JSON.stringify({ id: 'wallet-1', currency: 'USD', balance: 35 }), {
        headers: { 'Content-Type': 'application/json' },
        status: 200,
      }),
    )

    await modifyWalletBalance('wallet-1', 10, 'USD', 'AddFunds')

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5062/api/wallets/wallet-1/modifybalance?amount=10&currency=USD&operation=AddFunds',
      expect.objectContaining({ method: 'POST' }),
    )
  })

  it('requests wallet transactions', async () => {
    fetchMock.mockResolvedValueOnce(
      new Response(JSON.stringify([{ id: 'transaction-1', type: 'AddFunds', amount: 10 }]), {
        headers: { 'Content-Type': 'application/json' },
        status: 200,
      }),
    )

    await getWalletTransactions('wallet-1')

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5062/api/wallets/wallet-1/transactions',
      expect.objectContaining({
        headers: expect.any(Headers),
      }),
    )
  })

  it('surfaces problem details messages', async () => {
    fetchMock.mockResolvedValueOnce(
      new Response(JSON.stringify({ title: 'Conflict', detail: 'Insufficient funds.' }), {
        headers: { 'Content-Type': 'application/json' },
        status: 409,
        statusText: 'Conflict',
      }),
    )

    await expect(getWallets()).rejects.toMatchObject({
      message: 'Insufficient funds.',
      status: 409,
    })
  })

  it('formats unknown errors with a fallback', () => {
    expect(getApiErrorMessage(new ApiError('Bad request', { status: 400, statusText: 'Bad Request' }), 'Fallback')).toBe(
      'Bad request',
    )
    expect(getApiErrorMessage(null, 'Fallback')).toBe('Fallback')
  })
})
