import { type FormEvent, useEffect, useState } from 'react'
import {
  type Listing,
  createListing,
  fetchHealth,
  fetchListings,
  removeListing,
} from './api/listings'
import './App.css'

function formatPrice(price: number, currency: string): string {
  try {
    return new Intl.NumberFormat(undefined, {
      style: 'currency',
      currency,
    }).format(price)
  } catch {
    return `${price.toFixed(2)} ${currency}`
  }
}

export default function App() {
  const [health, setHealth] = useState<string>('checking...')
  const [listings, setListings] = useState<Listing[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [price, setPrice] = useState('')
  const [currency, setCurrency] = useState('EUR')
  const [submitting, setSubmitting] = useState(false)
  const [removingId, setRemovingId] = useState<string | null>(null)

  useEffect(() => {
    const controller = new AbortController()

    async function loadInitial() {
      setLoading(true)
      setError(null)
      try {
        const [healthStatus, items] = await Promise.all([
          fetchHealth(controller.signal).catch(() => 'Unavailable'),
          fetchListings(controller.signal),
        ])
        setHealth(healthStatus)
        setListings(items)
      } catch (err) {
        if (controller.signal.aborted) return
        setHealth('Unavailable')
        setError(err instanceof Error ? err.message : 'Failed to load listings.')
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false)
        }
      }
    }

    void loadInitial()
    return () => controller.abort()
  }, [])

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)

    const parsedPrice = Number(price)
    if (!Number.isFinite(parsedPrice) || parsedPrice <= 0) {
      setError('Enter a price greater than zero.')
      return
    }

    setSubmitting(true)
    try {
      const created = await createListing({
        title,
        description,
        price: parsedPrice,
        currency,
      })
      setListings((prev) => [created, ...prev])
      setTitle('')
      setDescription('')
      setPrice('')
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to create listing.')
    } finally {
      setSubmitting(false)
    }
  }

  async function handleRemove(id: string) {
    setError(null)
    setRemovingId(id)
    try {
      await removeListing(id)
      setListings((prev) => prev.filter((item) => item.id !== id))
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to remove listing.')
    } finally {
      setRemovingId(null)
    }
  }

  const isHealthy = health === 'Healthy'

  return (
    <div className="page">
      <header className="header">
        <div>
          <h1>HandMe</h1>
          <p className="subtitle">Peer-to-peer marketplace — Slice 2 (Listings)</p>
        </div>
        <span className={`badge ${isHealthy ? 'badge-ok' : 'badge-warn'}`}>
          API: {health}
        </span>
      </header>

      {error && (
        <div className="alert" role="alert">
          {error}
        </div>
      )}

      <main className="layout">
        <section className="card">
          <h2>Sell an item</h2>
          <form className="form" onSubmit={handleSubmit}>
            <label>
              Title
              <input
                type="text"
                value={title}
                onChange={(e) => setTitle(e.target.value)}
                placeholder="e.g. Vintage denim jacket"
                maxLength={120}
                required
              />
            </label>

            <label>
              Description
              <textarea
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                placeholder="Condition, size, notes for buyers..."
                rows={4}
                maxLength={2000}
                required
              />
            </label>

            <div className="row">
              <label className="grow">
                Price
                <input
                  type="number"
                  step="0.01"
                  min="0.01"
                  value={price}
                  onChange={(e) => setPrice(e.target.value)}
                  placeholder="25.00"
                  required
                />
              </label>

              <label>
                Currency
                <select
                  value={currency}
                  onChange={(e) => setCurrency(e.target.value)}
                >
                  <option value="EUR">EUR</option>
                  <option value="USD">USD</option>
                  <option value="GBP">GBP</option>
                </select>
              </label>
            </div>

            <button type="submit" className="btn-primary" disabled={submitting}>
              {submitting ? 'Publishing...' : 'Publish listing'}
            </button>
          </form>
        </section>

        <section>
          <div className="section-header">
            <h2>Active listings</h2>
            <span className="count">{listings.length}</span>
          </div>

          {loading ? (
            <p className="muted">Loading listings...</p>
          ) : listings.length === 0 ? (
            <p className="muted card">No listings yet. Create your first item on the left.</p>
          ) : (
            <ul className="listing-grid">
              {listings.map((item) => (
                <li key={item.id} className="card listing-card">
                  <div className="listing-top">
                    <h3>{item.title}</h3>
                    <span className="price">{formatPrice(item.price, item.currency)}</span>
                  </div>
                  <p className="listing-desc">{item.description}</p>
                  <div className="listing-footer">
                    <span className="muted small">
                      {item.status} · {new Date(item.createdAtUtc).toLocaleString()}
                    </span>
                    <button
                      type="button"
                      className="btn-danger"
                      onClick={() => void handleRemove(item.id)}
                      disabled={removingId === item.id}
                    >
                      {removingId === item.id ? 'Removing...' : 'Remove'}
                    </button>
                  </div>
                </li>
              ))}
            </ul>
          )}
        </section>
      </main>
    </div>
  )
}
