// Dates travel as 'YYYY-MM-DD'. The maths is done in UTC so time zones can't shift a day.

const toDate = (day: string) => new Date(`${day}T00:00:00Z`)

export function addDays(day: string, amount: number): string {
  const date = toDate(day)
  date.setUTCDate(date.getUTCDate() + amount)
  return date.toISOString().slice(0, 10)
}

export function daysBetween(start: string, end: string): number {
  return Math.round((toDate(end).getTime() - toDate(start).getTime()) / 86_400_000)
}

// Today on this device, which is the user's own calendar day
export function todayLocal(): string {
  const now = new Date()
  const month = String(now.getMonth() + 1).padStart(2, '0')
  const day = String(now.getDate()).padStart(2, '0')
  return `${now.getFullYear()}-${month}-${day}`
}

// Monday = 0 ... Sunday = 6
export function weekdayIndex(day: string): number {
  return (toDate(day).getUTCDay() + 6) % 7
}

export function formatDay(day: string): string {
  return toDate(day).toLocaleDateString('en-NZ', { day: 'numeric', month: 'short', timeZone: 'UTC' })
}

export function monthLabel(day: string): string {
  return toDate(day).toLocaleDateString('en-NZ', { month: 'long', year: 'numeric', timeZone: 'UTC' })
}
