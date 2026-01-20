import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/client'
import type { QuoteDto, MoodDto } from '../api/client'

type Status = 'idle' | 'loading' | 'success' | 'error'

export function QuotesListPage() {
  const [quotes, setQuotes] = useState<QuoteDto[]>([])
  const [moods, setMoods] = useState<MoodDto[]>([])
  const [selectedMoodId, setSelectedMoodId] = useState<number | ''>('')
  const [status, setStatus] = useState<Status>('idle')
  const [error, setError] = useState<string | null>(null)

  const loadData = async (moodId?: number) => {
    setStatus('loading')
    setError(null)
    try {
      const [moodsRes, quotesRes] = await Promise.all([
        api.get<MoodDto[]>('/moods'),
        moodId ? api.get<QuoteDto[]>(`/quotes/mood/${moodId}`) : api.get<QuoteDto[]>('/quotes'),
      ])
      setMoods(moodsRes.data)
      setQuotes(quotesRes.data)
      setStatus('success')
    } catch (err) {
      console.error(err)
      setError('Kunde inte ladda quotes. Försök igen.')
      setStatus('error')
    }
  }

  useEffect(() => {
    loadData()
  }, [])

  const handleMoodFilterChange = (value: string) => {
    const id = value ? Number(value) : ''
    setSelectedMoodId(id)
    void loadData(typeof id === 'number' ? id : undefined)
  }

  return (
    <section className="page">
      <h2>Alla quotes</h2>
      <p>Bläddra bland alla quotes eller filtrera på mood.</p>

      <div className="toolbar">
        <label className="field">
          <span>Filtrera på mood</span>
          <select value={selectedMoodId} onChange={(e) => handleMoodFilterChange(e.target.value)}>
            <option value="">Alla moods</option>
            {moods.map((mood) => (
              <option key={mood.id} value={mood.id}>
                {mood.name}
              </option>
            ))}
          </select>
        </label>

        <Link to="/quotes/create" className="secondary-button">
          + Nytt quote
        </Link>
      </div>

      {status === 'loading' && <p>Laddar quotes...</p>}
      {error && <p className="error-text">{error}</p>}

      {status === 'success' && quotes.length === 0 && <p>Inga quotes hittades.</p>}

      <ul className="quote-list">
        {quotes.map((quote) => (
          <li key={quote.id} className="quote-list-item">
            <Link to={`/quotes/${quote.id}`}>
              <p className="quote-text">“{quote.text}”</p>
              <p className="quote-author">– {quote.author}</p>
              <p className="quote-meta">
                Mood: <strong>{quote.moodName}</strong> ·{' '}
                {quote.categories.length > 0 ? quote.categories.join(', ') : 'Inga kategorier'}
              </p>
            </Link>
          </li>
        ))}
      </ul>
    </section>
  )
}

