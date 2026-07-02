import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import ExchangeRatesTable from './ExchangeRatesTable.vue'

describe('ExchangeRatesTable', () => {
  it('renders exchange rates', () => {
    const wrapper = mount(ExchangeRatesTable, {
      props: {
        loading: false,
        rates: [{ rateDate: '2026-07-02', currency: 'USD', rateToEuro: 1.1399 }],
      },
    })

    expect(wrapper.text()).toContain('USD')
    expect(wrapper.text()).toContain('1.1399')
  })
})
