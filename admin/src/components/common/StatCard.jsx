import Card from '@mui/material/Card'
import CardContent from '@mui/material/CardContent'
import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import Chip from '@mui/material/Chip'
import TrendingUpIcon from '@mui/icons-material/TrendingUp'
import TrendingDownIcon from '@mui/icons-material/TrendingDown'

export default function StatCard({ label, value, icon, color = 'primary', trend }) {
  const Icon = icon
  const isPositive = trend != null && trend >= 0

  return (
    <Card variant="outlined" sx={{ height: '100%' }}>
      <CardContent sx={{ display: 'flex', alignItems: 'center', gap: 1.75, p: 2.5 }}>
        {Icon && (
          <Box
            sx={{
              width: 44,
              height: 44,
              borderRadius: '50%',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              bgcolor: (theme) => theme.palette.status?.[color]?.light || `${color}.light`,
              color: (theme) => theme.palette.status?.[color]?.main || `${color}.main`,
              flexShrink: 0,
            }}
          >
            <Icon fontSize="small" />
          </Box>
        )}
        <Box sx={{ minWidth: 0 }}>
          <Typography variant="body2" color="text.secondary" noWrap>
            {label}
          </Typography>
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <Typography variant="h5" fontWeight={700} noWrap>
              {value}
            </Typography>
            {trend != null && (
              <Chip
                size="small"
                icon={isPositive ? <TrendingUpIcon fontSize="small" /> : <TrendingDownIcon fontSize="small" />}
                label={`${isPositive ? '+' : ''}${trend}%`}
                color={isPositive ? 'success' : 'error'}
                variant="outlined"
                sx={{ height: 22, '& .MuiChip-label': { px: 0.75, fontSize: 11 } }}
              />
            )}
          </Box>
        </Box>
      </CardContent>
    </Card>
  )
}
