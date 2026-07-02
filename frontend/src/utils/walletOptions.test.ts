import { describe, expect, it } from 'vitest'
import { currencyOptions, operationOptions } from './walletOptions'

describe('walletOptions', () => {
  it('exposes supported currencies and balance operations', () => {
    expect(currencyOptions).toContain('EUR')
    expect(currencyOptions).toContain('USD')
    expect(operationOptions.map((option) => option.value)).toEqual([
      'AddFunds',
      'SubtractFunds',
      'ForceSubtractFunds',
    ])
  })
})
