export interface Listing {
  id: string
  title: string
  description: string
  price: number
  currency: string
  status: string
  createdAtUtc: string
  updatedAtUtc: string
}

export interface CreateListingRequest {
  title: string
  description: string
  price: number
  currency: string
}

interface ProblemDetails {
  title?: string
  detail?: string
}

async function readErrorMessage(response: Response): Promise<string> {
  try {
    const problem = (await response.json()) as ProblemDetails
    if (problem.detail) return problem.detail
    if (problem.title) return problem.title
  } catch {
    // Fallback to HTTP status text when response body isn't JSON.
  }
  return `Request failed (${response.status} ${response.statusText})`
}

export async function fetchHealth(signal?: AbortSignal): Promise<string> {
  const response = await fetch('/health', { signal })
  if (!response.ok) {
    throw new Error(`Unhealthy (${response.status})`)
  }
  return (await response.text()).trim()
}

export async function fetchListings(signal?: AbortSignal): Promise<Listing[]> {
  const response = await fetch('/api/listings', { signal })
  if (!response.ok) {
    throw new Error(await readErrorMessage(response))
  }
  return (await response.json()) as Listing[]
}

export async function createListing(request: CreateListingRequest): Promise<Listing> {
  const response = await fetch('/api/listings', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(request),
  })
  if (!response.ok) {
    throw new Error(await readErrorMessage(response))
  }
  return (await response.json()) as Listing
}

export async function removeListing(id: string): Promise<void> {
  const response = await fetch(`/api/listings/${encodeURIComponent(id)}`, {
    method: 'DELETE',
  })
  if (!response.ok) {
    throw new Error(await readErrorMessage(response))
  }
}
