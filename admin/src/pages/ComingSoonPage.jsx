import Box from '@mui/material/Box'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import ConstructionOutlinedIcon from '@mui/icons-material/ConstructionOutlined'
import { useLocation } from 'react-router-dom'

export default function ComingSoonPage() {
  const location = useLocation()

  return (
    <Box sx={{ p: { xs: 3, md: 6 }, display: 'flex', justifyContent: 'center' }}>
      <Stack spacing={2} alignItems="center" sx={{ textAlign: 'center', maxWidth: 420, mt: { xs: 4, md: 8 } }}>
        <ConstructionOutlinedIcon sx={{ fontSize: 48, color: 'text.secondary' }} />
        <Typography variant="h6">This screen isn't built yet</Typography>
        <Typography variant="body2" color="text.secondary">
          {location.pathname} is wired into the navigation but the page itself hasn't been implemented.
        </Typography>
      </Stack>
    </Box>
  )
}
