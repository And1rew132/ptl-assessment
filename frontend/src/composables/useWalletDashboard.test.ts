import { flushPromises } from '@vue/test-utils'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { useWalletDashboard } from './useWalletDashboard'

const fetchMock = vi.fn()

vi.stubGlobal('fetch', fetchMock)

afterEach(() => {
  fetchMock.mockReset()
  window.history.pushState({}, '', '/')
})

function jsonResponse(body: unknown, status = 200) {
  return new Response(JSON.stringify(body), {
    headers: { 'Content-Type': 'application/json' },
    status,
  })
}

describe('useWalletDashboard', () => {
  it('loads wallets and exchange rates', async () => {
    fetchMock
      .mockResolvedValueOnce(jsonResponse([{ id: 'wallet-1', currency: 'EUR', balance: 10 }]))
      .mockResolvedValueOnce(jsonResponse([{ rateDate: '2026-07-02', currency: 'USD', rateToEuro: 1.1 }]))

    const dashboard = useWalletDashboard()

    await dashboard.loadAll()

    expect(dashboard.wallets.value).toEqual([{ id: 'wallet-1', currency: 'EUR', balance: 10 }])
    expect(dashboard.rates.value).toEqual([{ rateDate: '2026-07-02', currency: 'USD', rateToEuro: 1.1 }])
    expect(dashboard.latestRateDate.value).toBe('2026-07-02')
    expect(dashboard.tableLoading.value).toBe(false)
  })

  it('validates create wallet form before calling the API', async () => {
    const dashboard = useWalletDashboard()
    dashboard.createForm.value.initialBalance = null

    await dashboard.submitCreateWallet()

    expect(dashboard.error.value).toBe('Initial balance is required.')
    expect(fetchMock).not.toHaveBeenCalled()
  })

  it('creates a wallet and reloads dashboard data', async () => {
    fetchMock
      .mockResolvedValueOnce(jsonResponse({ id: 'wallet-1', currency: 'EUR', balance: 20 }))
      .mockResolvedValueOnce(jsonResponse([{ id: 'wallet-1', currency: 'EUR', balance: 20 }]))
      .mockResolvedValueOnce(jsonResponse([]))

    const dashboard = useWalletDashboard()
    dashboard.openCreateDialog()
    dashboard.createForm.value = { initialBalance: 20, currency: 'EUR' }

    await dashboard.submitCreateWallet()
    await flushPromises()

    expect(fetchMock).toHaveBeenNthCalledWith(
      1,
      'http://localhost:5062/api/wallets',
      expect.objectContaining({ method: 'POST' }),
    )
    expect(dashboard.createDialogOpen.value).toBe(false)
    expect(dashboard.wallets.value).toEqual([{ id: 'wallet-1', currency: 'EUR', balance: 20 }])
  })

  it('prepares modify form from the selected wallet', () => {
    const dashboard = useWalletDashboard()

    dashboard.openModifyDialog({ id: 'wallet-1', currency: 'USD', balance: 10 }, 'SubtractFunds')

    expect(dashboard.modifyDialogOpen.value).toBe(true)
    expect(dashboard.modifyForm.value).toEqual({ amount: 0, currency: 'USD', operation: 'SubtractFunds' })
  })

  it('opens wallet details and loads transactions', async () => {
    fetchMock.mockResolvedValueOnce(jsonResponse([
      {
        id: 'transaction-1',
        type: 'InitialBalance',
        amount: 10,
        currency: 'EUR',
        walletAmount: 10,
        walletCurrency: 'EUR',
        balanceAfter: 10,
        createdAtUtc: '2026-07-02T12:00:00Z',
      },
    ]))

    const dashboard = useWalletDashboard()

    dashboard.openWalletDetails({ id: 'wallet-1', currency: 'EUR', balance: 10 })
    await flushPromises()

    expect(window.location.pathname).toBe('/wallets/wallet-1')
    expect(dashboard.showingWalletDetails.value).toBe(true)
    expect(dashboard.transactions.value).toHaveLength(1)
  })
})
