import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import toast from 'react-hot-toast'
import {
  createBrand,
  deleteBrand,
  deleteBrandImage,
  getBrandById,
  getBrandsDropdown,
  getPagedBrands,
  updateBrand,
  uploadBrandImage,
} from '../api/brandsApi'

const BRANDS_KEY = 'brands'

export function usePagedBrands(params) {
  return useQuery({
    queryKey: [BRANDS_KEY, 'paged', params],
    queryFn: async () => {
      try {
        return await getPagedBrands(params)
      } catch {
        return { items: [], total: 0 }
      }
    },
    placeholderData: (previous) => previous,
  })
}

export function useBrandsDropdown() {
  return useQuery({
    queryKey: [BRANDS_KEY, 'dropdown'],
    queryFn: async () => {
      try {
        return await getBrandsDropdown()
      } catch {
        return []
      }
    },
  })
}

export function useBrand(id) {
  return useQuery({
    queryKey: [BRANDS_KEY, id],
    queryFn: () => getBrandById(id),
    enabled: Boolean(id),
  })
}

export function useCreateBrand() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: createBrand,
    onSuccess: () => {
      toast.success('Brand created')
      queryClient.invalidateQueries({ queryKey: [BRANDS_KEY] })
    },
    onError: (error) => toast.error(error.message || 'Failed to create brand'),
  })
}

export function useUpdateBrand() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ id, payload }) => updateBrand(id, payload),
    onSuccess: () => {
      toast.success('Brand updated')
      queryClient.invalidateQueries({ queryKey: [BRANDS_KEY] })
    },
    onError: (error) => toast.error(error.message || 'Failed to update brand'),
  })
}

export function useDeleteBrand() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: deleteBrand,
    onSuccess: () => {
      toast.success('Brand deleted')
      queryClient.invalidateQueries({ queryKey: [BRANDS_KEY] })
    },
    onError: (error) => toast.error(error.message || 'Failed to delete brand'),
  })
}

export function useUploadBrandImage() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ brandId, file }) => uploadBrandImage(brandId, file),
    onSuccess: (_, { brandId }) => {
      toast.success('Image uploaded')
      queryClient.invalidateQueries({ queryKey: [BRANDS_KEY] })
      queryClient.invalidateQueries({ queryKey: [BRANDS_KEY, brandId] })
    },
    onError: (error) => toast.error(error.message || 'Failed to upload image'),
  })
}

export function useDeleteBrandImage() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ brandId }) => deleteBrandImage(brandId),
    onSuccess: (_, { brandId }) => {
      toast.success('Image removed')
      queryClient.invalidateQueries({ queryKey: [BRANDS_KEY] })
      queryClient.invalidateQueries({ queryKey: [BRANDS_KEY, brandId] })
    },
    onError: (error) => toast.error(error.message || 'Failed to remove image'),
  })
}
