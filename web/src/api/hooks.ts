import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { api, uploadToBlob } from './client'
import type {
  Availability, Booking, BookingDetail, Group, Handover, HandoverKind, Item, LendingRecord,
  Me, Member, NewItem, Photo, UploadLink, WaitlistEntry,
} from './types'

export interface ItemFilters {
  category?: string
  freeFrom?: string
  freeTo?: string
}

function itemsUrl(groupId: number, filters: ItemFilters) {
  const params = new URLSearchParams()
  if (filters.category) params.set('category', filters.category)
  if (filters.freeFrom && filters.freeTo) {
    params.set('freeFrom', filters.freeFrom)
    params.set('freeTo', filters.freeTo)
  }
  const query = params.toString()
  return `/api/groups/${groupId}/items${query ? `?${query}` : ''}`
}

// ---- Queries. Keys start with the thing they belong to, so one invalidate refreshes a whole screen.

export const useMe = () =>
  useQuery({ queryKey: ['me'], queryFn: () => api<Me>('/api/me') })

export const useGroups = () =>
  useQuery({ queryKey: ['groups'], queryFn: () => api<Group[]>('/api/groups') })

export const useGroup = (groupId: number) =>
  useQuery({ queryKey: ['groups', groupId], queryFn: () => api<Group>(`/api/groups/${groupId}`) })

export const useMembers = (groupId: number) =>
  useQuery({ queryKey: ['groups', groupId, 'members'], queryFn: () => api<Member[]>(`/api/groups/${groupId}/members`) })

export const useItems = (groupId: number, filters: ItemFilters = {}) =>
  useQuery({ queryKey: ['groups', groupId, 'items', filters], queryFn: () => api<Item[]>(itemsUrl(groupId, filters)) })

export const useItem = (itemId: number) =>
  useQuery({ queryKey: ['items', itemId], queryFn: () => api<Item>(`/api/items/${itemId}`) })

export const usePhotos = (itemId: number) =>
  useQuery({ queryKey: ['items', itemId, 'photos'], queryFn: () => api<Photo[]>(`/api/items/${itemId}/photos`) })

export const useAvailability = (itemId: number, from: string, to: string) =>
  useQuery({
    queryKey: ['items', itemId, 'availability', from, to],
    queryFn: () => api<Availability>(`/api/items/${itemId}/availability?from=${from}&to=${to}`),
  })

export const useWaitlist = (itemId: number) =>
  useQuery({ queryKey: ['items', itemId, 'waitlist'], queryFn: () => api<WaitlistEntry[]>(`/api/items/${itemId}/waitlist`) })

export const useItemBookings = (itemId: number, enabled: boolean) =>
  useQuery({
    queryKey: ['items', itemId, 'bookings'],
    queryFn: () => api<BookingDetail[]>(`/api/items/${itemId}/bookings`),
    enabled,
  })

export const useBooking = (bookingId: number) =>
  useQuery({ queryKey: ['bookings', bookingId], queryFn: () => api<BookingDetail>(`/api/bookings/${bookingId}`) })

export const useHandovers = (bookingId: number) =>
  useQuery({ queryKey: ['bookings', bookingId, 'handovers'], queryFn: () => api<Handover[]>(`/api/bookings/${bookingId}/handovers`) })

export const useMyBookings = () =>
  useQuery({ queryKey: ['me', 'bookings'], queryFn: () => api<BookingDetail[]>('/api/me/bookings') })
export const useMyLending = () =>
  useQuery({ queryKey: ['me', 'lending'], queryFn: () => api<BookingDetail[]>('/api/me/lending') })

export const useRecord = (memberId: string) =>
  useQuery({ queryKey: ['members', memberId, 'record'], queryFn: () => api<LendingRecord>(`/api/members/${memberId}/record`) })

// ---- Mutations

// After any booking change: my lists, the booking itself and the item's calendar and queue
function useRefreshBookings(itemId?: number) {
  const queryClient = useQueryClient()
  return () =>
    Promise.all([
      queryClient.invalidateQueries({ queryKey: ['me'] }),
      queryClient.invalidateQueries({ queryKey: ['bookings'] }),
      queryClient.invalidateQueries({ queryKey: ['members'] }),
      itemId === undefined ? null : queryClient.invalidateQueries({ queryKey: ['items', itemId] }),
    ])
}

export function useCreateGroup() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (name: string) => api<Group>('/api/groups', { method: 'POST', body: { name } }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['groups'] }),
  })
}

export function useJoinGroup() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (inviteCode: string) => api<Group>('/api/groups/join', { method: 'POST', body: { inviteCode } }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['groups'] }),
  })
}

export function useSetTrusted(groupId: number) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ userId, trusted }: { userId: string; trusted: boolean }) =>
      api(`/api/groups/${groupId}/members/${userId}`, { method: 'PUT', body: { trustedByDefault: trusted } }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['groups', groupId, 'members'] }),
  })
}

export function useAddItem(groupId: number) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (item: NewItem) => api<Item>(`/api/groups/${groupId}/items`, { method: 'POST', body: item }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['groups', groupId, 'items'] }),
  })
}

export function useUploadItemPhoto(itemId: number) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (file: File) => {
      const link = await api<UploadLink>(`/api/items/${itemId}/photos/upload-link`, {
        method: 'POST',
        body: { fileName: file.name },
      })
      await uploadToBlob(link.uploadUrl, file)
      return api<Photo>(`/api/items/${itemId}/photos`, { method: 'POST', body: { blobPath: link.blobPath } })
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['items', itemId, 'photos'] }),
  })
}

export function useToggleBlockedDay(itemId: number) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ day, blocked }: { day: string; blocked: boolean }) =>
      blocked
        ? api(`/api/items/${itemId}/blocked-days/${day}`, { method: 'DELETE' })
        : api(`/api/items/${itemId}/blocked-days`, { method: 'POST', body: { day } }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['items', itemId] }),
  })
}

export function useRequestBooking(itemId: number) {
  const refresh = useRefreshBookings(itemId)
  return useMutation({
    mutationFn: (dates: { startDate: string; endDate: string }) =>
      api<Booking>(`/api/items/${itemId}/bookings`, { method: 'POST', body: dates }),
    onSuccess: refresh,
  })
}

export function useJoinWaitlist(itemId: number) {
  const refresh = useRefreshBookings(itemId)
  return useMutation({
    mutationFn: (dates: { startDate: string; endDate: string }) =>
      api<WaitlistEntry>(`/api/items/${itemId}/waitlist`, { method: 'POST', body: dates }),
    onSuccess: refresh,
  })
}

export function useLeaveWaitlist(itemId: number) {
  const refresh = useRefreshBookings(itemId)
  return useMutation({
    mutationFn: () => api(`/api/items/${itemId}/waitlist`, { method: 'DELETE' }),
    onSuccess: refresh,
  })
}

export function useClaimOffer(itemId: number) {
  const refresh = useRefreshBookings(itemId)
  return useMutation({
    mutationFn: () => api<Booking>(`/api/items/${itemId}/waitlist/claim`, { method: 'POST' }),
    onSuccess: refresh,
  })
}
export function useBookingAction(bookingId: number, itemId?: number) {
  const refresh = useRefreshBookings(itemId)
  return useMutation({
    mutationFn: (action: 'approve' | 'decline' | 'cancel') =>
      api<Booking>(`/api/bookings/${bookingId}/${action}`, { method: 'POST' }),
    onSuccess: refresh,
  })
}

export function useConfirmHandover(bookingId: number, itemId?: number) {
  const refresh = useRefreshBookings(itemId)
  return useMutation({
    mutationFn: async ({ kind, note, photo }: { kind: HandoverKind; note: string; photo: File | null }) => {
      let photoBlobPath: string | null = null
      if (photo) {
        const link = await api<UploadLink>(`/api/bookings/${bookingId}/handover/upload-link`, {
          method: 'POST',
          body: { fileName: photo.name },
        })
        await uploadToBlob(link.uploadUrl, photo)
        photoBlobPath = link.blobPath
      }
      return api<Handover>(`/api/bookings/${bookingId}/handover`, {
        method: 'POST',
        body: { kind, note: note || null, photoBlobPath },
      })
    },
    onSuccess: refresh,
  })
}

export function useExtendBooking(bookingId: number, itemId?: number) {
  const refresh = useRefreshBookings(itemId)
  return useMutation({
    mutationFn: (newEndDate: string) =>
      api<Booking>(`/api/bookings/${bookingId}/extend`, { method: 'POST', body: { newEndDate } }),
    onSuccess: refresh,
  })
}
