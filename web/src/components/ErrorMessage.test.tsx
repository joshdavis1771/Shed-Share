import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { ApiError } from '../api/client'
import ErrorMessage from './ErrorMessage'

describe('ErrorMessage', () => {
  it('shows a ProblemDetails title', () => {
    render(<ErrorMessage error={new ApiError(409, { title: 'Some of those days are already booked.' })} />)

    expect(screen.getByRole('alert')).toHaveTextContent('Some of those days are already booked.')
  })

  it('lists every validation message', () => {
    const error = new ApiError(400, {
      title: 'One or more validation errors occurred.',
      errors: { Name: ["'Name' must not be empty."], MaxDays: ['An item can be lent for 1 to 30 days at a time.'] },
    })
    render(<ErrorMessage error={error} />)
    expect(screen.getAllByRole('listitem')).toHaveLength(2)
  })

  it('shows nothing when there is no error', () => {
    const { container } = render(<ErrorMessage error={null} />)

    expect(container).toBeEmptyDOMElement()
  })
})
