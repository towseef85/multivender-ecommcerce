import { useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import Button from '@mui/material/Button'
import Select from '@mui/material/Select'
import MenuItem from '@mui/material/MenuItem'
import FormControl from '@mui/material/FormControl'
import AddIcon from '@mui/icons-material/Add'
import Inventory2OutlinedIcon from '@mui/icons-material/Inventory2Outlined'
import AdminPageLayout from '../../components/common/AdminPageLayout'
import DataTable from '../../components/common/DataTable'
import StatusChip from '../../components/common/StatusChip'
import SearchField from '../../components/common/SearchField'
import ConfirmDialog from '../../components/common/ConfirmDialog'
import { useServerTableState } from '../../hooks/useServerTableState'
import { useCategoriesDropdown } from '../../hooks/useCategories'
import { useDeleteProduct, usePagedProducts } from '../../hooks/useProducts'

export default function ProductsListPage() {
  const navigate = useNavigate()
  const table = useServerTableState({ initialFilters: { categoryId: '' } })
  const [pendingDelete, setPendingDelete] = useState(null)

  const { data: categoryOptions } = useCategoriesDropdown()
  const { data, isLoading } = usePagedProducts({
    ...table.queryParams,
    categoryId: table.filters.categoryId || undefined,
  })
  const deleteProduct = useDeleteProduct()

  const products = data?.items ?? []
  const total = data?.total ?? 0

  const columns = useMemo(
    () => [
      { accessorKey: 'name', header: 'Name' },
      { accessorKey: 'sku', header: 'SKU', cell: ({ row }) => row.original.sku || '—' },
      { accessorKey: 'categoryName', header: 'Category', cell: ({ row }) => row.original.categoryName || '—' },
      { accessorKey: 'brandName', header: 'Brand', cell: ({ row }) => row.original.brandName || '—' },
      {
        accessorKey: 'basePrice',
        header: 'Price',
        cell: ({ row }) => `$${Number(row.original.basePrice ?? 0).toFixed(2)}`,
      },
      {
        accessorKey: 'isActive',
        header: 'Status',
        cell: ({ row }) => <StatusChip status={row.original.isActive ? 'active' : 'inactive'} />,
      },
    ],
    []
  )

  return (
    <AdminPageLayout
      title="Products"
      subtitle="Manage catalog products across all vendors"
      icon={Inventory2OutlinedIcon}
      actions={
        <Button variant="contained" startIcon={<AddIcon />} onClick={() => navigate('/products/new')}>
          Add Product
        </Button>
      }
      filters={
        <>
          <SearchField value={table.search} onChange={table.setSearch} placeholder="Search products..." />
          <FormControl size="small" sx={{ minWidth: 200 }}>
            <Select
              displayEmpty
              value={table.filters.categoryId}
              onChange={(e) => table.updateFilter('categoryId', e.target.value)}
            >
              <MenuItem value="">All categories</MenuItem>
              {(categoryOptions ?? []).map((option) => (
                <MenuItem key={option.id} value={option.id}>
                  {option.name}
                </MenuItem>
              ))}
            </Select>
          </FormControl>
        </>
      }
    >
      <DataTable
        columns={columns}
        data={products}
        page={table.page}
        pageSize={table.pageSize}
        total={total}
        onPageChange={table.setPage}
        onPageSizeChange={table.setPageSize}
        isLoading={isLoading}
        emptyMessage="No products found."
        onView={(row) => navigate(`/products/${row.id}`)}
        onEdit={(row) => navigate(`/products/${row.id}/edit`)}
        onDelete={(row) => setPendingDelete(row)}
      />

      <ConfirmDialog
        open={Boolean(pendingDelete)}
        title="Delete product?"
        description={`"${pendingDelete?.name}" will be removed. This can't be undone.`}
        confirmText="Delete"
        destructive
        loading={deleteProduct.isPending}
        onClose={() => setPendingDelete(null)}
        onConfirm={() =>
          deleteProduct.mutate(pendingDelete.id, {
            onSuccess: () => setPendingDelete(null),
          })
        }
      />
    </AdminPageLayout>
  )
}
