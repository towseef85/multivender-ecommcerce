import axios from 'axios'

const baseURL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api/v1'

// Auth lives under /api/vendor/auth, not the versioned /api/v1 prefix used by everything else.
export const apiOrigin = baseURL.replace(/\/api\/v\d+\/?$/, '')

const apiClient = axios.create({
  baseURL,
  headers: {
    'Content-Type': 'application/json',
  },
})

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

function normalizeError(error) {
  const problem = error.response?.data

  if (problem && typeof problem === 'object') {
    const fieldErrors = problem.errors || null
    const message = problem.detail || problem.title || 'Something went wrong. Please try again.'
    const normalized = new Error(message)
    normalized.status = problem.status || error.response?.status
    normalized.fieldErrors = fieldErrors
    return normalized
  }

  const normalized = new Error(error.message || 'Network error. Please try again.')
  normalized.status = error.response?.status
  normalized.fieldErrors = null
  return normalized
}

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token')
      if (window.location.pathname !== '/login') {
        window.location.href = '/login'
      }
    }
    return Promise.reject(normalizeError(error))
  }
)

export default apiClient
