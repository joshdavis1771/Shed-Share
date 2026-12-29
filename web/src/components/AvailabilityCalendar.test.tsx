import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import type { DayAvailability } from '../api/types'
import AvailabilityCalendar from './AvailabilityCalendar'

const days: DayAvailability[] = [
  { day: '2027-03-01', state: 'Free' },
  { day: '2027-03-02', state: 'Booked' },
  { day: '2027-03-03', state: 'Blocked' },
  { day: '2027-03-04', state: 'Free' },
]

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
})
