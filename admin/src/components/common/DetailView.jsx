import Paper from '@mui/material/Paper'
import Stack from '@mui/material/Stack'
import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import Divider from '@mui/material/Divider'
import Button from '@mui/material/Button'
import IconButton from '@mui/material/IconButton'
import Tooltip from '@mui/material/Tooltip'
import ArrowBackIcon from '@mui/icons-material/ArrowBack'
import EditOutlinedIcon from '@mui/icons-material/EditOutlined'
import DetailField from './DetailField'

/**
 * Read-only "detail" screen counterpart to AppForm — a label+value grid driven by the same
 * field-config shape, plus a header with a back button and an optional Edit action / extra
 * header actions (e.g. Delete). Reusable across Category/Brand/future entities.
 */
export default function DetailView({
  title,
  subtitle,
  icon,
  fields = [],
  onBack,
  onEdit,
  editLabel = 'Edit',
  actions,
  media,
  isLoading = false,
  children,
}) {
  const Icon = icon

  return (
    <Stack spacing={2.5}>
      <Stack direction="row" flexWrap="wrap" gap={2} alignItems="flex-start" justifyContent="space-between">
        <Stack direction="row" alignItems="flex-start" gap={1.5} sx={{ minWidth: 0 }}>
          {onBack && (
            <Tooltip title="Back">
              <IconButton onClick={onBack} sx={{ mt: 0.25 }}>
                <ArrowBackIcon fontSize="small" />
              </IconButton>
            </Tooltip>
          )}
          <Box sx={{ minWidth: 0 }}>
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
        </Stack>
        <Stack direction="row" gap={1} flexWrap="wrap">
          {actions}
          {onEdit && (
            <Button variant="contained" startIcon={<EditOutlinedIcon />} onClick={onEdit}>
              {editLabel}
            </Button>
          )}
        </Stack>
      </Stack>

      <Paper variant="outlined" sx={{ p: { xs: 2, sm: 3 } }}>
        {isLoading ? (
          <Typography variant="body2" color="text.secondary">
            Loading...
          </Typography>
        ) : (
          <Stack spacing={3}>
            {media && <Box>{media}</Box>}
            <Box
              sx={{
                display: 'grid',
                gridTemplateColumns: 'repeat(12, 1fr)',
                columnGap: 3,
                rowGap: 2.5,
              }}
            >
              {fields.map((field) => (
                <DetailField key={field.label} {...field} />
              ))}
            </Box>
            {children && (
              <>
                <Divider />
                {children}
              </>
            )}
          </Stack>
        )}
      </Paper>
    </Stack>
  )
}
