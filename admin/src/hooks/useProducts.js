import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import toast from 'react-hot-toast'
import {
  createProduct,
  deleteProduct,
  deleteProductImage,
  getPagedProducts,
  getProductById,
  setPrimaryProductImage,
  updateProduct,
  uploadProductImage,
} from '../api/productsApi'

const PRODUCTS_KEY = 'products'

export function usePagedProducts(params) {
  return useQuery({
    queryKey: [PRODUCTS_KEY, 'paged', params],
    queryFn: async () => {
      try {
        return await getPagedProducts(params)
      } catch {
        return { items: [], total: 0 }
      }
    },
    placeholderData: (previous) => previous,
  })
}

export function useProduct(id) {
  return useQuery({
    queryKey: [PRODUCTS_KEY, id],
    queryFn: () => getProductById(id),
    enabled: Boolean(id),
  })
}

export function useCreateProduct() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: createProduct,
    onSuccess: () => {
      toast.success('Product created')
      queryClient.invalidateQueries({ queryKey: [PRODUCTS_KEY] })
    },
    onError: (error) => toast.error(error.message || 'Failed to create product'),
  })
}

export function useUpdateProduct() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ id, payload }) => updateProduct(id, payload),
    onSuccess: () => {
      toast.success('Product updated')
      queryClient.invalidateQueries({ queryKey: [PRODUCTS_KEY] })
    },
    onError: (error) => toast.error(error.message || 'Failed to update product'),
  })
}

export function useDeleteProduct() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: deleteProduct,
    onSuccess: () => {
      toast.success('Product deleted')
      queryClient.invalidateQueries({ queryKey: [PRODUCTS_KEY] })
    },
    onError: (error) => toast.error(error.message || 'Failed to delete product'),
  })
}

export function useUploadProductImage() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ productId, file }) => uploadProductImage(productId, file),
    onSuccess: (_, { productId }) => {
      toast.success('Image uploaded')
      queryClient.invalidateQueries({ queryKey: [PRODUCTS_KEY] })
      queryClient.invalidateQueries({ queryKey: [PRODUCTS_KEY, productId] })
    },
    onError: (error) => toast.error(error.message || 'Failed to upload image'),
  })
}

export function useDeleteProductImage() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ productId, imageId }) => deleteProductImage(productId, imageId),
    onSuccess: (_, { productId }) => {
      toast.success('Image removed')
      queryClient.invalidateQueries({ queryKey: [PRODUCTS_KEY] })
      queryClient.invalidateQueries({ queryKey: [PRODUCTS_KEY, productId] })
    },
    onError: (error) => toast.error(error.message || 'Failed to remove image'),
  })
}

export function useSetPrimaryProductImage() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ productId, imageId }) => setPrimaryProductImage(productId, imageId),
    onSuccess: (_, { productId }) => {
      toast.success('Primary image updated')
      queryClient.invalidateQueries({ queryKey: [PRODUCTS_KEY] })
      queryClient.invalidateQueries({ queryKey: [PRODUCTS_KEY, productId] })
    },
    onError: (error) => toast.error(error.message || 'Failed to update primary image'),
  })
}
