import { useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import CategoryOutlinedIcon from '@mui/icons-material/CategoryOutlined'
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutlineOutlined'
import DetailView from '../../components/common/DetailView'
import ConfirmDialog from '../../components/common/ConfirmDialog'
import { useCategory, useDeleteCategory } from '../../hooks/useCategories'

export default function CategoryViewPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [confirmOpen, setConfirmOpen] = useState(false)

  const { data: category, isLoading } = useCategory(id)
  const deleteCategory = useDeleteCategory()

  const fields = category
    ? [
        { label: 'Name', value: category.name },
        { label: 'Other Name', value: category.otherName },
        { label: 'Parent Category', value: category.parentCategoryName },
        { label: 'Sort Order', value: category.sortOrder },
        { label: 'Status', value: category.isActive, type: 'boolean' },
        { label: 'Description', value: category.description, gridSize: 12 },
        { label: 'Created', value: category.createdAt, type: 'date' },
        { label: 'Last Updated', value: category.updatedAt, type: 'date' },
      ]
    : []

  return (
    <Box sx={{ p: { xs: 2, md: 3 } }}>
      <DetailView
        title={category?.name || 'Category'}
        subtitle="Category details"
        icon={CategoryOutlinedIcon}
        isLoading={isLoading}
        fields={fields}
        onBack={() => navigate('/categories')}
        onEdit={() => navigate(`/categories/${id}/edit`)}
        actions={
          <Button
            variant="outlined"
            color="error"
            startIcon={<DeleteOutlineIcon />}
            onClick={() => setConfirmOpen(true)}
          >
            Delete
          </Button>
        }
        media={
          category?.imageUrl ? (
            <Box
              component="img"
              src={category.imageUrl}
              alt={category.name}
              sx={{ width: 120, height: 120, objectFit: 'cover', borderRadius: 2, border: '1px solid', borderColor: 'divider' }}
            />
          ) : null
        }
      />

      <ConfirmDialog
        open={confirmOpen}
        title="Delete category?"
        description={`"${category?.name}" will be removed. This can't be undone.`}
        confirmText="Delete"
        destructive
        loading={deleteCategory.isPending}
        onClose={() => setConfirmOpen(false)}
        onConfirm={() =>
          deleteCategory.mutate(id, {
            onSuccess: () => navigate('/categories'),
          })
        }
      />
    </Box>
  )
}
