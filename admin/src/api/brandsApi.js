import apiClient from './client'

export function getPagedBrands(params) {
  return apiClient.get('/brands', { params }).then((res) => res.data)
}

export function getBrandsDropdown() {
  return apiClient.get('/brands/dropdown').then((res) => res.data)
}

export function getBrandById(id) {
  return apiClient.get(`/brands/${id}`).then((res) => res.data)
}

export function createBrand(payload) {
  return apiClient.post('/brands', payload).then((res) => res.data)
}

export function updateBrand(id, payload) {
  return apiClient.put(`/brands/${id}`, payload).then((res) => res.data)
}

export function deleteBrand(id) {
  return apiClient.delete(`/brands/${id}`)
}

export function uploadBrandImage(brandId, file) {
  const formData = new FormData()
  formData.append('file', file)
  return apiClient
    .post(`/brands/${brandId}/image`, formData, { headers: { 'Content-Type': 'multipart/form-data' } })
    .then((res) => res.data)
}

export function deleteBrandImage(brandId) {
  return apiClient.delete(`/brands/${brandId}/image`)
}
