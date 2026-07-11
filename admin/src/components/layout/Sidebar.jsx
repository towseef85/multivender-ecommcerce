import { useState } from 'react'
import { NavLink, useLocation } from 'react-router-dom'
import Box from '@mui/material/Box'
import List from '@mui/material/List'
import ListSubheader from '@mui/material/ListSubheader'
import ListItemButton from '@mui/material/ListItemButton'
import ListItemIcon from '@mui/material/ListItemIcon'
import ListItemText from '@mui/material/ListItemText'
import Tooltip from '@mui/material/Tooltip'
import Divider from '@mui/material/Divider'
import Collapse from '@mui/material/Collapse'
import Badge from '@mui/material/Badge'
import ExpandLessIcon from '@mui/icons-material/ExpandLess'
import ExpandMoreIcon from '@mui/icons-material/ExpandMore'
import DashboardOutlinedIcon from '@mui/icons-material/DashboardOutlined'
import PersonOutlinedIcon from '@mui/icons-material/PersonOutlined'
import NotificationsOutlinedIcon from '@mui/icons-material/NotificationsOutlined'
import NotificationImportantOutlinedIcon from '@mui/icons-material/NotificationImportantOutlined'
import WarningAmberOutlinedIcon from '@mui/icons-material/WarningAmberOutlined'
import StorefrontOutlinedIcon from '@mui/icons-material/StorefrontOutlined'
import VpnKeyOutlinedIcon from '@mui/icons-material/VpnKeyOutlined'
import LinkOutlinedIcon from '@mui/icons-material/LinkOutlined'
import VisibilityOutlinedIcon from '@mui/icons-material/VisibilityOutlined'
import DescriptionOutlinedIcon from '@mui/icons-material/DescriptionOutlined'
import FactCheckOutlinedIcon from '@mui/icons-material/FactCheckOutlined'
import Inventory2OutlinedIcon from '@mui/icons-material/Inventory2Outlined'
import SellOutlinedIcon from '@mui/icons-material/SellOutlined'
import ViewInArOutlinedIcon from '@mui/icons-material/ViewInArOutlined'
import WarehouseOutlinedIcon from '@mui/icons-material/WarehouseOutlined'
import ListAltOutlinedIcon from '@mui/icons-material/ListAltOutlined'
import LayersOutlinedIcon from '@mui/icons-material/LayersOutlined'
import CategoryOutlinedIcon from '@mui/icons-material/CategoryOutlined'
import BrandingWatermarkOutlinedIcon from '@mui/icons-material/BrandingWatermarkOutlined'
import ChatBubbleOutlinedIcon from '@mui/icons-material/ChatBubbleOutlined'
import ChecklistOutlinedIcon from '@mui/icons-material/ChecklistOutlined'
import PublicOutlinedIcon from '@mui/icons-material/PublicOutlined'
import ShoppingCartOutlinedIcon from '@mui/icons-material/ShoppingCartOutlined'
import ShoppingBagOutlinedIcon from '@mui/icons-material/ShoppingBagOutlined'
import HighlightOffOutlinedIcon from '@mui/icons-material/HighlightOffOutlined'
import RestoreOutlinedIcon from '@mui/icons-material/RestoreOutlined'
import StarBorderOutlinedIcon from '@mui/icons-material/StarBorderOutlined'
import LocalShippingOutlinedIcon from '@mui/icons-material/LocalShippingOutlined'
import TuneOutlinedIcon from '@mui/icons-material/TuneOutlined'
import BusinessCenterOutlinedIcon from '@mui/icons-material/BusinessCenterOutlined'
import AssignmentOutlinedIcon from '@mui/icons-material/AssignmentOutlined'
import TaskAltOutlinedIcon from '@mui/icons-material/TaskAltOutlined'
import BuildOutlinedIcon from '@mui/icons-material/BuildOutlined'
import FolderOutlinedIcon from '@mui/icons-material/FolderOutlined'
import CalendarTodayOutlinedIcon from '@mui/icons-material/CalendarTodayOutlined'
import GroupsOutlinedIcon from '@mui/icons-material/GroupsOutlined'
import ArticleOutlinedIcon from '@mui/icons-material/ArticleOutlined'
import ShieldOutlinedIcon from '@mui/icons-material/ShieldOutlined'
import CampaignOutlinedIcon from '@mui/icons-material/CampaignOutlined'
import GridViewOutlinedIcon from '@mui/icons-material/GridViewOutlined'
import LocalOfferOutlinedIcon from '@mui/icons-material/LocalOfferOutlined'
import TrendingUpOutlinedIcon from '@mui/icons-material/TrendingUpOutlined'
import GroupOutlinedIcon from '@mui/icons-material/GroupOutlined'
import AccountBalanceWalletOutlinedIcon from '@mui/icons-material/AccountBalanceWalletOutlined'
import ReceiptLongOutlinedIcon from '@mui/icons-material/ReceiptLongOutlined'
import AccountBalanceOutlinedIcon from '@mui/icons-material/AccountBalanceOutlined'
import CreditCardOutlinedIcon from '@mui/icons-material/CreditCardOutlined'
import WorkspacePremiumOutlinedIcon from '@mui/icons-material/WorkspacePremiumOutlined'
import InsightsOutlinedIcon from '@mui/icons-material/InsightsOutlined'
import PriceChangeOutlinedIcon from '@mui/icons-material/PriceChangeOutlined'
import PersonAddOutlinedIcon from '@mui/icons-material/PersonAddOutlined'
import PostAddOutlinedIcon from '@mui/icons-material/PostAddOutlined'
import SupportAgentOutlinedIcon from '@mui/icons-material/SupportAgentOutlined'
import CodeOutlinedIcon from '@mui/icons-material/CodeOutlined'
import { hasPermission } from '../../utils/permissions'

const navSections = [
  {
    label: 'Main',
    module: 'main',
    items: [
      { label: 'Dashboard', to: '/', icon: DashboardOutlinedIcon, module: 'main' },
      { label: 'My Profile', to: '/profile', icon: PersonOutlinedIcon, module: 'main' },
      { label: 'Notifications', to: '/notifications', icon: NotificationsOutlinedIcon, module: 'main' },
      { label: 'My Reminders', to: '/reminders', icon: NotificationImportantOutlinedIcon, module: 'main' },
      { label: 'My Safety Alerts', to: '/my-safety-alerts', icon: WarningAmberOutlinedIcon, module: 'main' },
    ],
  },
  {
    label: 'My Shop',
    module: 'my-shop',
    items: [
      { label: 'Store Overview', to: '/store-overview', icon: StorefrontOutlinedIcon, module: 'my-shop', badge: 1 },
      { label: 'Invitation Codes', to: '/invitation-codes', icon: VpnKeyOutlinedIcon, module: 'my-shop' },
      { label: 'Linking Requests', to: '/linking-requests', icon: LinkOutlinedIcon, module: 'my-shop' },
      { label: 'Wishlist Insights', to: '/wishlist-insights', icon: VisibilityOutlinedIcon, module: 'my-shop' },
      { label: 'Quote Templates', to: '/quote-templates', icon: DescriptionOutlinedIcon, module: 'my-shop' },
    ],
  },
  {
    label: 'Vendors',
    module: 'vendors',
    items: [
      { label: 'All Vendors', to: '/vendors', icon: StorefrontOutlinedIcon, module: 'vendors' },
      { label: 'Vendor Approvals', to: '/vendors/approvals', icon: FactCheckOutlinedIcon, module: 'vendors' },
    ],
  },
  {
    label: 'Catalog',
    module: 'catalog',
    items: [
      { label: 'Products', to: '/products', icon: Inventory2OutlinedIcon, module: 'catalog' },
      { label: 'Price Lists', to: '/price-lists', icon: SellOutlinedIcon, module: 'catalog' },
      { label: 'Inventory', to: '/inventory', icon: ViewInArOutlinedIcon, module: 'catalog' },
      { label: 'Warehouses', to: '/warehouses', icon: WarehouseOutlinedIcon, module: 'catalog' },
      { label: 'Specifications', to: '/specifications', icon: ListAltOutlinedIcon, module: 'catalog' },
      { label: 'Variants', to: '/variants', icon: LayersOutlinedIcon, module: 'catalog' },
      { label: 'Categories', to: '/categories', icon: CategoryOutlinedIcon, module: 'catalog' },
      { label: 'Brands', to: '/brands', icon: BrandingWatermarkOutlinedIcon, module: 'catalog' },
      { label: 'Product Q&A', to: '/product-qa', icon: ChatBubbleOutlinedIcon, module: 'catalog' },
      { label: 'Bulk Stock Take', to: '/bulk-stock-take', icon: ChecklistOutlinedIcon, module: 'catalog' },
      {
        label: 'RFQ Inbox',
        icon: DescriptionOutlinedIcon,
        module: 'catalog',
        children: [
          { label: 'Received RFQs', to: '/rfq/received', icon: DescriptionOutlinedIcon, module: 'catalog' },
          { label: 'Global RFQ Pool', to: '/rfq/global-pool', icon: PublicOutlinedIcon, module: 'catalog' },
        ],
      },
    ],
  },
  {
    label: null,
    module: 'orders',
    items: [
      {
        label: 'Orders',
        icon: ShoppingCartOutlinedIcon,
        module: 'orders',
        children: [
          { label: 'All Orders', to: '/orders', icon: ShoppingCartOutlinedIcon, module: 'orders' },
          { label: 'My Purchases', to: '/orders/my-purchases', icon: ShoppingBagOutlinedIcon, module: 'orders' },
          { label: 'Cancellation Requests', to: '/orders/cancellations', icon: HighlightOffOutlinedIcon, module: 'orders' },
          { label: 'Return Requests', to: '/orders/returns', icon: RestoreOutlinedIcon, module: 'orders' },
          { label: 'Ratings Received', to: '/orders/ratings', icon: StarBorderOutlinedIcon, module: 'orders' },
        ],
      },
      {
        label: 'Shipping',
        icon: LocalShippingOutlinedIcon,
        module: 'shipping',
        children: [
          { label: 'Shipments', to: '/shipping/shipments', icon: LocalShippingOutlinedIcon, module: 'shipping' },
          { label: 'Shipping Settings', to: '/shipping/settings', icon: TuneOutlinedIcon, module: 'shipping' },
        ],
      },
    ],
  },
  {
    label: null,
    module: 'work-management',
    items: [
      {
        label: 'Work Management',
        icon: BusinessCenterOutlinedIcon,
        module: 'work-management',
        children: [
          { label: 'Work Orders', to: '/work-management/work-orders', icon: AssignmentOutlinedIcon, module: 'work-management' },
          { label: 'Approvals', to: '/work-management/approvals', icon: FactCheckOutlinedIcon, module: 'work-management' },
          { label: 'Assigned Tasks', to: '/work-management/assigned-tasks', icon: TaskAltOutlinedIcon, module: 'work-management' },
          { label: 'Service Types', to: '/work-management/service-types', icon: BuildOutlinedIcon, module: 'work-management' },
          { label: 'Service Groups', to: '/work-management/service-groups', icon: FolderOutlinedIcon, module: 'work-management' },
          { label: 'My Task Calendar', to: '/work-management/my-task-calendar', icon: CalendarTodayOutlinedIcon, module: 'work-management' },
          { label: 'Team Calendar', to: '/work-management/team-calendar', icon: GroupsOutlinedIcon, module: 'work-management' },
        ],
      },
      {
        label: 'Content',
        icon: ArticleOutlinedIcon,
        module: 'content',
        children: [
          { label: 'My Posts', to: '/content/my-posts', icon: DescriptionOutlinedIcon, module: 'content' },
          { label: 'Moderation', to: '/content/moderation', icon: ShieldOutlinedIcon, module: 'content' },
        ],
      },
    ],
  },
  {
    label: null,
    module: 'promotions',
    items: [
      {
        label: 'Promotions',
        icon: CampaignOutlinedIcon,
        module: 'promotions',
        children: [
          { label: 'All Promotions', to: '/promotions', icon: GridViewOutlinedIcon, module: 'promotions' },
          { label: 'Special Price', to: '/promotions/special-price', icon: LocalOfferOutlinedIcon, module: 'promotions' },
          { label: 'Volume Discount', to: '/promotions/volume-discount', icon: TrendingUpOutlinedIcon, module: 'promotions' },
          { label: 'Volume Pricing Tiers', to: '/promotions/volume-pricing-tiers', icon: LayersOutlinedIcon, module: 'promotions' },
          { label: 'Buy Together', to: '/promotions/buy-together', icon: ShoppingCartOutlinedIcon, module: 'promotions' },
          { label: 'Related Products', to: '/promotions/related-products', icon: Inventory2OutlinedIcon, module: 'promotions' },
          { label: 'Badges', to: '/promotions/badges', icon: StarBorderOutlinedIcon, module: 'promotions' },
          { label: 'Ribbons', to: '/promotions/ribbons', icon: LocalOfferOutlinedIcon, module: 'promotions' },
          { label: 'Advertising', to: '/promotions/advertising', icon: CampaignOutlinedIcon, module: 'promotions' },
          { label: 'Ad Campaigns', to: '/promotions/ad-campaigns', icon: CampaignOutlinedIcon, module: 'promotions' },
        ],
      },
    ],
  },
  {
    label: 'Customer Management',
    module: 'customers',
    items: [
      { label: 'Customers', to: '/customers', icon: GroupOutlinedIcon, module: 'customers' },
      { label: 'In Customer Carts', to: '/customers/carts', icon: ShoppingCartOutlinedIcon, module: 'customers' },
      { label: 'Messages', to: '/messages', icon: ChatBubbleOutlinedIcon, module: 'customers' },
      { label: 'Reviews', to: '/reviews', icon: StarBorderOutlinedIcon, module: 'customers' },
    ],
  },
  {
    label: null,
    module: 'finance',
    items: [
      {
        label: 'Finance',
        icon: AccountBalanceWalletOutlinedIcon,
        module: 'finance',
        children: [
          { label: 'Proforma Invoices', to: '/finance/proforma-invoices', icon: DescriptionOutlinedIcon, module: 'finance' },
          { label: 'Invoices', to: '/finance/invoices', icon: ReceiptLongOutlinedIcon, module: 'finance' },
          { label: 'Wallet', to: '/finance/wallet', icon: AccountBalanceWalletOutlinedIcon, module: 'finance' },
          { label: 'Bank Accounts', to: '/finance/bank-accounts', icon: AccountBalanceOutlinedIcon, module: 'finance' },
          { label: 'Payment Settings', to: '/finance/payment-settings', icon: CreditCardOutlinedIcon, module: 'finance' },
          { label: 'Subscriptions', to: '/finance/subscriptions', icon: WorkspacePremiumOutlinedIcon, module: 'finance' },
        ],
      },
      {
        label: 'Analytics',
        icon: InsightsOutlinedIcon,
        module: 'analytics',
        children: [
          { label: 'Intelligence Hub', to: '/analytics/intelligence-hub', icon: InsightsOutlinedIcon, module: 'analytics' },
          { label: 'Reports Library', to: '/analytics/reports-library', icon: ListAltOutlinedIcon, module: 'analytics' },
          { label: 'Sales Reports', to: '/analytics/sales-reports', icon: TrendingUpOutlinedIcon, module: 'analytics' },
          { label: 'Inventory', to: '/analytics/inventory', icon: Inventory2OutlinedIcon, module: 'analytics' },
          { label: 'Shipping', to: '/analytics/shipping', icon: LocalShippingOutlinedIcon, module: 'analytics' },
          { label: 'Financial P&L', to: '/analytics/financial-pl', icon: PriceChangeOutlinedIcon, module: 'analytics' },
          { label: 'My Dashboards', to: '/analytics/my-dashboards', icon: VisibilityOutlinedIcon, module: 'analytics' },
        ],
      },
    ],
  },
  {
    label: 'Settings',
    module: 'settings',
    items: [
      { label: 'Sub Users', to: '/settings/sub-users', icon: PersonAddOutlinedIcon, module: 'settings' },
      { label: 'Admin Requests', to: '/settings/admin-requests', icon: DescriptionOutlinedIcon, module: 'settings' },
      { label: 'Safety Alerts', to: '/settings/safety-alerts', icon: WarningAmberOutlinedIcon, module: 'settings' },
      { label: 'Data Manager', to: '/settings/data-manager', icon: PostAddOutlinedIcon, module: 'settings' },
      { label: 'Support', to: '/settings/support', icon: SupportAgentOutlinedIcon, module: 'settings' },
      {
        label: 'Developer',
        icon: CodeOutlinedIcon,
        module: 'settings',
        children: [
          { label: 'Webhooks & API Keys', to: '/settings/developer/webhooks-api-keys', icon: CodeOutlinedIcon, module: 'settings' },
        ],
      },
    ],
  },
]

function NavItem({ item, collapsed, depth = 0 }) {
  const location = useLocation()
  const hasChildren = Boolean(item.children?.length)
  const isChildActive = hasChildren && item.children.some((child) => child.to === location.pathname)
  const [open, setOpen] = useState(isChildActive || hasChildren)

  if (hasChildren) {
    const Icon = item.icon
    const groupButton = (
      <ListItemButton
        onClick={() => setOpen((prev) => !prev)}
        sx={{
          mx: 1,
          my: 0.25,
          borderRadius: 1.5,
          justifyContent: collapsed ? 'center' : 'flex-start',
          px: collapsed ? 1 : 1.5,
        }}
      >
        <ListItemIcon sx={{ minWidth: collapsed ? 0 : 36, color: 'inherit' }}>
          <Icon fontSize="small" />
        </ListItemIcon>
        {!collapsed && (
          <>
            <ListItemText primaryTypographyProps={{ fontSize: 13.5 }}>{item.label}</ListItemText>
            {open ? <ExpandLessIcon fontSize="small" /> : <ExpandMoreIcon fontSize="small" />}
          </>
        )}
      </ListItemButton>
    )

    return (
      <>
        {collapsed ? (
          <Tooltip title={item.label} placement="right">
            {groupButton}
          </Tooltip>
        ) : (
          groupButton
        )}
        <Collapse in={!collapsed && open} timeout="auto" unmountOnExit>
          <List component="div" disablePadding dense>
            {item.children.map((child) => (
              <NavItem key={child.to} item={child} collapsed={collapsed} depth={depth + 1} />
            ))}
          </List>
        </Collapse>
      </>
    )
  }

  const Icon = item.icon
  const button = (
    <ListItemButton
      component={NavLink}
      to={item.to}
      end={item.to === '/'}
      sx={{
        mx: 1,
        my: 0.25,
        ml: collapsed ? 1 : 1 + depth * 1.5,
        borderRadius: 1.5,
        justifyContent: collapsed ? 'center' : 'flex-start',
        px: collapsed ? 1 : 1.5,
        '&.active': {
          bgcolor: 'primary.main',
          color: 'primary.contrastText',
          '& .MuiListItemIcon-root': { color: 'primary.contrastText' },
          '&:hover': { bgcolor: 'primary.dark' },
        },
      }}
    >
      <ListItemIcon sx={{ minWidth: collapsed ? 0 : 36, color: 'inherit' }}>
        {item.badge ? (
          <Badge color="error" badgeContent={item.badge}>
            <Icon fontSize="small" />
          </Badge>
        ) : (
          <Icon fontSize="small" />
        )}
      </ListItemIcon>
      {!collapsed && <ListItemText primaryTypographyProps={{ fontSize: 13.5 }}>{item.label}</ListItemText>}
    </ListItemButton>
  )

  return collapsed ? (
    <Tooltip title={item.label} placement="right">
      {button}
    </Tooltip>
  ) : (
    button
  )
}

export default function Sidebar({ collapsed, user }) {
  return (
    <Box sx={{ overflowX: 'hidden', overflowY: 'auto', height: '100%' }}>
      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          gap: 1.25,
          px: collapsed ? 1.5 : 2.5,
          py: 2,
          justifyContent: collapsed ? 'center' : 'flex-start',
        }}
      >
        <Box
          sx={{
            width: 36,
            height: 36,
            borderRadius: 2,
            bgcolor: 'primary.main',
            color: 'primary.contrastText',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            flexShrink: 0,
          }}
        >
          <ShieldOutlinedIcon fontSize="small" />
        </Box>
        {!collapsed && (
          <Box sx={{ minWidth: 0 }}>
            <Box sx={{ fontSize: 14, fontWeight: 700, lineHeight: 1.2 }}>B2B Commerce</Box>
            <Box sx={{ fontSize: 11.5, color: 'text.secondary', lineHeight: 1.2 }}>Admin Panel</Box>
          </Box>
        )}
      </Box>
      <Divider />

      {navSections.map((section, index) => {
        const visibleItems = section.items.filter((item) => hasPermission(user, item.module))
        if (visibleItems.length === 0) return null

        return (
          <List
            key={section.label ?? `section-${index}`}
            dense
            subheader={
              !collapsed && section.label ? (
                <ListSubheader component="div" sx={{ px: 2.5 }}>
                  {section.label}
                </ListSubheader>
              ) : null
            }
            sx={{ py: collapsed ? 1 : 0.5 }}
          >
            {visibleItems.map((item) => (
              <NavItem key={item.to ?? item.label} item={item} collapsed={collapsed} />
            ))}
          </List>
        )
      })}
    </Box>
  )
}
