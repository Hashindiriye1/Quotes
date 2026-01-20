import axios from 'axios'

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000/api',
})

// Add request interceptor for debugging
api.interceptors.request.use(
  (config) => {
    console.log('API Request:', config.method?.toUpperCase(), config.url)
    return config
  },
  (error) => {
    console.error('API Request Error:', error)
    return Promise.reject(error)
  }
)

// Add response interceptor for error handling
api.interceptors.response.use(
  (response) => response,
  (error) => {
    console.error('API Response Error:', error.response?.status, error.response?.data || error.message)
    return Promise.reject(error)
  }
)

export type MoodDto = {
  id: number
  name: string
  description: string
}

export type CategoryDto = {
  id: number
  name: string
}

export type QuoteDto = {
  id: number
  text: string
  author: string
  createdAt: string
  moodId: number
  moodName: string
  categories: string[]
}

export type CreateQuoteDto = {
  text: string
  author: string
  moodId: number
  categoryIds: number[]
}

