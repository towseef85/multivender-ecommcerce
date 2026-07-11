import Card from '@mui/material/Card'
import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import Button from '@mui/material/Button'

export default function BulkActionToolbar({ selectedCount, onClear, children }) {
  if (!selectedCount) return null

  return (
    <Card
      variant="outlined"
      sx={{
        display: 'flex',
        alignItems: 'center',
        gap: 2,
        px: 2,
        py: 1.25,
        bgcolor: 'primary.main',
        color: 'primary.contrastText',
        borderColor: 'primary.dark',
      }}
    >
      <Typography variant="body2" fontWeight={600} sx={{ color: 'inherit' }}>
        {selectedCount} selected
      </Typography>
      <Button size="small" onClick={onClear} sx={{ color: 'inherit', textDecoration: 'underline' }}>
        Clear
      </Button>
      <Box sx={{ flexGrow: 1 }} />
      <Box sx={{ display: 'flex', gap: 1 }}>{children}</Box>
    </Card>
  )
}
