import { useRef, useState } from 'react'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import CircularProgress from '@mui/material/CircularProgress'
import Dialog from '@mui/material/Dialog'
import IconButton from '@mui/material/IconButton'
import Stack from '@mui/material/Stack'
import Tooltip from '@mui/material/Tooltip'
import Typography from '@mui/material/Typography'
import CloseIcon from '@mui/icons-material/Close'
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutlineOutlined'
import StarIcon from '@mui/icons-material/Star'
import StarBorderIcon from '@mui/icons-material/StarBorder'
import UploadOutlinedIcon from '@mui/icons-material/UploadOutlined'

const THUMB_SIZE = 64

function Thumbnail({ src, onClick }) {
  if (!src) {
    return (
      <Box
        sx={{
          width: THUMB_SIZE,
          height: THUMB_SIZE,
          borderRadius: 1.5,
          border: '1px dashed',
          borderColor: 'divider',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          flexShrink: 0,
        }}
      >
        <Typography variant="caption" color="text.secondary">
          No image
        </Typography>
      </Box>
    )
  }

  return (
    <Box
      component="img"
      src={src}
      alt=""
      onClick={onClick}
      sx={{
        width: THUMB_SIZE,
        height: THUMB_SIZE,
        objectFit: 'contain',
        borderRadius: 1.5,
        border: '1px solid',
        borderColor: 'divider',
        bgcolor: 'action.hover',
        flexShrink: 0,
        cursor: onClick ? 'zoom-in' : 'default',
      }}
    />
  )
}

function ImageListRow({ src, isPrimary, onPreview, onSetPrimary, onDelete, deleting }) {
  return (
    <Stack direction="row" spacing={2} alignItems="center" sx={{ p: 1, border: '1px solid', borderColor: 'divider', borderRadius: 1.5 }}>
      <Thumbnail src={src} onClick={src ? onPreview : undefined} />

      <Box sx={{ flexGrow: 1 }}>
        {isPrimary && (
          <Stack direction="row" spacing={0.5} alignItems="center">
            <StarIcon sx={{ fontSize: 18 }} color="primary" />
            <Typography variant="body2" fontWeight={600} color="primary.main">
              Primary image
            </Typography>
          </Stack>
        )}
      </Box>

      {onSetPrimary && !isPrimary && (
        <Tooltip title="Set as primary">
          <IconButton size="small" onClick={onSetPrimary}>
            <StarBorderIcon fontSize="small" />
          </IconButton>
        </Tooltip>
      )}

      {onDelete && (
        <Tooltip title="Remove">
          <IconButton size="small" color="error" disabled={deleting} onClick={onDelete}>
            {deleting ? <CircularProgress size={18} /> : <DeleteOutlineIcon fontSize="small" />}
          </IconButton>
        </Tooltip>
      )}
    </Stack>
  )
}

function PreviewDialog({ src, onClose }) {
  return (
    <Dialog open={Boolean(src)} onClose={onClose} maxWidth="md">
      <Box sx={{ position: 'relative', lineHeight: 0 }}>
        <IconButton
          onClick={onClose}
          sx={{ position: 'absolute', top: 8, right: 8, bgcolor: 'background.paper', '&:hover': { bgcolor: 'background.paper' } }}
        >
          <CloseIcon />
        </IconButton>
        {src && <Box component="img" src={src} alt="" sx={{ display: 'block', maxWidth: '100%', maxHeight: '80vh' }} />}
      </Box>
    </Dialog>
  )
}

/**
 * Real file-upload widget backed by multipart POST/DELETE endpoints scoped to an entity id — unlike
 * AppFormField's "image" type (a plain URL text box). Only usable once the parent record has an id,
 * so callers should hide/disable this until after the first save on create.
 */
export default function ImageUploadField({
  multiple = false,
  imageUrl,
  onUpload,
  onDelete,
  images = [],
  onDeleteImage,
  onSetPrimary,
  uploading = false,
  deletingId = null,
  label,
}) {
  const inputRef = useRef(null)
  const [previewSrc, setPreviewSrc] = useState(null)

  function handleFilesSelected(e) {
    Array.from(e.target.files ?? []).forEach((file, index) => onUpload(file, index))
    e.target.value = ''
  }

  const uploadButton = (
    <Button
      size="small"
      variant="outlined"
      startIcon={uploading ? <CircularProgress size={16} /> : <UploadOutlinedIcon />}
      disabled={uploading}
      onClick={() => inputRef.current?.click()}
    >
      {label ?? (multiple ? 'Add images' : 'Upload image')}
    </Button>
  )

  const hiddenInput = (
    <input ref={inputRef} type="file" accept="image/jpeg,image/png,image/webp" multiple={multiple} hidden onChange={handleFilesSelected} />
  )

  if (multiple) {
    return (
      <Stack spacing={2}>
        <Stack spacing={1.5}>
          {images.map((image) => (
            <ImageListRow
              key={image.id}
              src={image.url}
              isPrimary={Boolean(image.isPrimary)}
              onPreview={() => setPreviewSrc(image.url)}
              onSetPrimary={onSetPrimary ? () => onSetPrimary(image) : undefined}
              onDelete={onDeleteImage ? () => onDeleteImage(image) : undefined}
              deleting={deletingId === image.id}
            />
          ))}
        </Stack>

        {uploadButton}
        {hiddenInput}
        <PreviewDialog src={previewSrc} onClose={() => setPreviewSrc(null)} />
      </Stack>
    )
  }

  return (
    <Stack spacing={2}>
      <ImageListRow
        src={imageUrl}
        isPrimary={false}
        onPreview={() => setPreviewSrc(imageUrl)}
        onDelete={imageUrl && onDelete ? onDelete : undefined}
      />

      {uploadButton}
      {hiddenInput}
      <PreviewDialog src={previewSrc} onClose={() => setPreviewSrc(null)} />
    </Stack>
  )
}
