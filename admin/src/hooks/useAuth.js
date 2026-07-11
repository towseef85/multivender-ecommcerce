import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useNavigate } from 'react-router-dom'
import toast from 'react-hot-toast'
import apiClient, { apiOrigin } from '../api/client'

export async function fetchMe() {
  const { data } = await apiClient.get(`${apiOrigin}/api/vendor/auth/me`)
  return data
}

export function useMe() {
  return useQuery({
    queryKey: ['me'],
    queryFn: fetchMe,
    retry: false,
    staleTime: 60_000,
  })
}

async function login(identifier, password) {
  const { data } = await apiClient.post(`${apiOrigin}/api/vendor/auth/login`, {
    email: identifier,
    password,
  })
  return data
}

export function useLogin() {
  const queryClient = useQueryClient()
  const navigate = useNavigate()

  return useMutation({
    mutationFn: ({ identifier, password }) => login(identifier, password),
    onSuccess: (data) => {
      if (data?.accessToken) {
        localStorage.setItem('token', data.accessToken)
      }
      queryClient.invalidateQueries({ queryKey: ['me'] })
      toast.success('Signed in successfully')
      navigate('/', { replace: true })
    },
    onError: (error) => {
      toast.error(error.message || 'Login failed')
    },
  })
}

export function logout(queryClient, navigate) {
  localStorage.removeItem('token')
  queryClient.clear()
  navigate('/login', { replace: true })
}
