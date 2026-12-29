import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import type { DayAvailability } from '../api/types'
import { addDays } from '../utils/dates'
import AvailabilityCalendar from './AvailabilityCalendar'

const days: DayAvailability[] = [
  { day: '2027-03-01', state: 'Free' },
  { day: '2027-03-02', state: 'Booked' },
  { day: '2027-03-03', state: 'Blocked' },
  { day: '2027-03-04', state: 'Free' },
]

const march: DayAvailability[] = Array.from({ length: 31 }, (_, i) => ({
  day: addDays('2027-03-01', i),
  state: 'Free' as const,
}))

describe('AvailabilityCalendar', () => {
  it('labels every day with its state for screen readers', () => {
    render(<AvailabilityCalendar days={days} today="2027-03-01" onDayClick={() => {}} />)

    expect(screen.getByRole('button', { name: '1 Mar, free' })).toBeInTheDocument()
    expect(screen.getByRole('button', { name: '2 Mar, booked' })).toBeInTheDocument()
    expect(screen.getByRole('button', { name: '3 Mar, not available' })).toBeInTheDocument()
  })

  it("won't let you pick a day that's gone", () => {
    render(<AvailabilityCalendar days={days} today="2027-03-02" onDayClick={() => {}} />)

    expect(screen.getByRole('button', { name: '1 Mar, free' })).toBeDisabled()
    expect(screen.getByRole('button', { name: '4 Mar, free' })).toBeEnabled()
  })

  it('reports the day and its state when clicked', async () => {
    const onDayClick = vi.fn()
    render(<AvailabilityCalendar days={days} today="2027-03-01" onDayClick={onDayClick} />)

    await userEvent.setup().click(screen.getByRole('button', { name: '2 Mar, booked' }))

    expect(onDayClick).toHaveBeenCalledWith('2027-03-02', 'Booked')
  })

  it('marks the chosen days', () => {
    render(
      <AvailabilityCalendar days={days} today="2027-03-01" onDayClick={() => {}} selection={{ start: '2027-03-01', end: '2027-03-04' }} />,
    )

    expect(screen.getByRole('button', { name: '1 Mar, free, pick-up day' })).toHaveAttribute('aria-pressed', 'true')
    expect(screen.getByRole('button', { name: '4 Mar, free, return day' })).toHaveAttribute('aria-pressed', 'true')
  })

  it('keeps only one day in the Tab order', () => {
    render(<AvailabilityCalendar days={march} today="2027-03-01" onDayClick={() => {}} />)

    const tabStops = screen.getAllByRole('button').filter((button) => button.tabIndex === 0)
    expect(tabStops).toHaveLength(1)
  })

  it('moves between days with the arrow keys', async () => {
    const user = userEvent.setup()
    render(<AvailabilityCalendar days={march} today="2027-03-01" onDayClick={() => {}} />)

    await user.tab()
    expect(screen.getByRole('button', { name: '1 Mar, free' })).toHaveFocus()

    await user.keyboard('{ArrowRight}')
    expect(screen.getByRole('button', { name: '2 Mar, free' })).toHaveFocus()

    await user.keyboard('{ArrowDown}')
    expect(screen.getByRole('button', { name: '9 Mar, free' })).toHaveFocus()

    await user.keyboard('{End}')
    expect(screen.getByRole('button', { name: '14 Mar, free' })).toHaveFocus() // the Sunday
  })

  it("won't move into the past", async () => {
    const user = userEvent.setup()
    render(<AvailabilityCalendar days={march} today="2027-03-10" onDayClick={() => {}} />)

    await user.tab()
    await user.keyboard('{ArrowUp}')

    expect(screen.getByRole('button', { name: '10 Mar, free' })).toHaveFocus()
  })

  it('picks a day with Enter', async () => {
    const user = userEvent.setup()
    const onDayClick = vi.fn()
    render(<AvailabilityCalendar days={march} today="2027-03-01" onDayClick={onDayClick} />)

    await user.tab()
    await user.keyboard('{ArrowRight}{Enter}')

    expect(onDayClick).toHaveBeenCalledWith('2027-03-02', 'Free')
  })
})
