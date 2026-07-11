import { useEffect, useState } from 'react'
import TextField from '@mui/material/TextField'
import InputAdornment from '@mui/material/InputAdornment'
import SearchOutlinedIcon from '@mui/icons-material/SearchOutlined'

export default function SearchField({ value, onChange, placeholder = 'Search...', debounceMs = 400, sx }) {
  const [draft, setDraft] = useState(value ?? '')

  useEffect(() => {
    const handle = setTimeout(() => {
      if (draft !== value) {
        onChange(draft)
      }
    }, debounceMs)

    return () => clearTimeout(handle)
    // eslint-disable-next-line react-hooks/exhaustive-deps -- only re-run when the draft changes
  }, [draft])

  return (
    <TextField
      size="small"
      value={draft}
      onChange={(e) => setDraft(e.target.value)}
      placeholder={placeholder}
      sx={{ minWidth: 240, ...sx }}
      InputProps={{
        startAdornment: (
          <InputAdornment position="start">
            <SearchOutlinedIcon fontSize="small" />
          </InputAdornment>
        ),
      }}
    />
  )
}
