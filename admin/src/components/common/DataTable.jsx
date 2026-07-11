import { useMemo, useState } from 'react'
import { getCoreRowModel, useReactTable, flexRender } from '@tanstack/react-table'
import Table from '@mui/material/Table'
import TableBody from '@mui/material/TableBody'
import TableCell from '@mui/material/TableCell'
import TableContainer from '@mui/material/TableContainer'
import TableHead from '@mui/material/TableHead'
import TableRow from '@mui/material/TableRow'
import TablePagination from '@mui/material/TablePagination'
import Checkbox from '@mui/material/Checkbox'
import Paper from '@mui/material/Paper'
import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import CircularProgress from '@mui/material/CircularProgress'
import Stack from '@mui/material/Stack'
import IconButton from '@mui/material/IconButton'
import Tooltip from '@mui/material/Tooltip'
import Menu from '@mui/material/Menu'
import MenuItem from '@mui/material/MenuItem'
import ListItemIcon from '@mui/material/ListItemIcon'
import ListItemText from '@mui/material/ListItemText'
import VisibilityOutlinedIcon from '@mui/icons-material/VisibilityOutlined'
import EditOutlinedIcon from '@mui/icons-material/EditOutlined'
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutlineOutlined'
import MoreVertIcon from '@mui/icons-material/MoreVert'

function RowActionsCell({ row, onView, onEdit, onDelete, canDeleteRow, additionalActions = [] }) {
  const [anchorEl, setAnchorEl] = useState(null)
  const visibleExtras = additionalActions.filter((action) => !action.hidden?.(row))
  const deleteAllowed = canDeleteRow ? canDeleteRow(row) : true

  return (
    <Stack direction="row" spacing={0.5} justifyContent="flex-end">
      {onView && (
        <Tooltip title="View">
          <IconButton size="small" onClick={() => onView(row)}>
            <VisibilityOutlinedIcon fontSize="small" />
          </IconButton>
        </Tooltip>
      )}
      {onEdit && (
        <Tooltip title="Edit">
          <IconButton size="small" onClick={() => onEdit(row)}>
            <EditOutlinedIcon fontSize="small" />
          </IconButton>
        </Tooltip>
      )}
      {onDelete && (
        <Tooltip title={deleteAllowed ? 'Delete' : "Can't delete"}>
          <span>
            <IconButton size="small" color="error" onClick={() => onDelete(row)} disabled={!deleteAllowed}>
              <DeleteOutlineIcon fontSize="small" />
            </IconButton>
          </span>
        </Tooltip>
      )}
      {visibleExtras.length > 0 && (
        <>
          <IconButton size="small" onClick={(e) => setAnchorEl(e.currentTarget)}>
            <MoreVertIcon fontSize="small" />
          </IconButton>
          <Menu anchorEl={anchorEl} open={Boolean(anchorEl)} onClose={() => setAnchorEl(null)}>
            {visibleExtras.map((action) => (
              <MenuItem
                key={action.key}
                onClick={() => {
                  setAnchorEl(null)
                  action.onClick(row)
                }}
              >
                <ListItemIcon>
                  <action.icon fontSize="small" />
                </ListItemIcon>
                <ListItemText>{action.label}</ListItemText>
              </MenuItem>
            ))}
          </Menu>
        </>
      )}
    </Stack>
  )
}

export default function DataTable({
  columns,
  data,
  page = 0,
  pageSize = 10,
  total = 0,
  onPageChange,
  onPageSizeChange,
  selectable = false,
  selectedIds = [],
  onSelectionChange,
  getRowId = (row) => row.id,
  isLoading = false,
  emptyMessage = 'No records found.',
  onView,
  onEdit,
  onDelete,
  canDeleteRow,
  additionalActions,
}) {
  const hasRowActions = Boolean(onView || onEdit || onDelete || additionalActions?.length)

  const tableColumns = useMemo(() => {
    let cols = columns
    if (hasRowActions) {
      cols = [
        ...cols,
        {
          id: '__actions',
          header: '',
          cell: ({ row }) => (
            <RowActionsCell
              row={row.original}
              onView={onView}
              onEdit={onEdit}
              onDelete={onDelete}
              canDeleteRow={canDeleteRow}
              additionalActions={additionalActions}
            />
          ),
        },
      ]
    }
    if (!selectable) return cols
    return [
      {
        id: '__select',
        header: () => (
          <Checkbox
            size="small"
            indeterminate={selectedIds.length > 0 && selectedIds.length < data.length}
            checked={data.length > 0 && selectedIds.length === data.length}
            onChange={(e) => {
              if (e.target.checked) {
                onSelectionChange?.(data.map(getRowId))
              } else {
                onSelectionChange?.([])
              }
            }}
          />
        ),
        cell: ({ row }) => {
          const id = getRowId(row.original)
          const checked = selectedIds.includes(id)
          return (
            <Checkbox
              size="small"
              checked={checked}
              onChange={(e) => {
                if (e.target.checked) {
                  onSelectionChange?.([...selectedIds, id])
                } else {
                  onSelectionChange?.(selectedIds.filter((sid) => sid !== id))
                }
              }}
            />
          )
        },
      },
      ...cols,
    ]
  }, [columns, selectable, selectedIds, data, onSelectionChange, getRowId, hasRowActions, onView, onEdit, onDelete, canDeleteRow, additionalActions])

  const table = useReactTable({
    data,
    columns: tableColumns,
    getCoreRowModel: getCoreRowModel(),
  })

  return (
    <Paper variant="outlined">
      <TableContainer>
        <Table size="small">
          <TableHead>
            {table.getHeaderGroups().map((headerGroup) => (
              <TableRow key={headerGroup.id}>
                {headerGroup.headers.map((header) => (
                  <TableCell key={header.id} sx={{ width: header.column.id === '__select' ? 48 : undefined }}>
                    {header.isPlaceholder ? null : flexRender(header.column.columnDef.header, header.getContext())}
                  </TableCell>
                ))}
              </TableRow>
            ))}
          </TableHead>
          <TableBody>
            {isLoading ? (
              <TableRow>
                <TableCell colSpan={tableColumns.length} align="center" sx={{ py: 6 }}>
                  <CircularProgress size={28} />
                </TableCell>
              </TableRow>
            ) : table.getRowModel().rows.length === 0 ? (
              <TableRow>
                <TableCell colSpan={tableColumns.length} align="center" sx={{ py: 6 }}>
                  <Typography variant="body2" color="text.secondary">
                    {emptyMessage}
                  </Typography>
                </TableCell>
              </TableRow>
            ) : (
              table.getRowModel().rows.map((row) => (
                <TableRow key={row.id} hover>
                  {row.getVisibleCells().map((cell) => (
                    <TableCell key={cell.id}>
                      {flexRender(cell.column.columnDef.cell, cell.getContext())}
                    </TableCell>
                  ))}
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </TableContainer>
      {onPageChange && (
        <Box sx={{ borderTop: 1, borderColor: 'divider' }}>
          <TablePagination
            component="div"
            count={total}
            page={page}
            onPageChange={(_, newPage) => onPageChange(newPage)}
            rowsPerPage={pageSize}
            onRowsPerPageChange={(e) => onPageSizeChange?.(parseInt(e.target.value, 10))}
            rowsPerPageOptions={[10, 25, 50]}
          />
        </Box>
      )}
    </Paper>
  )
}
