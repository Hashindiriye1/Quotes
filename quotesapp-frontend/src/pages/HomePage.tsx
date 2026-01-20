import { useEffect, useState } from 'react'
import { api } from '../api/client'
import type { MoodDto, QuoteDto } from '../api/client'

type Status = 'idle' | 'loading' | 'success' | 'error'

export function HomePage() {
  const [moods, setMoods] = useState<MoodDto[]>([])
  const [selectedMoodId, setSelectedMoodId] = useState<number | ''>('')
  const [randomQuote, setRandomQuote] = useState<QuoteDto | null>(null)
  const [status, setStatus] = useState<Status>('idle')
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const loadMoods = async () => {
      setStatus('loading')
      setError(null)
      try {
        const response = await api.get<MoodDto[]>('/moods')
        setMoods(response.data)
        setStatus('success')
      } catch (err) {
        console.error(err)
        setError('Kunde inte ladda moods. Försök igen senare.')
        setStatus('error')
      }
    }

    loadMoods()
  }, [])

  const handleGetQuote = async () => {
    if (!selectedMoodId) return
    setStatus('loading')
    setError(null)
    setRandomQuote(null)

    try {
      const response = await api.get<QuoteDto[]>(`/quotes/mood/${selectedMoodId}`)
      const quotes = response.data
      if (quotes.length === 0) {
        setError('Inga quotes hittades för denna mood ännu.')
        setStatus('success')
        return
      }
      const random = quotes[Math.floor(Math.random() * quotes.length)]
      setRandomQuote(random)
      setStatus('success')
    } catch (err) {
      console.error(err)
      setError('Kunde inte hämta quotes. Försök igen.')
      setStatus('error')
    }
  }

  return (
    <section className="page">
      <h2>Hur känner du dig idag?</h2>
      <p>Välj en mood så får du ett quote som passar just din känsla.</p>

      <div className="card">
        <label className="field">
          <span>Välj mood</span>
          <select
            value={selectedMoodId}
            onChange={(e) => setSelectedMoodId(e.target.value ? Number(e.target.value) : '')}
          >
            <option value="">Välj...</option>
            {moods.map((mood) => (
              <option key={mood.id} value={mood.id}>
                {mood.name}
              </option>
            ))}
          </select>
        </label>

        <button
          className="primary-button"
          onClick={handleGetQuote}
          disabled={status === 'loading' || !selectedMoodId}
        >
          {status === 'loading' ? 'Hämtar quote...' : 'Ge mig ett quote'}
        </button>

        {error && <p className="error-text">{error}</p>}

        {randomQuote && (
          <div className="quote-box">
            <p className="quote-text">“{randomQuote.text}”</p>
            <p className="quote-author">– {randomQuote.author}</p>
            <p className="quote-meta">
              Mood: <strong>{randomQuote.moodName}</strong> · Kategorier:{' '}
              {randomQuote.categories.length > 0 ? randomQuote.categories.join(', ') : 'Inga kategorier'}
            </p>
          </div>
        )}
      </div>
    </section>
  )
}

