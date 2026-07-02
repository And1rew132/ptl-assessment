import type { WalletTransaction, WalletTransactionType } from './api'

const transactionLabels: Record<WalletTransactionType, string> = {
  InitialBalance: 'Initial balance',
  AddFunds: 'Added funds',
  SubtractFunds: 'Deducted funds',
  ForceSubtractFunds: 'Forced deduction',
}

const negativeTypes = new Set<WalletTransactionType>(['SubtractFunds', 'ForceSubtractFunds'])

export function getTransactionLabel(type: WalletTransactionType) {
  return transactionLabels[type]
}

export function getTransactionSignedAmount(transaction: WalletTransaction) {
  return negativeTypes.has(transaction.type) ? -transaction.walletAmount : transaction.walletAmount
}

export function formatTransactionDate(value: string) {
  return new Intl.DateTimeFormat(undefined, {
    dateStyle: 'medium',
    timeStyle: 'short',
  }).format(new Date(value))
}
