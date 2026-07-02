import { describe, expect, it } from 'vitest'
import { getTransactionLabel, getTransactionSignedAmount } from './transactions'

describe('transaction utilities', () => {
  it('labels and signs wallet transactions', () => {
    expect(getTransactionLabel('InitialBalance')).toBe('Initial balance')
    expect(getTransactionSignedAmount({
      id: 'transaction-1',
      type: 'SubtractFunds',
      amount: 5,
      currency: 'EUR',
      walletAmount: 5,
      walletCurrency: 'EUR',
      balanceAfter: 10,
      createdAtUtc: '2026-07-02T00:00:00Z',
    })).toBe(-5)
  })
})
