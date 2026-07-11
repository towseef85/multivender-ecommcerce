import { useMemo } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import * as Yup from 'yup'
import Box from '@mui/material/Box'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import Paper from '@mui/material/Paper'
import CategoryOutlinedIcon from '@mui/icons-material/CategoryOutlined'
import AppForm from '../../components/common/AppForm'
import ImageUploadField from '../../components/common/ImageUploadField'
import {
  useCategoriesDropdown,
  useCategory,
  useCreateCategory,
  useDeleteCategoryImage,
  useUpdateCategory,
  useUploadCategoryImage,
} from '../../hooks/useCategories'

const categorySchema = Yup.object({
  name: Yup.string().required('Name is required').max(150, 'Max 150 characters'),
  otherName: Yup.string().max(150, 'Max 150 characters').nullable(),
  description: Yup.string().max(2000, 'Max 2000 characters').nullable(),
  parentCategoryId: Yup.string().nullable(),
  isActive: Yup.boolean().required(),
  sortOrder: Yup.number().typeError('Sort order must be a number').integer().min(0).nullable(),
})

const emptyValues = {
  name: '',
  otherName: '',
  description: '',
  parentCategoryId: '',
  isActive: true,
  sortOrder: 0,
}

export default function CategoryUpsertPage() {
  const { id } = useParams()
  const isEdit = Boolean(id)
  const navigate = useNavigate()

  const { data: category, isFetching } = useCategory(id)
  const { data: parentOptions } = useCategoriesDropdown()
  const createCategory = useCreateCategory()
  const updateCategory = useUpdateCategory()
  const uploadImage = useUploadCategoryImage()
  const deleteImage = useDeleteCategoryImage()

  const fields = useMemo(
    () => [
      { name: 'name', label: 'Name', type: 'text', required: true },
      { name: 'otherName', label: 'Other Name', type: 'text' },
      {
        name: 'parentCategoryId',
        label: 'Parent Category',
        type: 'select',
        options: (parentOptions ?? [])
          .filter((option) => option.id !== id)
          .map((option) => ({ value: option.id, label: option.name })),
        helperText: 'Leave empty for a top-level category',
      },
      { name: 'sortOrder', label: 'Sort Order', type: 'number' },
      { name: 'description', label: 'Description', type: 'textarea', gridSize: 12 },
      { name: 'isActive', label: 'Active', type: 'checkbox' },
    ],
    [parentOptions, id]
  )

  const initialValues =
    isEdit && category
      ? {
          name: category.name ?? '',
          otherName: category.otherName ?? '',
          description: category.description ?? '',
          parentCategoryId: category.parentCategoryId ?? '',
          isActive: category.isActive ?? true,
          sortOrder: category.sortOrder ?? 0,
        }
      : emptyValues

  function handleSubmit(values, { setSubmitting }) {
    const payload = {
      ...values,
      otherName: values.otherName || null,
      description: values.description || null,
      parentCategoryId: values.parentCategoryId || null,
      sortOrder: Number(values.sortOrder) || 0,
    }

    const mutation = isEdit ? updateCategory : createCategory
    const mutationInput = isEdit ? { id, payload } : payload

    mutation.mutate(mutationInput, {
      onSuccess: (result) => {
        if (isEdit) {
          navigate(`/categories/${id}`)
        } else {
          navigate(result?.id ? `/categories/${result.id}/edit` : '/categories')
        }
      },
      onSettled: () => setSubmitting(false),
    })
  }

  return (
    <Box sx={{ p: { xs: 2, md: 3 } }}>
      <Stack spacing={3}>
        <AppForm
          title={isEdit ? 'Edit Category' : 'Add Category'}
          subtitle="Categories organize products and can be nested under a parent."
          fields={fields}
          initialValues={initialValues}
          validationSchema={categorySchema}
          onSubmit={handleSubmit}
          onCancel={() => navigate('/categories')}
          isFetching={isEdit && isFetching}
          submitLabel={isEdit ? 'Save Changes' : 'Create Category'}
        />

        {isEdit && category && (
          <Paper variant="outlined" sx={{ p: { xs: 2, sm: 3 } }}>
            <Stack spacing={2}>
              <Stack direction="row" alignItems="center" spacing={1}>
                <CategoryOutlinedIcon fontSize="small" color="action" />
                <Typography variant="h6">Image</Typography>
              </Stack>
              <ImageUploadField
                imageUrl={category.imageUrl}
                uploading={uploadImage.isPending}
                onUpload={(file) => uploadImage.mutate({ categoryId: id, file })}
                onDelete={category.imageUrl ? () => deleteImage.mutate({ categoryId: id }) : undefined}
              />
            </Stack>
          </Paper>
        )}
      </Stack>
    </Box>
  )
}
