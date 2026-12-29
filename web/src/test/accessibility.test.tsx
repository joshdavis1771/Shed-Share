import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router'
import { describe, expect, it, vi } from 'vitest'
import { ApiError } from '../api/client'
import type { DayAvailability } from '../api/types'
import AddItemForm from '../components/AddItemForm'
import AvailabilityCalendar from '../components/AvailabilityCalendar'
import ErrorMessage from '../components/ErrorMessage'
import LendingRecordCard from '../components/LendingRecordCard'
import RegisterPage from '../pages/RegisterPage'
import SignInPage from '../pages/SignInPage'
import { addDays } from '../utils/dates'
import { accessibilityProblems } from './axe'

// Stand-ins for the server, so each screen renders on its own
vi.mock('../api/hooks', () => ({
  useAddItem: () => ({ mutate: vi.fn(), isPending: false, error: null }),
  useRecord: () => ({
    isPending: false,
    isError: false,
    data: { borrowed: 5, returnedOnTime: 3, returnedLate: 1, currentlyOverdue: 1 },
  }),
}))
vi.mock('../auth/AuthContext', () => ({
  useAuth: () => ({ signIn: vi.fn(), register: vi.fn() }),
}))

const states = ['Free', 'Booked', 'Blocked'] as const
const days: DayAvailability[] = Array.from({ length: 45 }, (_, i) => ({
  day: addDays('2027-03-01', i),
  state: states[i % 3],
}))

describe('accessibility (axe)', () => {
  it('sign-in page', async () => {
    const { container } = render(<MemoryRouter><SignInPage /></MemoryRouter>)
    expect(await accessibilityProblems(container)).toEqual([])
  })

  it('register page', async () => {
    const { container } = render(<MemoryRouter><RegisterPage /></MemoryRouter>)
    expect(await accessibilityProblems(container)).toEqual([])
  })

  it('availability calendar, across two months with a selection', async () => {
    const { container } = render(
      <AvailabilityCalendar
        days={days}
        today="2027-03-05"
        selection={{ start: '2027-03-07', end: '2027-03-09' }}
        onDayClick={() => {}}
      />,
    )
    expect(await accessibilityProblems(container)).toEqual([])
  })

  it('add item form', async () => {
    const { container } = render(<AddItemForm groupId={1} categories={['Garden', 'Ladders']} />)
    expect(await accessibilityProblems(container)).toEqual([])
  })

  it('lending record pairs each label with its number', async () => {
    const { container } = render(<LendingRecordCard memberId="ben" name="Ben" />)

    expect(await accessibilityProblems(container)).toEqual([])
    expect(screen.getByText('Late').parentElement).toHaveTextContent('Late1')
    expect(screen.getByText('Overdue now').parentElement).toHaveTextContent('Overdue now1')
  })

  it('error messages', async () => {
    const error = new ApiError(400, {
      title: 'One or more validation errors occurred.',
      errors: { Name: ["'Name' must not be empty."], MaxDays: ['An item can be lent for 1 to 30 days at a time.'] },
    })
    const { container } = render(<ErrorMessage error={error} />)
    expect(await accessibilityProblems(container)).toEqual([])
  })
})
