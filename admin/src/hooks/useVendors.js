import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import toast from 'react-hot-toast'
import apiClient from '../api/client'

export function useVendors(params) {
  return useQuery({
    queryKey: ['vendors', params],
    queryFn: async () => {
      try {
        const { data } = await apiClient.get('/vendors', { params })
        return data
      } catch {
        return { items: [], total: 0 }
      }
    },
  })
}

export function useVendorMutations() {
  const queryClient = useQueryClient()

  const invalidate = () => queryClient.invalidateQueries({ queryKey: ['vendors'] })

  const approve = useMutation({
    mutationFn: (id) => apiClient.post(`/vendors/${id}/approve`),
    onSuccess: () => {
      toast.success('Vendor approved')
      invalidate()
    },
    onError: (error) => toast.error(error.message || 'Failed to approve vendor'),
  })

  const reject = useMutation({
    mutationFn: (id) => apiClient.post(`/vendors/${id}/reject`),
    onSuccess: () => {
      toast.success('Vendor rejected')
      invalidate()
    },
    onError: (error) => toast.error(error.message || 'Failed to reject vendor'),
  })

  return { approve, reject }
}
