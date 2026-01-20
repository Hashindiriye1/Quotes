import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { api } from '../api/client'
import type { QuoteDto, MoodDto, CategoryDto, CreateQuoteDto } from '../api/client'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'

const quoteSchema = z.object({
  text: z.string().min(5, 'Texten måste vara minst 5 tecken').max(1000, 'Max 1000 tecken'),
  author: z.string().min(1, 'Författare är obligatoriskt').max(200, 'Max 200 tecken'),
  moodId: z.coerce.number().min(1, 'Välj en mood'),
  categoryIds: z.array(z.number()).optional(),
})

type QuoteFormValues = z.infer<typeof quoteSchema>

type Status = 'idle' | 'loading' | 'success' | 'error'

export function QuoteDetailPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const [quote, setQuote] = useState<QuoteDto | null>(null)
  const [moods, setMoods] = useState<MoodDto[]>([])
  const [categories, setCategories] = useState<CategoryDto[]>([])
  const [status, setStatus] = useState<Status>('idle')
  const [error, setError] = useState<string | null>(null)
  const [deleteStatus, setDeleteStatus] = useState<Status>('idle')

  const {
    register,
    handleSubmit,
    setValue,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<QuoteFormValues>({
    resolver: zodResolver(quoteSchema),
  })

  const selectedCategoryIds = watch('categoryIds') ?? []

  useEffect(() => {
    const loadData = async () => {
      if (!id) return
      setStatus('loading')
      setError(null)
      try {
        const [quoteRes, moodRes, categoryRes] = await Promise.all([
          api.get<QuoteDto>(`/quotes/${id}`),
          api.get<MoodDto[]>('/moods'),
          api.get<CategoryDto[]>('/categories'),
        ])
        setQuote(quoteRes.data)
        setMoods(moodRes.data)
        setCategories(categoryRes.data)

        // Initiera formuläret med befintliga värden
        setValue('text', quoteRes.data.text)
        setValue('author', quoteRes.data.author)
        setValue('moodId', quoteRes.data.moodId)
        const initialCategoryIds = categoryRes.data
          .filter((c) => quoteRes.data.categories.includes(c.name))
          .map((c) => c.id)
        setValue('categoryIds', initialCategoryIds)

        setStatus('success')
      } catch (err) {
        console.error(err)
        setError('Kunde inte ladda quote-detaljer.')
        setStatus('error')
      }
    }

    void loadData()
  }, [id, setValue])

  const onSubmit = async (values: QuoteFormValues) => {
    if (!id) return
    setStatus('loading')
    setError(null)
    try {
      const payload: CreateQuoteDto = {
        text: values.text,
        author: values.author,
        moodId: values.moodId,
        categoryIds: values.categoryIds ?? [],
      }
      const response = await api.put<QuoteDto>(`/quotes/${id}`, payload)
      setQuote(response.data)
      setStatus('success')
    } catch (err) {
      console.error(err)
      setError('Kunde inte uppdatera quote.')
      setStatus('error')
    }
  }

  const handleDelete = async () => {
    if (!id) return
    if (!confirm('Är du säker på att du vill radera detta quote?')) return
    setDeleteStatus('loading')
    setError(null)
    try {
      await api.delete(`/quotes/${id}`)
      setDeleteStatus('success')
      navigate('/quotes')
    } catch (err) {
      console.error(err)
      setError('Kunde inte radera quote.')
      setDeleteStatus('error')
    }
  }

  if (status === 'loading' && !quote) {
    return (
      <section className="page">
        <p>Laddar quote...</p>
      </section>
    )
  }

  if (status === 'error' && !quote) {
    return (
      <section className="page">
        <p className="error-text">{error}</p>
      </section>
    )
  }

  if (!quote) {
    return (
      <section className="page">
        <p>Quote hittades inte.</p>
      </section>
    )
  }

  return (
    <section className="page">
      <h2>Quote-detalj &amp; redigering</h2>

      {error && <p className="error-text">{error}</p>}

      <div className="card">
        <form onSubmit={handleSubmit(onSubmit)} className="form">
          <label className="field">
            <span>Text</span>
            <textarea rows={4} {...register('text')} />
            {errors.text && <span className="field-error">{errors.text.message}</span>}
          </label>

          <label className="field">
            <span>Författare</span>
            <input type="text" {...register('author')} />
            {errors.author && <span className="field-error">{errors.author.message}</span>}
          </label>

          <label className="field">
            <span>Mood</span>
            <select {...register('moodId', { valueAsNumber: true })}>
              <option value="">Välj mood</option>
              {moods.map((mood) => (
                <option key={mood.id} value={mood.id}>
                  {mood.name}
                </option>
              ))}
            </select>
            {errors.moodId && <span className="field-error">{errors.moodId.message}</span>}
          </label>

          <fieldset className="field">
            <legend>Kategorier</legend>
            <div className="checkbox-group">
              {categories.map((category) => (
                <label key={category.id} className="checkbox-item">
                  <input
                    type="checkbox"
                    value={category.id}
                    checked={selectedCategoryIds.includes(category.id)}
                    onChange={(e) => {
                      const value = Number(e.target.value)
                      if (e.target.checked) {
                        const updated = [...selectedCategoryIds, value]
                        void setValue('categoryIds', updated, { shouldValidate: true })
                      } else {
                        const updated = selectedCategoryIds.filter((id) => id !== value)
                        void setValue('categoryIds', updated, { shouldValidate: true })
                      }
                    }}
                  />
                  {category.name}
                </label>
              ))}
            </div>
          </fieldset>

          <div className="form-actions">
            <button type="submit" className="primary-button" disabled={isSubmitting || status === 'loading'}>
              {isSubmitting || status === 'loading' ? 'Sparar...' : 'Spara ändringar'}
            </button>

            <button
              type="button"
              className="danger-button"
              onClick={handleDelete}
              disabled={deleteStatus === 'loading'}
            >
              {deleteStatus === 'loading' ? 'Raderar...' : 'Radera quote'}
            </button>
          </div>
        </form>
      </div>
    </section>
  )
}

