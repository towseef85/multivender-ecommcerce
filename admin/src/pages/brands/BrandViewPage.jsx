import { useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import BrandingWatermarkOutlinedIcon from '@mui/icons-material/BrandingWatermarkOutlined'
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutlineOutlined'
import DetailView from '../../components/common/DetailView'
import ConfirmDialog from '../../components/common/ConfirmDialog'
import { useBrand, useDeleteBrand } from '../../hooks/useBrands'

export default function BrandViewPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [confirmOpen, setConfirmOpen] = useState(false)

  const { data: brand, isLoading } = useBrand(id)
  const deleteBrand = useDeleteBrand()

  const fields = brand
    ? [
        { label: 'Name', value: brand.name },
        { label: 'Other Name', value: brand.otherName },
        { label: 'Status', value: brand.isActive, type: 'boolean' },
        { label: 'Description', value: brand.description, gridSize: 12 },
        { label: 'Created', value: brand.createdAt, type: 'date' },
        { label: 'Last Updated', value: brand.updatedAt, type: 'date' },
      ]
    : []

  return (
    <Box sx={{ p: { xs: 2, md: 3 } }}>
      <DetailView
        title={brand?.name || 'Brand'}
        subtitle="Brand details"
        icon={BrandingWatermarkOutlinedIcon}
        isLoading={isLoading}
        fields={fields}
        onBack={() => navigate('/brands')}
        onEdit={() => navigate(`/brands/${id}/edit`)}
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
          brand?.imageUrl ? (
            <Box
              component="img"
              src={brand.imageUrl}
              alt={brand.name}
              sx={{ width: 120, height: 120, objectFit: 'cover', borderRadius: 2, border: '1px solid', borderColor: 'divider' }}
            />
          ) : null
        }
      />

      <ConfirmDialog
        open={confirmOpen}
        title="Delete brand?"
        description={`"${brand?.name}" will be removed. This can't be undone.`}
        confirmText="Delete"
        destructive
        loading={deleteBrand.isPending}
        onClose={() => setConfirmOpen(false)}
        onConfirm={() =>
          deleteBrand.mutate(id, {
            onSuccess: () => navigate('/brands'),
          })
        }
      />
    </Box>
  )
}
