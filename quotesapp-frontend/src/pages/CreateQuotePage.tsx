import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api } from '../api/client'
import type { MoodDto, CategoryDto, CreateQuoteDto, QuoteDto } from '../api/client'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'

const createQuoteSchema = z.object({
  text: z.string().min(5, 'Texten måste vara minst 5 tecken').max(1000, 'Max 1000 tecken'),
  author: z.string().min(1, 'Författare är obligatoriskt').max(200, 'Max 200 tecken'),
  moodId: z.coerce.number().min(1, 'Välj en mood'),
  categoryIds: z.array(z.number()).optional(),
})

type CreateQuoteFormValues = z.infer<typeof createQuoteSchema>

type Status = 'idle' | 'loading' | 'success' | 'error'

export function CreateQuotePage() {
  const navigate = useNavigate()
  const [moods, setMoods] = useState<MoodDto[]>([])
  const [categories, setCategories] = useState<CategoryDto[]>([])
  const [status, setStatus] = useState<Status>('idle')
  const [error, setError] = useState<string | null>(null)

  const {
    register,
    handleSubmit,
    setValue,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<CreateQuoteFormValues>({
    resolver: zodResolver(createQuoteSchema),
  })

  const selectedCategoryIds = watch('categoryIds') ?? []

  useEffect(() => {
    const loadData = async () => {
      setStatus('loading')
      setError(null)
      try {
        const [moodRes, categoryRes] = await Promise.all([
          api.get<MoodDto[]>('/moods'),
          api.get<CategoryDto[]>('/categories'),
        ])
        setMoods(moodRes.data)
        setCategories(categoryRes.data)
        setStatus('success')
      } catch (err) {
        console.error(err)
        setError('Kunde inte ladda moods/kategorier.')
        setStatus('error')
      }
    }

    void loadData()
  }, [])

  const onSubmit = async (values: CreateQuoteFormValues) => {
    setStatus('loading')
    setError(null)
    try {
      const payload: CreateQuoteDto = {
        text: values.text,
        author: values.author,
        moodId: values.moodId,
        categoryIds: values.categoryIds ?? [],
      }
      const response = await api.post<QuoteDto>('/quotes', payload)
      setStatus('success')
      navigate(`/quotes/${response.data.id}`)
    } catch (err) {
      console.error(err)
      setError('Kunde inte skapa quote.')
      setStatus('error')
    }
  }

  return (
    <section className="page">
      <h2>Skapa nytt quote</h2>
      <p>Fyll i formuläret nedan för att lägga till ett nytt quote kopplat till en mood.</p>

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
              {isSubmitting || status === 'loading' ? 'Skapar...' : 'Skapa quote'}
            </button>
          </div>
        </form>
      </div>
    </section>
  )
}

