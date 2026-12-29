import { useEffect } from 'react'

// Sets the browser tab title, which is also the first thing a screen reader reads on a new page
export function usePageTitle(title: string | undefined) {
  useEffect(() => {
    document.title = title ? `${title} · Shed Share` : 'Shed Share'
  }, [title])
}
