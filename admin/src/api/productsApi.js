import apiClient from './client'

export function getPagedProducts(params) {
  return apiClient.get('/products', { params }).then((res) => res.data)
}

export function getProductById(id) {
  return apiClient.get(`/products/${id}`).then((res) => res.data)
}

export function createProduct(payload) {
  return apiClient.post('/products', payload).then((res) => res.data)
}

export function updateProduct(id, payload) {
  return apiClient.put(`/products/${id}`, payload).then((res) => res.data)
}

export function deleteProduct(id) {
  return apiClient.delete(`/products/${id}`)
}

export function uploadProductImage(productId, file) {
  const formData = new FormData()
  formData.append('file', file)
  return apiClient
    .post(`/products/${productId}/images`, formData, { headers: { 'Content-Type': 'multipart/form-data' } })
    .then((res) => res.data)
}

export function deleteProductImage(productId, imageId) {
  return apiClient.delete(`/products/${productId}/images/${imageId}`)
}

export function setPrimaryProductImage(productId, imageId) {
  return apiClient.put(`/products/${productId}/images/${imageId}/primary`)
}
