import { Formik, Form } from 'formik'
import Paper from '@mui/material/Paper'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import Divider from '@mui/material/Divider'
import Grid from '@mui/material/Grid'
import Button from '@mui/material/Button'
import Skeleton from '@mui/material/Skeleton'
import CircularProgress from '@mui/material/CircularProgress'
import AppFormField from './AppFormField'

export function FieldGrid({ fields }) {
  return (
    <Grid container spacing={2.5}>
      {fields.map((field) => (
        <Grid key={field.name} size={{ xs: 12, md: field.gridSize ?? 6 }}>
          <AppFormField field={field} />
        </Grid>
      ))}
    </Grid>
  )
}

/**
 * Canonical Formik+Yup, field-config-driven form shell for full-page upsert screens.
 * `fields` may be a static array or a function of live Formik values, for conditional fields.
 */
export default function AppForm({
  title,
  subtitle,
  fields,
  initialValues,
  validationSchema,
  onSubmit,
  onCancel,
  isFetching = false,
  submitLabel = 'Save',
}) {
  return (
    <Paper variant="outlined" sx={{ p: { xs: 2, sm: 3 } }}>
      <Stack spacing={0.5} sx={{ mb: 2 }}>
        <Typography variant="h6">{title}</Typography>
        {subtitle && (
          <Typography variant="body2" color="text.secondary">
            {subtitle}
          </Typography>
        )}
      </Stack>
      <Divider sx={{ mb: 3 }} />

      {isFetching ? (
        <Grid container spacing={2.5}>
          {Array.from({ length: 6 }).map((_, index) => (
            <Grid key={index} size={{ xs: 12, md: 6 }}>
              <Skeleton variant="rounded" height={56} />
            </Grid>
          ))}
        </Grid>
      ) : (
        <Formik enableReinitialize initialValues={initialValues} validationSchema={validationSchema} onSubmit={onSubmit}>
          {({ isSubmitting, values }) => {
            const resolvedFields = typeof fields === 'function' ? fields(values) : fields

            return (
              <Form noValidate>
                <FieldGrid fields={resolvedFields} />

                <Stack direction="row" spacing={1.5} sx={{ mt: 4, justifyContent: 'flex-end' }}>
                  <Button onClick={onCancel} disabled={isSubmitting}>
                    Cancel
                  </Button>
                  <Button
                    type="submit"
                    variant="contained"
                    disabled={isSubmitting}
                    startIcon={isSubmitting ? <CircularProgress size={16} color="inherit" /> : null}
                  >
                    {submitLabel}
                  </Button>
                </Stack>
              </Form>
            )
          }}
        </Formik>
      )}
    </Paper>
  )
}
