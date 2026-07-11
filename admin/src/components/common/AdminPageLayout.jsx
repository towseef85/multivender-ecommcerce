import Box from '@mui/material/Box'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import Card from '@mui/material/Card'
import CardContent from '@mui/material/CardContent'
import Grid from '@mui/material/Grid'
import Button from '@mui/material/Button'
import DownloadOutlinedIcon from '@mui/icons-material/DownloadOutlined'
import StatCard from './StatCard'

export default function AdminPageLayout({
  title,
  subtitle,
  icon,
  actions,
  onExportCsv,
  stats = [],
  filters,
  children,
}) {
  const Icon = icon

  return (
    <Box sx={{ p: { xs: 2, md: 3 }, display: 'flex', flexDirection: 'column', gap: { xs: 2, md: 3 } }}>
      <Stack
        direction={{ xs: 'column', sm: 'row' }}
        gap={2}
        alignItems={{ xs: 'stretch', sm: 'flex-start' }}
        justifyContent="space-between"
      >
        <Box sx={{ minWidth: 0, flex: '1 1 auto' }}>
          <Stack direction="row" alignItems="center" gap={1}>
            {Icon && <Icon color="action" />}
            <Typography variant="h5" fontWeight={700}>
              {title}
            </Typography>
          </Stack>
          {subtitle && (
            <Typography variant="body2" color="text.secondary">
              {subtitle}
            </Typography>
          )}
        </Box>
        <Stack direction="row" gap={1} flexWrap="wrap" sx={{ flex: '0 0 auto' }}>
          {onExportCsv && (
            <Button variant="outlined" startIcon={<DownloadOutlinedIcon />} onClick={onExportCsv}>
              Export CSV
            </Button>
          )}
          {actions}
        </Stack>
      </Stack>

      {stats.length > 0 && (
        <Grid container spacing={2}>
          {stats.map((stat) => (
            <Grid key={stat.label} size={{ xs: 12, sm: 6, md: 3 }}>
              <StatCard {...stat} />
            </Grid>
          ))}
        </Grid>
      )}

      {filters && (
        <Card variant="outlined">
          <CardContent sx={{ p: 2, '&:last-child': { pb: 2 } }}>
            <Stack direction="row" flexWrap="wrap" gap={2} alignItems="center">
              {filters}
            </Stack>
          </CardContent>
        </Card>
      )}

      {children}
    </Box>
  )
}
