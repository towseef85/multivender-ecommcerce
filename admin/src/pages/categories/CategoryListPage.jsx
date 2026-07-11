import { useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import Button from '@mui/material/Button'
import Select from '@mui/material/Select'
import MenuItem from '@mui/material/MenuItem'
import FormControl from '@mui/material/FormControl'
import AddIcon from '@mui/icons-material/Add'
import CategoryOutlinedIcon from '@mui/icons-material/CategoryOutlined'
import AdminPageLayout from '../../components/common/AdminPageLayout'
import DataTable from '../../components/common/DataTable'
import StatusChip from '../../components/common/StatusChip'
import SearchField from '../../components/common/SearchField'
import ConfirmDialog from '../../components/common/ConfirmDialog'
import { useServerTableState } from '../../hooks/useServerTableState'
import { usePagedCategories, useDeleteCategory, useCategoriesDropdown } from '../../hooks/useCategories'

export default function CategoryListPage() {
  const navigate = useNavigate()
  const table = useServerTableState({ initialFilters: { parentCategoryId: '' } })
  const [pendingDelete, setPendingDelete] = useState(null)

  const { data: parentOptions } = useCategoriesDropdown()
  const { data, isLoading } = usePagedCategories({
    ...table.queryParams,
    parentCategoryId: table.filters.parentCategoryId || undefined,
  })
  const deleteCategory = useDeleteCategory()

  const categories = data?.items ?? []
  const total = data?.total ?? 0

  const columns = useMemo(
    () => [
      { accessorKey: 'name', header: 'Name' },
      { accessorKey: 'parentCategoryName', header: 'Parent', cell: ({ row }) => row.original.parentCategoryName || '—' },
      { accessorKey: 'sortOrder', header: 'Sort Order' },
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
      title="Categories"
      subtitle="Organize your product catalog"
      icon={CategoryOutlinedIcon}
      actions={
        <Button variant="contained" startIcon={<AddIcon />} onClick={() => navigate('/categories/new')}>
          Add Category
        </Button>
      }
      filters={
        <>
          <SearchField value={table.search} onChange={table.setSearch} placeholder="Search categories..." />
          <FormControl size="small" sx={{ minWidth: 200 }}>
            <Select
              displayEmpty
              value={table.filters.parentCategoryId}
              onChange={(e) => table.updateFilter('parentCategoryId', e.target.value)}
            >
              <MenuItem value="">All parent categories</MenuItem>
              {(parentOptions ?? []).map((option) => (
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
        data={categories}
        page={table.page}
        pageSize={table.pageSize}
        total={total}
        onPageChange={table.setPage}
        onPageSizeChange={table.setPageSize}
        isLoading={isLoading}
        emptyMessage="No categories found."
        onView={(row) => navigate(`/categories/${row.id}`)}
        onEdit={(row) => navigate(`/categories/${row.id}/edit`)}
        onDelete={(row) => setPendingDelete(row)}
      />

      <ConfirmDialog
        open={Boolean(pendingDelete)}
        title="Delete category?"
        description={`"${pendingDelete?.name}" will be removed. This can't be undone.`}
        confirmText="Delete"
        destructive
        loading={deleteCategory.isPending}
        onClose={() => setPendingDelete(null)}
        onConfirm={() =>
          deleteCategory.mutate(pendingDelete.id, {
            onSuccess: () => setPendingDelete(null),
          })
        }
      />
    </AdminPageLayout>
  )
}
