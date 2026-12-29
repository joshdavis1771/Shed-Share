import type { BookingStatus } from '../api/types'

export function statusLabel(status: BookingStatus): string {
  return status === 'PickedUp' ? 'Picked up' : status
}
