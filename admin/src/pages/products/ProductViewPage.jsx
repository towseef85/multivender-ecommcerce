import { useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import Inventory2OutlinedIcon from '@mui/icons-material/Inventory2Outlined'
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutlineOutlined'
import StarIcon from '@mui/icons-material/Star'
import DetailView from '../../components/common/DetailView'
import ConfirmDialog from '../../components/common/ConfirmDialog'
import { useDeleteProduct, useProduct } from '../../hooks/useProducts'

const STATUS_LABELS = { 0: 'Active', 1: 'Inactive', 2: 'Draft' }

export default function ProductViewPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [confirmOpen, setConfirmOpen] = useState(false)

  const { data: product, isLoading } = useProduct(id)
  const deleteProduct = useDeleteProduct()

  const images = product?.images ?? []
  const primaryImage = images.find((image) => image.isPrimary) ?? images[0]

  const fields = product
    ? [
        { label: 'Name', value: product.name },
        { label: 'SKU', value: product.sku },
        { label: 'Barcode', value: product.barcode },
        { label: 'Category', value: product.categoryName },
        { label: 'Brand', value: product.brandName },
        { label: 'Base Price', value: product.basePrice != null ? `$${Number(product.basePrice).toFixed(2)}` : null },
        { label: 'Base Cost', value: product.baseCost != null ? `$${Number(product.baseCost).toFixed(2)}` : null },
        { label: 'Compare-at Price', value: product.compareAtPrice != null ? `$${Number(product.compareAtPrice).toFixed(2)}` : null },
        { label: 'Status', value: STATUS_LABELS[product.status] ?? product.status },
        { label: 'Active', value: product.isActive, type: 'boolean' },
        { label: 'Featured', value: product.isFeatured, type: 'boolean' },
        { label: 'Has Variants', value: product.hasVariants, type: 'boolean' },
        { label: 'Short Description', value: product.shortDescription, gridSize: 12 },
        { label: 'Description', value: product.description, gridSize: 12 },
        { label: 'Created', value: product.createdAt, type: 'date' },
        { label: 'Last Updated', value: product.updatedAt, type: 'date' },
      ]
    : []

  return (
    <Box sx={{ p: { xs: 2, md: 3 } }}>
      <DetailView
        title={product?.name || 'Product'}
        subtitle="Product details"
        icon={Inventory2OutlinedIcon}
        isLoading={isLoading}
        fields={fields}
        onBack={() => navigate('/products')}
        onEdit={() => navigate(`/products/${id}/edit`)}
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
          primaryImage ? (
            <Box
              component="img"
              src={primaryImage.imageUrl}
              alt={product.name}
              sx={{ width: 120, height: 120, objectFit: 'cover', borderRadius: 2, border: '1px solid', borderColor: 'divider' }}
            />
          ) : null
        }
      >
        {images.length > 0 && (
          <Stack spacing={1.5}>
            <Typography variant="subtitle2" color="text.secondary">
              Images
            </Typography>
            <Stack direction="row" spacing={1.5} flexWrap="wrap" useFlexGap>
              {images.map((image) => (
                <Box key={image.id} sx={{ position: 'relative' }}>
                  <Box
                    component="img"
                    src={image.imageUrl}
                    alt={product.name}
                    sx={{
                      width: 80,
                      height: 80,
                      objectFit: 'cover',
                      borderRadius: 1.5,
                      border: '2px solid',
                      borderColor: image.isPrimary ? 'primary.main' : 'divider',
                    }}
                  />
                  {image.isPrimary && (
                    <StarIcon
                      color="primary"
                      sx={{ position: 'absolute', top: -6, right: -6, fontSize: 18, bgcolor: 'background.paper', borderRadius: '50%' }}
                    />
                  )}
                </Box>
              ))}
            </Stack>
          </Stack>
        )}
      </DetailView>

      <ConfirmDialog
        open={confirmOpen}
        title="Delete product?"
        description={`"${product?.name}" will be removed. This can't be undone.`}
        confirmText="Delete"
        destructive
        loading={deleteProduct.isPending}
        onClose={() => setConfirmOpen(false)}
        onConfirm={() =>
          deleteProduct.mutate(id, {
            onSuccess: () => navigate('/products'),
          })
        }
      />
    </Box>
  )
}
