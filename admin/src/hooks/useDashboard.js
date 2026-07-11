import { useQuery } from '@tanstack/react-query'
import apiClient from '../api/client'

const MOCK_STATS = {
  revenue: 482300,
  orders: 1284,
  vendors: 96,
  pendingApprovals: 7,
  salesTrend: [
    { date: 'Mon', sales: 12000 },
    { date: 'Tue', sales: 15400 },
    { date: 'Wed', sales: 13800 },
    { date: 'Thu', sales: 17200 },
    { date: 'Fri', sales: 19800 },
    { date: 'Sat', sales: 16200 },
    { date: 'Sun', sales: 21000 },
  ],
  orderStatusBreakdown: [
    { name: 'Delivered', value: 540 },
    { name: 'Processing', value: 210 },
    { name: 'Shipped', value: 180 },
    { name: 'Pending', value: 95 },
    { name: 'Cancelled', value: 40 },
  ],
}

export function useDashboardStats(period) {
  return useQuery({
    queryKey: ['dashboard-stats', period],
    queryFn: async () => {
      try {
        const { data } = await apiClient.get('/dashboard/stats', { params: { period } })
        return data
      } catch {
        // Backend isn't wired up yet — fall back to representative mock data
        // so the dashboard still renders something meaningful in dev.
        return MOCK_STATS
      }
    },
    retry: 0,
  })
}
