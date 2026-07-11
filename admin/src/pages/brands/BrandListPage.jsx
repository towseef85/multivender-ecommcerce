import { useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import Button from '@mui/material/Button'
import AddIcon from '@mui/icons-material/Add'
import BrandingWatermarkOutlinedIcon from '@mui/icons-material/BrandingWatermarkOutlined'
import AdminPageLayout from '../../components/common/AdminPageLayout'
import DataTable from '../../components/common/DataTable'
import StatusChip from '../../components/common/StatusChip'
import SearchField from '../../components/common/SearchField'
import ConfirmDialog from '../../components/common/ConfirmDialog'
import { useServerTableState } from '../../hooks/useServerTableState'
import { usePagedBrands, useDeleteBrand } from '../../hooks/useBrands'

export default function BrandListPage() {
  const navigate = useNavigate()
  const table = useServerTableState()
  const [pendingDelete, setPendingDelete] = useState(null)

  const { data, isLoading } = usePagedBrands(table.queryParams)
  const deleteBrand = useDeleteBrand()

  const brands = data?.items ?? []
  const total = data?.total ?? 0

  const columns = useMemo(
    () => [
      { accessorKey: 'name', header: 'Name' },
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
      title="Brands"
      subtitle="Manage brands used to group products by manufacturer or label"
      icon={BrandingWatermarkOutlinedIcon}
      actions={
        <Button variant="contained" startIcon={<AddIcon />} onClick={() => navigate('/brands/new')}>
          Add Brand
        </Button>
      }
      filters={<SearchField value={table.search} onChange={table.setSearch} placeholder="Search brands..." />}
    >
      <DataTable
        columns={columns}
        data={brands}
        page={table.page}
        pageSize={table.pageSize}
        total={total}
        onPageChange={table.setPage}
        onPageSizeChange={table.setPageSize}
        isLoading={isLoading}
        emptyMessage="No brands found."
        onView={(row) => navigate(`/brands/${row.id}`)}
        onEdit={(row) => navigate(`/brands/${row.id}/edit`)}
        onDelete={(row) => setPendingDelete(row)}
      />

      <ConfirmDialog
        open={Boolean(pendingDelete)}
        title="Delete brand?"
        description={`"${pendingDelete?.name}" will be removed. This can't be undone.`}
        confirmText="Delete"
        destructive
        loading={deleteBrand.isPending}
        onClose={() => setPendingDelete(null)}
        onConfirm={() =>
          deleteBrand.mutate(pendingDelete.id, {
            onSuccess: () => setPendingDelete(null),
          })
        }
      />
    </AdminPageLayout>
  )
}
