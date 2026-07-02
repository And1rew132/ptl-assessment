import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import WalletTransactionsTable from './WalletTransactionsTable.vue'

describe('WalletTransactionsTable', () => {
  it('renders transaction history with signed wallet amounts', () => {
    const wrapper = mount(WalletTransactionsTable, {
      props: {
        loading: false,
        transactions: [
          {
            id: 'transaction-1',
            type: 'ForceSubtractFunds',
            amount: 12.5,
            currency: 'USD',
            walletAmount: 10,
            walletCurrency: 'EUR',
            balanceAfter: 90,
            createdAtUtc: '2026-07-02T12:00:00Z',
          },
        ],
      },
    })

    expect(wrapper.text()).toContain('Forced deduction')
    expect(wrapper.text()).toContain('12.50 USD')
    expect(wrapper.text()).toContain('-10.00 EUR')
    expect(wrapper.text()).toContain('90.00 EUR')
  })
})
