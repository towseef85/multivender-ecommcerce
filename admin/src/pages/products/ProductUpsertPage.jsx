import { useMemo } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import * as Yup from 'yup'
import Box from '@mui/material/Box'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import Paper from '@mui/material/Paper'
import Inventory2OutlinedIcon from '@mui/icons-material/Inventory2Outlined'
import AppForm from '../../components/common/AppForm'
import ImageUploadField from '../../components/common/ImageUploadField'
import { useCategoriesDropdown } from '../../hooks/useCategories'
import { useBrandsDropdown } from '../../hooks/useBrands'
import {
  useCreateProduct,
  useDeleteProductImage,
  useProduct,
  useSetPrimaryProductImage,
  useUpdateProduct,
  useUploadProductImage,
} from '../../hooks/useProducts'

const STATUS_OPTIONS = [
  { value: 0, label: 'Active' },
  { value: 1, label: 'Inactive' },
  { value: 2, label: 'Draft' },
]

const productSchema = Yup.object({
  name: Yup.string().required('Name is required').max(200, 'Max 200 characters'),
  description: Yup.string().nullable(),
  shortDescription: Yup.string().max(500, 'Max 500 characters').nullable(),
  categoryId: Yup.string().required('Category is required'),
  brandId: Yup.string().nullable(),
  sku: Yup.string().max(100, 'Max 100 characters').nullable(),
  barcode: Yup.string().max(100, 'Max 100 characters').nullable(),
  baseCost: Yup.number().typeError('Base cost must be a number').min(0).nullable(),
  basePrice: Yup.number().typeError('Base price must be a number').min(0).required('Base price is required'),
  compareAtPrice: Yup.number().typeError('Compare-at price must be a number').min(0).nullable(),
  isActive: Yup.boolean().required(),
  isFeatured: Yup.boolean().required(),
  hasVariants: Yup.boolean().required(),
  status: Yup.number().required(),
})

const emptyValues = {
  name: '',
  description: '',
  shortDescription: '',
  categoryId: '',
  brandId: '',
  sku: '',
  barcode: '',
  baseCost: '',
  basePrice: '',
  compareAtPrice: '',
  isActive: true,
  isFeatured: false,
  hasVariants: false,
  status: 0,
}

export default function ProductUpsertPage() {
  const { id } = useParams()
  const isEdit = Boolean(id)
  const navigate = useNavigate()

  const { data: product, isFetching } = useProduct(id)
  const { data: categoryOptions } = useCategoriesDropdown()
  const { data: brandOptions } = useBrandsDropdown()
  const createProduct = useCreateProduct()
  const updateProduct = useUpdateProduct()
  const uploadImage = useUploadProductImage()
  const deleteImage = useDeleteProductImage()
  const setPrimaryImage = useSetPrimaryProductImage()

  const fields = useMemo(
    () => [
      { name: 'name', label: 'Name', type: 'text', required: true },
      { name: 'sku', label: 'SKU', type: 'text' },
      {
        name: 'categoryId',
        label: 'Category',
        type: 'select',
        required: true,
        options: (categoryOptions ?? []).map((option) => ({ value: option.id, label: option.name })),
      },
      {
        name: 'brandId',
        label: 'Brand',
        type: 'select',
        options: [{ value: '', label: 'None' }, ...(brandOptions ?? []).map((option) => ({ value: option.id, label: option.name }))],
      },
      { name: 'barcode', label: 'Barcode', type: 'text' },
      { name: 'basePrice', label: 'Base Price', type: 'number', required: true },
      { name: 'baseCost', label: 'Base Cost', type: 'number' },
      { name: 'compareAtPrice', label: 'Compare-at Price', type: 'number' },
      { name: 'status', label: 'Status', type: 'select', options: STATUS_OPTIONS },
      { name: 'shortDescription', label: 'Short Description', type: 'text', gridSize: 12 },
      { name: 'description', label: 'Description', type: 'textarea', gridSize: 12 },
      { name: 'isActive', label: 'Active', type: 'checkbox' },
      { name: 'isFeatured', label: 'Featured', type: 'checkbox' },
      { name: 'hasVariants', label: 'Has Variants', type: 'checkbox' },
    ],
    [categoryOptions, brandOptions]
  )

  const initialValues =
    isEdit && product
      ? {
          name: product.name ?? '',
          description: product.description ?? '',
          shortDescription: product.shortDescription ?? '',
          categoryId: product.categoryId ?? '',
          brandId: product.brandId ?? '',
          sku: product.sku ?? '',
          barcode: product.barcode ?? '',
          baseCost: product.baseCost ?? '',
          basePrice: product.basePrice ?? '',
          compareAtPrice: product.compareAtPrice ?? '',
          isActive: product.isActive ?? true,
          isFeatured: product.isFeatured ?? false,
          hasVariants: product.hasVariants ?? false,
          status: product.status ?? 0,
        }
      : emptyValues

  function handleSubmit(values, { setSubmitting }) {
    const payload = {
      ...values,
      description: values.description || null,
      shortDescription: values.shortDescription || null,
      brandId: values.brandId || null,
      sku: values.sku || null,
      barcode: values.barcode || null,
      baseCost: values.baseCost === '' ? null : Number(values.baseCost),
      basePrice: Number(values.basePrice) || 0,
      compareAtPrice: values.compareAtPrice === '' ? null : Number(values.compareAtPrice),
      status: Number(values.status),
    }

    const mutation = isEdit ? updateProduct : createProduct
    const mutationInput = isEdit ? { id, payload } : payload

    mutation.mutate(mutationInput, {
      onSuccess: (result) => {
        if (isEdit) {
          navigate(`/products/${id}`)
        } else {
          navigate(result?.id ? `/products/${result.id}/edit` : '/products')
        }
      },
      onSettled: () => setSubmitting(false),
    })
  }

  const images = (product?.images ?? []).map((image) => ({ id: image.id, url: image.imageUrl, isPrimary: image.isPrimary }))

  return (
    <Box sx={{ p: { xs: 2, md: 3 } }}>
      <Stack spacing={3}>
        <AppForm
          title={isEdit ? 'Edit Product' : 'Add Product'}
          subtitle="Products are the items vendors sell in the marketplace."
          fields={fields}
          initialValues={initialValues}
          validationSchema={productSchema}
          onSubmit={handleSubmit}
          onCancel={() => navigate('/products')}
          isFetching={isEdit && isFetching}
          submitLabel={isEdit ? 'Save Changes' : 'Create Product'}
        />

        {isEdit && product && (
          <Paper variant="outlined" sx={{ p: { xs: 2, sm: 3 } }}>
            <Stack spacing={2}>
              <Stack direction="row" alignItems="center" spacing={1}>
                <Inventory2OutlinedIcon fontSize="small" color="action" />
                <Typography variant="h6">Images</Typography>
              </Stack>
              <ImageUploadField
                multiple
                images={images}
                uploading={uploadImage.isPending}
                deletingId={deleteImage.variables?.imageId}
                onUpload={(file) => uploadImage.mutate({ productId: id, file })}
                onDeleteImage={(image) => deleteImage.mutate({ productId: id, imageId: image.id })}
                onSetPrimary={(image) => setPrimaryImage.mutate({ productId: id, imageId: image.id })}
              />
            </Stack>
          </Paper>
        )}
      </Stack>
    </Box>
  )
}
