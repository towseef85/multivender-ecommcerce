import { createTheme } from '@mui/material/styles'

const statusColors = {
  warning: { main: '#b45309', light: '#fef3c7', contrastText: '#78350f' },
  success: { main: '#15803d', light: '#dcfce7', contrastText: '#14532d' },
  info: { main: '#1d4ed8', light: '#dbeafe', contrastText: '#1e3a8a' },
  neutral: { main: '#525252', light: '#e5e5e5', contrastText: '#262626' },
  active: { main: '#7e22ce', light: '#f3e8ff', contrastText: '#581c87' },
}

const theme = createTheme({
  palette: {
    mode: 'light',
    primary: {
      main: '#1a4fa0',
      light: '#3d6cb5',
      dark: '#123a78',
      contrastText: '#ffffff',
    },
    error: {
      main: '#ba1c1c',
      light: '#d84c4c',
      dark: '#8f1414',
      contrastText: '#ffffff',
    },
    background: {
      default: '#f7f7f8',
      paper: '#ffffff',
    },
    divider: 'rgba(0,0,0,0.09)',
    status: statusColors,
  },
  shape: {
    borderRadius: 9,
  },
  typography: {
    fontFamily: '"Inter", "Roboto", "Helvetica", "Arial", sans-serif',
    h1: { fontWeight: 700 },
    h2: { fontWeight: 700 },
    h3: { fontWeight: 700 },
    h4: { fontWeight: 700 },
    h5: { fontWeight: 600 },
    h6: { fontWeight: 600 },
    button: { textTransform: 'none', fontWeight: 600 },
  },
  colorSchemes: {
    light: true,
    dark: {
      palette: {
        primary: {
          main: '#4d7fc9',
          light: '#7ea1d8',
          dark: '#2f5c9e',
          contrastText: '#ffffff',
        },
        error: {
          main: '#e05a5a',
          contrastText: '#ffffff',
        },
        background: {
          default: '#121212',
          paper: '#1a1a1a',
        },
        divider: 'rgba(255,255,255,0.12)',
        status: statusColors,
      },
    },
  },
  components: {
    MuiCssBaseline: {
      styleOverrides: {
        body: {
          backgroundColor: '#f7f7f8',
        },
      },
    },
    MuiPaper: {
      defaultProps: {
        elevation: 0,
      },
      styleOverrides: {
        root: {
          backgroundImage: 'none',
        },
        outlined: {
          borderColor: 'rgba(0,0,0,0.09)',
        },
      },
    },
    MuiCard: {
      defaultProps: {
        elevation: 0,
        variant: 'outlined',
      },
      styleOverrides: {
        root: {
          borderColor: 'rgba(0,0,0,0.09)',
          boxShadow: 'none',
        },
      },
    },
    MuiAppBar: {
      defaultProps: {
        elevation: 0,
        color: 'inherit',
      },
      styleOverrides: {
        root: {
          boxShadow: 'none',
          borderBottom: '1px solid rgba(0,0,0,0.09)',
        },
      },
    },
    MuiDrawer: {
      styleOverrides: {
        paper: {
          borderRight: '1px solid rgba(0,0,0,0.09)',
          backgroundImage: 'none',
        },
      },
    },
    MuiButton: {
      styleOverrides: {
        root: {
          borderRadius: 6,
        },
        contained: {
          boxShadow: 'none',
          '&:hover': { boxShadow: 'none' },
        },
      },
    },
    MuiChip: {
      styleOverrides: {
        root: {
          borderRadius: 6,
          fontWeight: 600,
        },
      },
    },
    MuiTableCell: {
      styleOverrides: {
        head: {
          fontWeight: 600,
          textTransform: 'uppercase',
          fontSize: '0.7rem',
          letterSpacing: '0.04em',
          color: 'rgba(0,0,0,0.6)',
          backgroundColor: '#fafafa',
        },
      },
    },
    MuiListSubheader: {
      styleOverrides: {
        root: {
          fontSize: '0.7rem',
          fontWeight: 700,
          textTransform: 'uppercase',
          letterSpacing: '0.05em',
          lineHeight: '2.2rem',
          backgroundColor: 'transparent',
        },
      },
    },
  },
})

export default theme
