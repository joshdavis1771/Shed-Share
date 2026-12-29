import { describe, expect, it } from 'vitest'
import { addDays, daysBetween, formatDay, weekdayIndex } from './dates'

describe('dates', () => {
  it('adds days across months and years', () => {
    expect(addDays('2027-02-27', 2)).toBe('2027-03-01')
    expect(addDays('2026-12-31', 1)).toBe('2027-01-01')
    expect(addDays('2027-03-01', -1)).toBe('2027-02-28')
  })

  it('counts the days between two dates', () => {
    expect(daysBetween('2027-03-01', '2027-03-04')).toBe(3)
  })

  it('treats Monday as the first day of the week', () => {
    expect(weekdayIndex('2027-03-01')).toBe(0) // a Monday
    expect(weekdayIndex('2027-03-07')).toBe(6) // a Sunday
  })

  it('formats a day the New Zealand way', () => {
    expect(formatDay('2027-03-02')).toBe('2 Mar')
  })
})
