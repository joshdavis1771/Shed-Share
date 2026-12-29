// The shapes the API sends back. Dates are 'YYYY-MM-DD' strings.

export type BookingStatus = 'Requested' | 'Approved' | 'Declined' | 'PickedUp' | 'Returned' | 'Cancelled' | 'Overdue'
export type DayState = 'Free' | 'Booked' | 'Blocked'
export type HandoverKind = 'PickUp' | 'Return'
export type MembershipRole = 'Admin' | 'Member'

export interface Me {
  id: string
  email: string
  displayName: string
}

export interface Group {
  id: number
  name: string
  inviteCode: string
}

export interface Member {
  userId: string
  displayName: string
  role: MembershipRole
  trustedByDefault: boolean
}

export interface NewItem {
  name: string
  category: string
  notes: string | null
  maxDays: number
  autoApprove: boolean
}

export interface Item extends NewItem {
  id: number
  groupId: number
  ownerId: string
}

export interface Photo {
  id: number
  url: string
}

export interface UploadLink {
  blobPath: string
  uploadUrl: string
  expiresAt: string
}

export interface DayAvailability {
  day: string
  state: DayState
}

export interface Availability {
  itemId: number
  days: DayAvailability[]
}

export interface Booking {
  id: number
  itemId: number
  borrowerId: string
  startDate: string
  endDate: string
  status: BookingStatus
  returnedAt: string | null
}

export interface BookingDetail extends Booking {
  itemName: string
  ownerId: string
  borrowerName: string
}

export interface Handover {
  id: number
  bookingId: number
  kind: HandoverKind
  note: string | null
  photoUrl: string | null
  ownerConfirmed: boolean
  borrowerConfirmed: boolean
  isComplete: boolean
}

export interface WaitlistEntry {
  id: number
  itemId: number
  userId: string
  startDate: string
  endDate: string
  position: number
  offerExpiresAt: string | null
  hasLiveOffer: boolean
}

export interface LendingRecord {
  memberId: string
  borrowed: number
  returnedOnTime: number
  returnedLate: number
  currentlyOverdue: number
}

export interface ProblemDetails {
  title?: string
  status?: number
  detail?: string
  errors?: Record<string, string[]>
}
