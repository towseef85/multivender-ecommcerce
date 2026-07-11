import { useNavigate, useParams } from 'react-router-dom'
import * as Yup from 'yup'
import Box from '@mui/material/Box'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import Paper from '@mui/material/Paper'
import BrandingWatermarkOutlinedIcon from '@mui/icons-material/BrandingWatermarkOutlined'
import AppForm from '../../components/common/AppForm'
import ImageUploadField from '../../components/common/ImageUploadField'
import {
  useBrand,
  useCreateBrand,
  useDeleteBrandImage,
  useUpdateBrand,
  useUploadBrandImage,
} from '../../hooks/useBrands'

const brandSchema = Yup.object({
  name: Yup.string().required('Name is required').max(150, 'Max 150 characters'),
  otherName: Yup.string().max(150, 'Max 150 characters').nullable(),
  description: Yup.string().max(2000, 'Max 2000 characters').nullable(),
  isActive: Yup.boolean().required(),
})

const emptyValues = {
  name: '',
  otherName: '',
  description: '',
  isActive: true,
}

const fields = [
  { name: 'name', label: 'Name', type: 'text', required: true },
  { name: 'otherName', label: 'Other Name', type: 'text' },
  { name: 'description', label: 'Description', type: 'textarea', gridSize: 12 },
  { name: 'isActive', label: 'Active', type: 'checkbox' },
]

export default function BrandUpsertPage() {
  const { id } = useParams()
  const isEdit = Boolean(id)
  const navigate = useNavigate()

  const { data: brand, isFetching } = useBrand(id)
  const createBrand = useCreateBrand()
  const updateBrand = useUpdateBrand()
  const uploadImage = useUploadBrandImage()
  const deleteImage = useDeleteBrandImage()

  const initialValues =
    isEdit && brand
      ? {
          name: brand.name ?? '',
          otherName: brand.otherName ?? '',
          description: brand.description ?? '',
          isActive: brand.isActive ?? true,
        }
      : emptyValues

  function handleSubmit(values, { setSubmitting }) {
    const payload = {
      ...values,
      otherName: values.otherName || null,
      description: values.description || null,
    }

    const mutation = isEdit ? updateBrand : createBrand
    const mutationInput = isEdit ? { id, payload } : payload

    mutation.mutate(mutationInput, {
      onSuccess: (result) => {
        if (isEdit) {
          navigate(`/brands/${id}`)
        } else {
          navigate(result?.id ? `/brands/${result.id}/edit` : '/brands')
        }
      },
      onSettled: () => setSubmitting(false),
    })
  }

  return (
    <Box sx={{ p: { xs: 2, md: 3 } }}>
      <Stack spacing={3}>
        <AppForm
          title={isEdit ? 'Edit Brand' : 'Add Brand'}
          subtitle="Brands are used to group products by manufacturer or label."
          fields={fields}
          initialValues={initialValues}
          validationSchema={brandSchema}
          onSubmit={handleSubmit}
          onCancel={() => navigate('/brands')}
          isFetching={isEdit && isFetching}
          submitLabel={isEdit ? 'Save Changes' : 'Create Brand'}
        />

        {isEdit && brand && (
          <Paper variant="outlined" sx={{ p: { xs: 2, sm: 3 } }}>
            <Stack spacing={2}>
              <Stack direction="row" alignItems="center" spacing={1}>
                <BrandingWatermarkOutlinedIcon fontSize="small" color="action" />
                <Typography variant="h6">Image</Typography>
              </Stack>
              <ImageUploadField
                imageUrl={brand.imageUrl}
                uploading={uploadImage.isPending}
                onUpload={(file) => uploadImage.mutate({ brandId: id, file })}
                onDelete={brand.imageUrl ? () => deleteImage.mutate({ brandId: id }) : undefined}
              />
            </Stack>
          </Paper>
        )}
      </Stack>
    </Box>
  )
}
