import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import { format } from 'date-fns'

function formatValue(value, type) {
  if (value === null || value === undefined || value === '') return '—'
  if (type === 'date') {
    const date = new Date(value)
    return Number.isNaN(date.getTime()) ? '—' : format(date, 'MMM d, yyyy')
  }
  if (type === 'boolean') return value ? 'Yes' : 'No'
  return value
}

export default function DetailField({ label, value, type, node, gridSize }) {
  return (
    <Box sx={{ gridColumn: { xs: 'span 12', md: `span ${gridSize ?? 6}` } }}>
      <Typography variant="caption" color="text.secondary" sx={{ textTransform: 'uppercase', letterSpacing: '0.04em', fontWeight: 600 }}>
        {label}
      </Typography>
      <Box sx={{ mt: 0.25 }}>
        {node ?? (
          <Typography variant="body2" sx={{ wordBreak: 'break-word' }}>
            {formatValue(value, type)}
          </Typography>
        )}
      </Box>
    </Box>
  )
}
