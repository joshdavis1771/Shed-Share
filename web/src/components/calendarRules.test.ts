import { describe, expect, it } from 'vitest'
import type { DayAvailability } from '../api/types'
import { nextSelection, rangeState } from './calendarRules'

const days: DayAvailability[] = [
  { day: '2027-03-01', state: 'Free' },
  { day: '2027-03-02', state: 'Free' },
  { day: '2027-03-03', state: 'Booked' },
  { day: '2027-03-04', state: 'Blocked' },
  { day: '2027-03-05', state: 'Free' },
]

describe('nextSelection', () => {
  const none = { start: null, end: null }

  it('picks the pick-up day first, then the return day', () => {
    const first = nextSelection(none, '2027-03-01', 3)
    expect(first).toEqual({ start: '2027-03-01', end: null })
    expect(nextSelection(first, '2027-03-03', 3)).toEqual({ start: '2027-03-01', end: '2027-03-03' })
  })

  it('starts again when the second click is earlier or too far away', () => {
    const first = { start: '2027-03-05', end: null }
    expect(nextSelection(first, '2027-03-02', 3)).toEqual({ start: '2027-03-02', end: null })
    expect(nextSelection(first, '2027-03-09', 3)).toEqual({ start: '2027-03-09', end: null })
  })

  it('starts again after a full selection', () => {
    expect(nextSelection({ start: '2027-03-01', end: '2027-03-02' }, '2027-03-05', 3))
      .toEqual({ start: '2027-03-05', end: null })
  })
})

describe('rangeState', () => {
  it('is free when every day away is free', () => {
    expect(rangeState(days, '2027-03-01', '2027-03-03')).toBe('Free') // returned on the booked day's morning
  })

  it('is booked when a booked day is inside', () => {
    expect(rangeState(days, '2027-03-02', '2027-03-04')).toBe('Booked')
  })

  it('is blocked when a blocked day is inside', () => {
    expect(rangeState(days, '2027-03-02', '2027-03-05')).toBe('Blocked')
  })
})
