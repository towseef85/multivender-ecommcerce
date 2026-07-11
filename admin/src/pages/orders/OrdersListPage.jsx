import { useMemo, useState } from 'react'
import { format } from 'date-fns'
import TextField from '@mui/material/TextField'
import Select from '@mui/material/Select'
import MenuItem from '@mui/material/MenuItem'
import FormControl from '@mui/material/FormControl'
import InputAdornment from '@mui/material/InputAdornment'
import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import Dialog from '@mui/material/Dialog'
import DialogTitle from '@mui/material/DialogTitle'
import DialogContent from '@mui/material/DialogContent'
import DialogActions from '@mui/material/DialogActions'
import Typography from '@mui/material/Typography'
import Divider from '@mui/material/Divider'
import Table from '@mui/material/Table'
import TableBody from '@mui/material/TableBody'
import TableCell from '@mui/material/TableCell'
import TableHead from '@mui/material/TableHead'
import TableRow from '@mui/material/TableRow'
import Checkbox from '@mui/material/Checkbox'
import FormControlLabel from '@mui/material/FormControlLabel'
import CircularProgress from '@mui/material/CircularProgress'
import SearchOutlinedIcon from '@mui/icons-material/SearchOutlined'
import ShoppingCartOutlinedIcon from '@mui/icons-material/ShoppingCartOutlined'
import VisibilityOutlinedIcon from '@mui/icons-material/VisibilityOutlined'
import PaidOutlinedIcon from '@mui/icons-material/PaidOutlined'
import LocalShippingOutlinedIcon from '@mui/icons-material/LocalShippingOutlined'
import PendingActionsOutlinedIcon from '@mui/icons-material/PendingActionsOutlined'
import AdminPageLayout from '../../components/common/AdminPageLayout'
import DataTable from '../../components/common/DataTable'
import StatusChip from '../../components/common/StatusChip'
import { useOrders, useOrderMutations } from '../../hooks/useOrders'

const STATUS_OPTIONS = [
  { value: 'all', label: 'All statuses' },
  { value: 'pending', label: 'Pending' },
  { value: 'confirmed', label: 'Confirmed' },
  { value: 'processing', label: 'Processing' },
  { value: 'shipped', label: 'Shipped' },
  { value: 'delivered', label: 'Delivered' },
  { value: 'cancelled', label: 'Cancelled' },
]

export default function OrdersListPage() {
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState('all')
  const [date, setDate] = useState('')
  const [page, setPage] = useState(0)
  const [pageSize, setPageSize] = useState(10)
  const [selectedOrder, setSelectedOrder] = useState(null)
  const [overrideOrder, setOverrideOrder] = useState(null)
  const [overrideStatusValue, setOverrideStatusValue] = useState('delivered')
  const [overrideReason, setOverrideReason] = useState('')
  const [notifyCustomer, setNotifyCustomer] = useState(true)

  const params = useMemo(
    () => ({
      search: search || undefined,
      status: status === 'all' ? undefined : status,
      date: date || undefined,
      page: page + 1,
      pageSize,
    }),
    [search, status, date, page, pageSize]
  )

  const { data, isLoading } = useOrders(params)
  const { overrideStatus } = useOrderMutations()

  const orders = data?.items ?? []
  const total = data?.total ?? 0

  const stats = [
    { label: 'Total Orders', value: total, icon: ShoppingCartOutlinedIcon, color: 'info' },
    { label: 'Pending', value: orders.filter((o) => o.status === 'pending').length, icon: PendingActionsOutlinedIcon, color: 'warning' },
    { label: 'Shipped', value: orders.filter((o) => o.status === 'shipped').length, icon: LocalShippingOutlinedIcon, color: 'active' },
    { label: 'Revenue', value: `$${orders.reduce((sum, o) => sum + Number(o.total ?? 0), 0).toLocaleString()}`, icon: PaidOutlinedIcon, color: 'success' },
  ]

  const columns = [
    { accessorKey: 'orderNumber', header: 'Order #' },
    { accessorKey: 'customerName', header: 'Customer' },
    {
      accessorKey: 'total',
      header: 'Total',
      cell: ({ row }) => `$${Number(row.original.total ?? 0).toFixed(2)}`,
    },
    {
      accessorKey: 'status',
      header: 'Status',
      cell: ({ row }) => <StatusChip status={row.original.status} />,
    },
    {
      accessorKey: 'createdAt',
      header: 'Date',
      cell: ({ row }) => (row.original.createdAt ? format(new Date(row.original.createdAt), 'MMM d, yyyy') : '—'),
    },
    {
      id: 'actions',
      header: 'Actions',
      cell: ({ row }) => (
        <Button size="small" startIcon={<VisibilityOutlinedIcon fontSize="small" />} onClick={() => setSelectedOrder(row.original)}>
          View
        </Button>
      ),
    },
  ]

  const handleOverrideSubmit = () => {
    overrideStatus.mutate(
      { id: overrideOrder.id, status: overrideStatusValue, reason: overrideReason, notify: notifyCustomer },
      {
        onSuccess: () => {
          setOverrideOrder(null)
          setOverrideReason('')
        },
      }
    )
  }

  return (
    <AdminPageLayout
      title="Orders"
      subtitle="Track and manage all marketplace orders"
      icon={ShoppingCartOutlinedIcon}
      stats={stats}
      filters={
        <>
          <TextField
            size="small"
            placeholder="Search orders..."
            value={search}
            onChange={(e) => { setSearch(e.target.value); setPage(0) }}
            sx={{ minWidth: 220 }}
            InputProps={{
              startAdornment: (
                <InputAdornment position="start">
                  <SearchOutlinedIcon fontSize="small" />
                </InputAdornment>
              ),
            }}
          />
          <FormControl size="small" sx={{ minWidth: 170 }}>
            <Select value={status} onChange={(e) => { setStatus(e.target.value); setPage(0) }}>
              {STATUS_OPTIONS.map((opt) => (
                <MenuItem key={opt.value} value={opt.value}>{opt.label}</MenuItem>
              ))}
            </Select>
          </FormControl>
          <TextField
            size="small"
            type="date"
            value={date}
            onChange={(e) => { setDate(e.target.value); setPage(0) }}
          />
        </>
      }
    >
      <DataTable
        columns={columns}
        data={orders}
        page={page}
        pageSize={pageSize}
        total={total}
        onPageChange={setPage}
        onPageSizeChange={setPageSize}
        isLoading={isLoading}
        emptyMessage="No orders found."
      />

      <Dialog open={Boolean(selectedOrder)} onClose={() => setSelectedOrder(null)} fullWidth maxWidth="sm">
        <DialogTitle>Order {selectedOrder?.orderNumber}</DialogTitle>
        <DialogContent dividers>
          <Typography variant="body2" color="text.secondary">Customer</Typography>
          <Typography variant="body1" sx={{ mb: 2 }}>{selectedOrder?.customerName}</Typography>

          <Typography variant="subtitle2" fontWeight={700} sx={{ mb: 1 }}>Items</Typography>
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>Item</TableCell>
                <TableCell align="right">Qty</TableCell>
                <TableCell align="right">Price</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {(selectedOrder?.items ?? []).length > 0 ? (
                selectedOrder.items.map((item, i) => (
                  <TableRow key={i}>
                    <TableCell>{item.name}</TableCell>
                    <TableCell align="right">{item.quantity}</TableCell>
                    <TableCell align="right">${Number(item.price ?? 0).toFixed(2)}</TableCell>
                  </TableRow>
                ))
              ) : (
                <TableRow>
                  <TableCell colSpan={3} align="center">
                    <Typography variant="body2" color="text.secondary">No items to display.</Typography>
                  </TableCell>
                </TableRow>
              )}
            </TableBody>
          </Table>
          <Divider sx={{ my: 2 }} />
          <Stack direction="row" justifyContent="space-between">
            <Typography fontWeight={700}>Total</Typography>
            <Typography fontWeight={700}>${Number(selectedOrder?.total ?? 0).toFixed(2)}</Typography>
          </Stack>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 2 }}>
          <Button
            variant="outlined"
            onClick={() => {
              setOverrideOrder(selectedOrder)
              setOverrideStatusValue(selectedOrder?.status || 'delivered')
              setSelectedOrder(null)
            }}
          >
            Override Status
          </Button>
          <Button onClick={() => setSelectedOrder(null)}>Close</Button>
        </DialogActions>
      </Dialog>

      <Dialog open={Boolean(overrideOrder)} onClose={() => setOverrideOrder(null)} fullWidth maxWidth="sm">
        <DialogTitle>Override Order Status</DialogTitle>
        <DialogContent dividers sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
          <FormControl fullWidth>
            <Select value={overrideStatusValue} onChange={(e) => setOverrideStatusValue(e.target.value)}>
              {STATUS_OPTIONS.filter((o) => o.value !== 'all').map((opt) => (
                <MenuItem key={opt.value} value={opt.value}>{opt.label}</MenuItem>
              ))}
            </Select>
          </FormControl>
          <TextField
            label="Reason"
            multiline
            minRows={3}
            value={overrideReason}
            onChange={(e) => setOverrideReason(e.target.value)}
            fullWidth
          />
          <FormControlLabel
            control={<Checkbox checked={notifyCustomer} onChange={(e) => setNotifyCustomer(e.target.checked)} />}
            label="Notify customer of this change"
          />
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 2 }}>
          <Button onClick={() => setOverrideOrder(null)} disabled={overrideStatus.isPending}>Cancel</Button>
          <Button
            variant="contained"
            onClick={handleOverrideSubmit}
            disabled={!overrideReason || overrideStatus.isPending}
            startIcon={overrideStatus.isPending ? <CircularProgress size={16} color="inherit" /> : null}
          >
            Confirm Override
          </Button>
        </DialogActions>
      </Dialog>
    </AdminPageLayout>
  )
}
