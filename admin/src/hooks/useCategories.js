import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import toast from 'react-hot-toast'
import {
  createCategory,
  deleteCategory,
  deleteCategoryImage,
  getCategoriesDropdown,
  getCategoryById,
  getPagedCategories,
  updateCategory,
  uploadCategoryImage,
} from '../api/categoriesApi'

const CATEGORIES_KEY = 'categories'

export function usePagedCategories(params) {
  return useQuery({
    queryKey: [CATEGORIES_KEY, 'paged', params],
    queryFn: async () => {
      try {
        return await getPagedCategories(params)
      } catch {
        return { items: [], total: 0 }
      }
    },
    placeholderData: (previous) => previous,
  })
}

export function useCategoriesDropdown() {
  return useQuery({
    queryKey: [CATEGORIES_KEY, 'dropdown'],
    queryFn: async () => {
      try {
        return await getCategoriesDropdown()
      } catch {
        return []
      }
    },
  })
}

export function useCategory(id) {
  return useQuery({
    queryKey: [CATEGORIES_KEY, id],
    queryFn: () => getCategoryById(id),
    enabled: Boolean(id),
  })
}

export function useCreateCategory() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: createCategory,
    onSuccess: () => {
      toast.success('Category created')
      queryClient.invalidateQueries({ queryKey: [CATEGORIES_KEY] })
    },
    onError: (error) => toast.error(error.message || 'Failed to create category'),
  })
}

export function useUpdateCategory() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ id, payload }) => updateCategory(id, payload),
    onSuccess: () => {
      toast.success('Category updated')
      queryClient.invalidateQueries({ queryKey: [CATEGORIES_KEY] })
    },
    onError: (error) => toast.error(error.message || 'Failed to update category'),
  })
}

export function useDeleteCategory() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: deleteCategory,
    onSuccess: () => {
      toast.success('Category deleted')
      queryClient.invalidateQueries({ queryKey: [CATEGORIES_KEY] })
    },
    onError: (error) => toast.error(error.message || 'Failed to delete category'),
  })
}

export function useUploadCategoryImage() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ categoryId, file }) => uploadCategoryImage(categoryId, file),
    onSuccess: (_, { categoryId }) => {
      toast.success('Image uploaded')
      queryClient.invalidateQueries({ queryKey: [CATEGORIES_KEY] })
      queryClient.invalidateQueries({ queryKey: [CATEGORIES_KEY, categoryId] })
    },
    onError: (error) => toast.error(error.message || 'Failed to upload image'),
  })
}

export function useDeleteCategoryImage() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ categoryId }) => deleteCategoryImage(categoryId),
    onSuccess: (_, { categoryId }) => {
      toast.success('Image removed')
      queryClient.invalidateQueries({ queryKey: [CATEGORIES_KEY] })
      queryClient.invalidateQueries({ queryKey: [CATEGORIES_KEY, categoryId] })
    },
    onError: (error) => toast.error(error.message || 'Failed to remove image'),
  })
}
