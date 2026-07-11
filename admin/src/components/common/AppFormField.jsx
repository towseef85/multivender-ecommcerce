import { useField } from 'formik'
import TextField from '@mui/material/TextField'
import MenuItem from '@mui/material/MenuItem'
import FormControlLabel from '@mui/material/FormControlLabel'
import Checkbox from '@mui/material/Checkbox'
import Box from '@mui/material/Box'

function errorProps(meta) {
  const hasError = Boolean(meta.touched && meta.error)
  return { error: hasError, helperText: hasError ? meta.error : undefined }
}

export default function AppFormField({ field }) {
  const [formikField, meta, helpers] = useField(field.name)

  if (field.type === 'checkbox') {
    return (
      <FormControlLabel
        control={
          <Checkbox checked={Boolean(formikField.value)} onChange={(e) => helpers.setValue(e.target.checked)} />
        }
        label={field.label}
        disabled={field.disabled}
      />
    )
  }

  if (field.type === 'select') {
    return (
      <TextField
        select
        fullWidth
        size="small"
        label={field.label}
        required={field.required}
        disabled={field.disabled}
        {...formikField}
        value={formikField.value ?? ''}
        {...errorProps(meta)}
        helperText={errorProps(meta).helperText ?? field.helperText}
      >
        {(field.options ?? []).map((option) => (
          <MenuItem key={option.value} value={option.value}>
            {option.label}
          </MenuItem>
        ))}
      </TextField>
    )
  }

  if (field.type === 'image') {
    return (
      <Box>
        <TextField
          fullWidth
          size="small"
          label={field.label}
          placeholder="https://... (or upload after saving)"
          disabled={field.disabled}
          {...formikField}
          value={formikField.value ?? ''}
          {...errorProps(meta)}
          helperText={errorProps(meta).helperText ?? field.helperText}
        />
        {formikField.value && (
          <Box
            component="img"
            src={formikField.value}
            alt={field.label}
            sx={{ mt: 1, width: 80, height: 80, objectFit: 'cover', borderRadius: 1.5, border: '1px solid', borderColor: 'divider' }}
          />
        )}
      </Box>
    )
  }

  return (
    <TextField
      fullWidth
      size="small"
      type={field.type === 'number' ? 'number' : field.type === 'date' ? 'date' : 'text'}
      multiline={field.type === 'textarea'}
      minRows={field.type === 'textarea' ? 3 : undefined}
      label={field.label}
      required={field.required}
      disabled={field.disabled}
      InputLabelProps={field.type === 'date' ? { shrink: true } : undefined}
      {...formikField}
      value={formikField.value ?? ''}
      {...errorProps(meta)}
      helperText={errorProps(meta).helperText ?? field.helperText}
    />
  )
}
