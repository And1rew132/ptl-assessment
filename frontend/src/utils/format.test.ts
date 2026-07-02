import { describe, expect, it } from 'vitest'
import { formatMoney } from './format'

describe('formatMoney', () => {
  it('formats money with at least two and at most four fraction digits', () => {
    expect(formatMoney(12)).toBe('12.00')
    expect(formatMoney(12.34567)).toBe('12.3457')
  })
})
