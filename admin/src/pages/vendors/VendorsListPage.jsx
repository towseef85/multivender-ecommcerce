import { useMemo, useState } from 'react'
import { format } from 'date-fns'
import TextField from '@mui/material/TextField'
import Select from '@mui/material/Select'
import MenuItem from '@mui/material/MenuItem'
import FormControl from '@mui/material/FormControl'
import InputAdornment from '@mui/material/InputAdornment'
import IconButton from '@mui/material/IconButton'
import Tooltip from '@mui/material/Tooltip'
import Stack from '@mui/material/Stack'
import SearchOutlinedIcon from '@mui/icons-material/SearchOutlined'
import StorefrontOutlinedIcon from '@mui/icons-material/StorefrontOutlined'
import CheckCircleOutlineIcon from '@mui/icons-material/CheckCircleOutlineOutlined'
import HighlightOffIcon from '@mui/icons-material/HighlightOff'
import PendingActionsOutlinedIcon from '@mui/icons-material/PendingActionsOutlined'
import VerifiedOutlinedIcon from '@mui/icons-material/VerifiedOutlined'
import AdminPageLayout from '../../components/common/AdminPageLayout'
import DataTable from '../../components/common/DataTable'
import StatusChip from '../../components/common/StatusChip'
import { useVendors, useVendorMutations } from '../../hooks/useVendors'

const STATUS_OPTIONS = [
  { value: 'all', label: 'All statuses' },
  { value: 'pending', label: 'Pending' },
  { value: 'approved', label: 'Approved' },
  { value: 'rejected', label: 'Rejected' },
]

export default function VendorsListPage({ defaultStatus = 'all' }) {
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState(defaultStatus)
  const [page, setPage] = useState(0)
  const [pageSize, setPageSize] = useState(10)

  const params = useMemo(
    () => ({ search: search || undefined, status: status === 'all' ? undefined : status, page: page + 1, pageSize }),
    [search, status, page, pageSize]
  )

  const { data, isLoading } = useVendors(params)
  const { approve, reject } = useVendorMutations()

  const vendors = data?.items ?? []
  const total = data?.total ?? 0

  const stats = [
    { label: 'Total Vendors', value: total, icon: StorefrontOutlinedIcon, color: 'info' },
    { label: 'Pending Review', value: vendors.filter((v) => v.status === 'pending').length, icon: PendingActionsOutlinedIcon, color: 'warning' },
    { label: 'Approved', value: vendors.filter((v) => v.status === 'approved').length, icon: VerifiedOutlinedIcon, color: 'success' },
    { label: 'Rejected', value: vendors.filter((v) => v.status === 'rejected').length, icon: HighlightOffIcon, color: 'neutral' },
  ]

  const columns = [
    { accessorKey: 'name', header: 'Name' },
    { accessorKey: 'slug', header: 'Slug' },
    {
      accessorKey: 'status',
      header: 'Status',
      cell: ({ row }) => <StatusChip status={row.original.status} />,
    },
    {
      accessorKey: 'createdAt',
      header: 'Created',
      cell: ({ row }) => (row.original.createdAt ? format(new Date(row.original.createdAt), 'MMM d, yyyy') : '—'),
    },
    {
      id: 'actions',
      header: 'Actions',
      cell: ({ row }) =>
        row.original.status === 'pending' ? (
          <Stack direction="row" spacing={0.5}>
            <Tooltip title="Approve">
              <IconButton size="small" color="success" onClick={() => approve.mutate(row.original.id)}>
                <CheckCircleOutlineIcon fontSize="small" />
              </IconButton>
            </Tooltip>
            <Tooltip title="Reject">
              <IconButton size="small" color="error" onClick={() => reject.mutate(row.original.id)}>
                <HighlightOffIcon fontSize="small" />
              </IconButton>
            </Tooltip>
          </Stack>
        ) : (
          '—'
        ),
    },
  ]

  return (
    <AdminPageLayout
      title="Vendors"
      subtitle="Manage marketplace vendors and their approval status"
      icon={StorefrontOutlinedIcon}
      stats={stats}
      filters={
        <>
          <TextField
            size="small"
            placeholder="Search vendors..."
            value={search}
            onChange={(e) => { setSearch(e.target.value); setPage(0) }}
            sx={{ minWidth: 240 }}
            InputProps={{
              startAdornment: (
                <InputAdornment position="start">
                  <SearchOutlinedIcon fontSize="small" />
                </InputAdornment>
              ),
            }}
          />
          <FormControl size="small" sx={{ minWidth: 180 }}>
            <Select value={status} onChange={(e) => { setStatus(e.target.value); setPage(0) }}>
              {STATUS_OPTIONS.map((opt) => (
                <MenuItem key={opt.value} value={opt.value}>{opt.label}</MenuItem>
              ))}
            </Select>
          </FormControl>
        </>
      }
    >
      <DataTable
        columns={columns}
        data={vendors}
        page={page}
        pageSize={pageSize}
        total={total}
        onPageChange={setPage}
        onPageSizeChange={setPageSize}
        isLoading={isLoading}
        emptyMessage="No vendors found."
      />
    </AdminPageLayout>
  )
}
