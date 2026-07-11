import apiClient from './client'

export function getPagedCategories(params) {
  return apiClient.get('/categories', { params }).then((res) => res.data)
}

export function getCategoriesDropdown() {
  return apiClient.get('/categories/dropdown').then((res) => res.data)
}

export function getCategoryById(id) {
  return apiClient.get(`/categories/${id}`).then((res) => res.data)
}

export function createCategory(payload) {
  return apiClient.post('/categories', payload).then((res) => res.data)
}

export function updateCategory(id, payload) {
  return apiClient.put(`/categories/${id}`, payload).then((res) => res.data)
}

export function deleteCategory(id) {
  return apiClient.delete(`/categories/${id}`)
}

export function uploadCategoryImage(categoryId, file) {
  const formData = new FormData()
  formData.append('file', file)
  return apiClient
    .post(`/categories/${categoryId}/image`, formData, { headers: { 'Content-Type': 'multipart/form-data' } })
    .then((res) => res.data)
}

export function deleteCategoryImage(categoryId) {
  return apiClient.delete(`/categories/${categoryId}/image`)
}
