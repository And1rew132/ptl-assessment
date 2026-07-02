import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import WalletTable from './WalletTable.vue'

describe('WalletTable', () => {
  it('renders wallets and emits balance operations', async () => {
    const wallet = { id: 'wallet-1', currency: 'EUR' as const, balance: 12.34567 }
    const wrapper = mount(WalletTable, {
      props: {
        loading: false,
        wallets: [wallet],
      },
    })

    expect(wrapper.text()).toContain('wallet-1')
    expect(wrapper.text()).toContain('EUR')
    expect(wrapper.text()).toContain('12.3457')

    await wrapper.get('[aria-label="View wallet"]').trigger('click')
    await wrapper.get('[aria-label="Add funds"]').trigger('click')
    await wrapper.get('[aria-label="Deduct funds"]').trigger('click')
    await wrapper.get('[aria-label="Force deduct"]').trigger('click')

    expect(wrapper.emitted('view')).toEqual([[wallet]])
    expect(wrapper.emitted('modify')).toEqual([
      [wallet, 'AddFunds'],
      [wallet, 'SubtractFunds'],
      [wallet, 'ForceSubtractFunds'],
    ])
  })
})
