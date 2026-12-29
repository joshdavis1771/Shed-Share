import type { DayAvailability, DayState } from '../api/types'
import { addDays, daysBetween } from '../utils/dates'

export interface Selection {
  start: string | null
  end: string | null
}

// First click: the pick-up day. Second click: the return day, if it's later and within the limit.
// Any other click starts again from that day.
export function nextSelection(current: Selection, day: string, maxDays: number): Selection {
  const { start, end } = current
  if (start && !end && day > start && daysBetween(start, day) <= maxDays) {
    return { start, end: day }
  }
  return { start: day, end: null }
}

// The worst state of the days the item would be away. The return day isn't counted,
// because it comes back that morning.
export function rangeState(days: DayAvailability[], start: string, end: string): DayState {
  const states = new Map(days.map((d) => [d.day, d.state]))
  let worst: DayState = 'Free'

  for (let day = start; day < end; day = addDays(day, 1)) {
    const state = states.get(day) ?? 'Free'
    if (state === 'Blocked') return 'Blocked'
    if (state === 'Booked') worst = 'Booked'
  }

  return worst
}
