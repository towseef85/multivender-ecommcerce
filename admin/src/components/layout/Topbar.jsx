import { useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { useQueryClient } from '@tanstack/react-query'
import AppBar from '@mui/material/AppBar'
import Toolbar from '@mui/material/Toolbar'
import IconButton from '@mui/material/IconButton'
import Badge from '@mui/material/Badge'
import Popover from '@mui/material/Popover'
import Menu from '@mui/material/Menu'
import MenuItem from '@mui/material/MenuItem'
import ListItemIcon from '@mui/material/ListItemIcon'
import ListItemText from '@mui/material/ListItemText'
import Avatar from '@mui/material/Avatar'
import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import Breadcrumbs from '@mui/material/Breadcrumbs'
import Divider from '@mui/material/Divider'
import MenuOutlinedIcon from '@mui/icons-material/MenuOutlined'
import NotificationsNoneOutlinedIcon from '@mui/icons-material/NotificationsNoneOutlined'
import PersonOutlineOutlinedIcon from '@mui/icons-material/PersonOutlineOutlined'
import LogoutOutlinedIcon from '@mui/icons-material/LogoutOutlined'

const placeholderNotifications = [
  { id: 1, title: 'New vendor application', detail: 'Acme Supplies submitted documents for review.' },
  { id: 2, title: 'Order flagged', detail: 'Order #10245 was flagged for manual review.' },
  { id: 3, title: 'Low stock alert', detail: '12 products are below the reorder threshold.' },
]

function formatSegment(segment) {
  return segment
    .split('-')
    .map((w) => w.charAt(0).toUpperCase() + w.slice(1))
    .join(' ')
}

export default function Topbar({ onToggleSidebar, user }) {
  const location = useLocation()
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const [notifAnchor, setNotifAnchor] = useState(null)
  const [userAnchor, setUserAnchor] = useState(null)

  const segments = location.pathname.split('/').filter(Boolean)
  const crumbs = [{ label: 'Admin', to: '/' }, ...segments.map((segment, index) => ({
    label: formatSegment(segment),
    to: `/${segments.slice(0, index + 1).join('/')}`,
  }))]

  const handleLogout = () => {
    localStorage.removeItem('token')
    queryClient.clear()
    setUserAnchor(null)
    navigate('/login', { replace: true })
  }

  return (
    <AppBar position="sticky" sx={{ bgcolor: 'background.paper' }}>
      <Toolbar sx={{ gap: 1.5, minHeight: 60 }}>
        <IconButton onClick={onToggleSidebar} edge="start" aria-label="Toggle sidebar">
          <MenuOutlinedIcon />
        </IconButton>

        <Breadcrumbs sx={{ flexGrow: 1, fontSize: 13.5 }} separator="/">
          {crumbs.map((crumb, index) => (
            <Typography
              key={crumb.to}
              component={index === crumbs.length - 1 ? 'span' : Link}
              to={crumb.to}
              variant="body2"
              sx={{
                color: index === crumbs.length - 1 ? 'text.primary' : 'text.secondary',
                fontWeight: index === crumbs.length - 1 ? 600 : 400,
                textDecoration: 'none',
                '&:hover': index === crumbs.length - 1 ? undefined : { textDecoration: 'underline' },
              }}
            >
              {crumb.label}
            </Typography>
          ))}
        </Breadcrumbs>

        <IconButton onClick={(e) => setNotifAnchor(e.currentTarget)} aria-label="Notifications">
          <Badge badgeContent={placeholderNotifications.length} color="error">
            <NotificationsNoneOutlinedIcon />
          </Badge>
        </IconButton>
        <Popover
          open={Boolean(notifAnchor)}
          anchorEl={notifAnchor}
          onClose={() => setNotifAnchor(null)}
          anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
          transformOrigin={{ vertical: 'top', horizontal: 'right' }}
        >
          <Box sx={{ width: 320 }}>
            <Box sx={{ px: 2, py: 1.5, borderBottom: 1, borderColor: 'divider' }}>
              <Typography variant="subtitle2" fontWeight={700}>Notifications</Typography>
            </Box>
            {placeholderNotifications.map((notif) => (
              <Box key={notif.id} sx={{ px: 2, py: 1.25, borderBottom: 1, borderColor: 'divider' }}>
                <Typography variant="body2" fontWeight={600}>{notif.title}</Typography>
                <Typography variant="caption" color="text.secondary">{notif.detail}</Typography>
              </Box>
            ))}
          </Box>
        </Popover>

        <IconButton onClick={(e) => setUserAnchor(e.currentTarget)} aria-label="Account menu">
          <Avatar sx={{ width: 32, height: 32, bgcolor: 'primary.main', fontSize: 14 }}>
            {(user?.name || 'A')[0].toUpperCase()}
          </Avatar>
        </IconButton>
        <Menu anchorEl={userAnchor} open={Boolean(userAnchor)} onClose={() => setUserAnchor(null)}>
          <MenuItem onClick={() => setUserAnchor(null)}>
            <ListItemIcon><PersonOutlineOutlinedIcon fontSize="small" /></ListItemIcon>
            <ListItemText>Profile</ListItemText>
          </MenuItem>
          <Divider />
          <MenuItem onClick={handleLogout}>
            <ListItemIcon><LogoutOutlinedIcon fontSize="small" /></ListItemIcon>
            <ListItemText>Logout</ListItemText>
          </MenuItem>
        </Menu>
      </Toolbar>
    </AppBar>
  )
}
