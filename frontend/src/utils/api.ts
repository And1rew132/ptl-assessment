import type { Currency } from './walletOptions'

declare global {
  interface Window {
    __PTL_CONFIG__?: {
      apiBaseUrl?: string
    }
  }
}

const DEFAULT_API_BASE_URL = 'http://localhost:5062'
const runtimeApiBaseUrl = typeof window === 'undefined' ? '' : window.__PTL_CONFIG__?.apiBaseUrl?.trim()
const configuredApiBaseUrl = runtimeApiBaseUrl || import.meta.env.VITE_API_BASE_URL?.trim()
const API_BASE_URL = (configuredApiBaseUrl || DEFAULT_API_BASE_URL).replace(/\/+$/, '')

export type BalanceOperation = 'AddFunds' | 'SubtractFunds' | 'ForceSubtractFunds'
export type WalletTransactionType = 'InitialBalance' | BalanceOperation

export interface Wallet {
  id: string
  currency: Currency
  balance: number
}

export interface WalletTransaction {
  id: string
  type: WalletTransactionType
  amount: number
  currency: Currency
  walletAmount: number
  walletCurrency: Currency
  balanceAfter: number
  createdAtUtc: string
}

export interface ExchangeRate {
  rateDate: string
  currency: string
  rateToEuro: number
}

interface ProblemDetails {
  type?: unknown
  title?: unknown
  status?: unknown
  detail?: unknown
  errors?: unknown
}

export interface ApiErrorDetails {
  status: number
  statusText: string
  problem?: ProblemDetails
  body?: string
}

export class ApiError extends Error {
  readonly status: number
  readonly statusText: string
  readonly problem?: ProblemDetails
  readonly body?: string

  constructor(message: string, details: ApiErrorDetails) {
    super(message)
    this.name = 'ApiError'
    this.status = details.status
    this.statusText = details.statusText
    this.problem = details.problem
    this.body = details.body
  }
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null
}

function formatValidationErrors(errors: unknown) {
  if (!isRecord(errors)) {
    return ''
  }

  const messages = Object.values(errors)
    .flatMap((value) => (Array.isArray(value) ? value : [value]))
    .filter((value): value is string => typeof value === 'string' && value.trim().length > 0)

  return messages.join(' ')
}

function formatProblemDetails(problem: ProblemDetails) {
  const detail = typeof problem.detail === 'string' ? problem.detail.trim() : ''
  const title = typeof problem.title === 'string' ? problem.title.trim() : ''
  const validationMessage = formatValidationErrors(problem.errors)

  return detail || validationMessage || title
}

async function getErrorDetails(response: Response) {
  const body = await response.text()
  const fallbackMessage = response.statusText || `Request failed with ${response.status}`

  if (!body) {
    return { message: fallbackMessage }
  }

  try {
    const parsed = JSON.parse(body) as unknown

    if (isRecord(parsed)) {
      return {
        message: formatProblemDetails(parsed) || fallbackMessage,
        problem: parsed as ProblemDetails,
      }
    }
  } catch {
    // Non-JSON error bodies are still useful when upstream services return plain text.
  }

  return { message: body, body }
}

export function getApiErrorMessage(error: unknown, fallback: string) {
  if (error instanceof ApiError && error.message.trim().length > 0) {
    return error.message
  }

  if (error instanceof Error && error.message.trim().length > 0) {
    return error.message
  }

  return fallback
}

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const headers = new Headers(options?.headers)
  headers.set('Accept', 'application/json')

  if (options?.body && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json')
  }

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers,
  })

  if (!response.ok) {
    const errorDetails = await getErrorDetails(response)

    throw new ApiError(errorDetails.message, {
      status: response.status,
      statusText: response.statusText,
      problem: errorDetails.problem,
      body: errorDetails.body,
    })
  }

  if (response.status === 202 || response.status === 204) {
    return undefined as T
  }

  return response.json()
}

export function getWallets() {
  return request<Wallet[]>('/api/wallets')
}

export function createWallet(initialBalance: number, currency: Currency) {
  return request<Wallet>('/api/wallets', {
    method: 'POST',
    body: JSON.stringify({ initialBalance, currency }),
  })
}

export function modifyWalletBalance(walletId: string, amount: number, currency: Currency, operation: BalanceOperation) {
  const query = new URLSearchParams({
    amount: amount.toString(),
    currency,
    operation,
  })

  return request<Wallet>(`/api/wallets/${walletId}/modifybalance?${query.toString()}`, {
    method: 'POST',
  })
}

export function getWalletTransactions(walletId: string) {
  return request<WalletTransaction[]>(`/api/wallets/${walletId}/transactions`)
}

export function getExchangeRates() {
  return request<ExchangeRate[]>('/api/exchange-rates')
}

export function importExchangeRates() {
  return request<void>('/api/exchange-rates/import', {
    method: 'POST',
  })
}
