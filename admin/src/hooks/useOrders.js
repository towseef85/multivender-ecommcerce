import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import toast from 'react-hot-toast'
import apiClient from '../api/client'

export function useOrders(params) {
  return useQuery({
    queryKey: ['orders', params],
    queryFn: async () => {
      try {
        const { data } = await apiClient.get('/orders', { params })
        return data
      } catch {
        return { items: [], total: 0 }
      }
    },
  })
}

export function useOrderMutations() {
  const queryClient = useQueryClient()
  const invalidate = () => queryClient.invalidateQueries({ queryKey: ['orders'] })

  const overrideStatus = useMutation({
    mutationFn: ({ id, status, reason, notify }) =>
      apiClient.post(`/orders/${id}/override-status`, { status, reason, notify }),
    onSuccess: () => {
      toast.success('Order status updated')
      invalidate()
    },
    onError: (error) => toast.error(error.message || 'Failed to override order status'),
  })

  return { overrideStatus }
}
