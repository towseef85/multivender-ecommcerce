import Chip from '@mui/material/Chip'

const STATUS_MAP = {
  pending: 'warning',
  processing: 'info',
  confirmed: 'info',
  shipped: 'active',
  delivered: 'success',
  approved: 'success',
  active: 'success',
  cancelled: 'error',
  rejected: 'error',
  inactive: 'neutral',
}

export function statusColor(status) {
  return STATUS_MAP[String(status || '').toLowerCase()] || 'neutral'
}

export default function StatusChip({ status, size = 'small' }) {
  const key = statusColor(status)
  const label = String(status || 'unknown')
    .split('_')
    .map((w) => w.charAt(0).toUpperCase() + w.slice(1))
    .join(' ')

  return (
    <Chip
      label={label}
      size={size}
      sx={(theme) => {
        const palette = theme.palette.status?.[key]
        if (key === 'error') {
          return {
            bgcolor: theme.palette.error.light + '22',
            color: theme.palette.error.dark,
            border: `1px solid ${theme.palette.error.light}`,
          }
        }
        return {
          bgcolor: palette?.light,
          color: palette?.contrastText || palette?.main,
          border: `1px solid ${palette?.main}33`,
        }
      }}
    />
  )
}
