import type { DayAvailability, DayState } from '../api/types'
import { formatDay, monthLabel, weekdayIndex } from '../utils/dates'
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

export default function AvailabilityCalendar({ days, today, selection, onDayClick }: Props) {
  return (
    <div className={styles.calendar}>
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
                  className={className}
                  disabled={isPast || !onDayClick}
                  aria-pressed={isStart || isEnd || inRange}
                  aria-label={`${formatDay(day)}, ${STATE_LABEL[state]}${isStart ? ', pick-up day' : ''}${isEnd ? ', return day' : ''}`}
                  onClick={() => onDayClick?.(day, state)}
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
