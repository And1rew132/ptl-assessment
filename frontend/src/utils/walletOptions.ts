import type { BalanceOperation } from './api'

const currencyValues = ['EUR', 'USD', 'GBP', 'JPY', 'CHF', 'CAD', 'AUD', 'SEK', 'NOK', 'DKK'] as const

export type Currency = (typeof currencyValues)[number]
export const currencyOptions: Currency[] = [...currencyValues]

export const operationOptions: { label: string; value: BalanceOperation }[] = [
  { label: 'Add funds', value: 'AddFunds' },
  { label: 'Deduct funds', value: 'SubtractFunds' },
  { label: 'Force deduct', value: 'ForceSubtractFunds' },
]
