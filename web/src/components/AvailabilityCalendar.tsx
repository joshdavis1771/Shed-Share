import { useId, useRef, useState, type KeyboardEvent } from 'react'
import type { DayAvailability, DayState } from '../api/types'
import { addDays, formatDay, monthLabel, weekdayIndex } from '../utils/dates'
import type { Selection } from './calendarRules'
import styles from './AvailabilityCalendar.module.css'

interface Props {
  days: DayAvailability[]
  today: string
  selection?: Selection
  onDayClick?: (day: string, state: DayState) => void
}

const WEEKDAYS = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun']
const STATE_LABEL: Record<DayState, string> = { Free: 'free', Booked: 'booked', Blocked: 'not available' }
// Where each key moves the focus to
const MOVES: Record<string, (day: string) => string> = {
  ArrowLeft: (day) => addDays(day, -1),
  ArrowRight: (day) => addDays(day, 1),
  ArrowUp: (day) => addDays(day, -7),
  ArrowDown: (day) => addDays(day, 7),
  Home: (day) => addDays(day, -weekdayIndex(day)),
  End: (day) => addDays(day, 6 - weekdayIndex(day)),
}

export default function AvailabilityCalendar({ days, today, selection, onDayClick }: Props) {
  const container = useRef<HTMLDivElement>(null)
  const hintId = useId()
  const [focusDay, setFocusDay] = useState<string | null>(null)

  // A day you can move to: shown, and not in the past
  const isOpen = (day: string | null | undefined): day is string =>
    !!day && day >= today && days.some((d) => d.day === day)

  // Only one day is in the Tab order: the last one focused, else the pick-up day, else the first open day
  const start = selection?.start
  const tabDay = isOpen(focusDay) ? focusDay : isOpen(start) ? start : days.find((d) => d.day >= today)?.day

  function onKeyDown(event: KeyboardEvent<HTMLButtonElement>, day: string) {
    const move = MOVES[event.key]
    if (!move) return
    event.preventDefault() // stop the arrow keys scrolling the page
    const target = move(day)
    if (!isOpen(target)) return
    setFocusDay(target)
    container.current?.querySelector<HTMLButtonElement>(`[data-day="${target}"]`)?.focus()
  }

  return (
    <div ref={container} className={styles.calendar} role="group" aria-label="Availability" aria-describedby={hintId}>
      <p id={hintId} className="visually-hidden">
        Use the arrow keys to move between days, and Enter to choose one.
      </p>

      {groupByMonth(days).map(([label, monthDays]) => (
        <section key={label} aria-label={label}>
          <h3 className={styles.monthName}>{label}</h3>
          <div className={styles.grid}>
            {WEEKDAYS.map((weekday) => (
              <div key={weekday} className={styles.weekday} aria-hidden="true">{weekday}</div>
            ))}

            {/* Empty cells so the 1st lands under the right weekday */}
            {Array.from({ length: weekdayIndex(monthDays[0].day) }, (_, i) => <div key={`gap-${i}`} />)}

            {monthDays.map(({ day, state }) => {
              const isPast = day < today
              const isStart = day === selection?.start
              const isEnd = day === selection?.end
              const inRange = !!selection?.start && !!selection.end && day > selection.start && day < selection.end
              const className = [
                styles.day,
                styles[state.toLowerCase()],
                isPast && styles.past,
                (isStart || isEnd) && styles.selected,
                inRange && styles.inRange,
              ].filter(Boolean).join(' ')

              return (
                <button
                  key={day}
                  type="button"
                  data-day={day}
                  tabIndex={day === tabDay ? 0 : -1}
                  className={className}
                  disabled={isPast || !onDayClick}
                  aria-pressed={isStart || isEnd || inRange}
                  aria-label={`${formatDay(day)}, ${STATE_LABEL[state]}${isStart ? ', pick-up day' : ''}${isEnd ? ', return day' : ''}`}
                  onClick={() => onDayClick?.(day, state)}
                  onFocus={() => setFocusDay(day)}
                  onKeyDown={(event) => onKeyDown(event, day)}
                >
                  {Number(day.slice(8))}
                </button>
              )
            })}
          </div>
        </section>
      ))}

      <p className={styles.legend} aria-hidden="true">
        <span className={`${styles.key} ${styles.free}`} /> Free
        <span className={`${styles.key} ${styles.booked}`} /> Booked
        <span className={`${styles.key} ${styles.blocked}`} /> Not available
        <span className={`${styles.key} ${styles.selected}`} /> Your days
      </p>
    </div>
  )
}

function groupByMonth(days: DayAvailability[]): [string, DayAvailability[]][] {
  const months = new Map<string, DayAvailability[]>()
  for (const d of days) {
    const label = monthLabel(d.day)
    months.set(label, [...(months.get(label) ?? []), d])
  }
  return [...months.entries()]
}
