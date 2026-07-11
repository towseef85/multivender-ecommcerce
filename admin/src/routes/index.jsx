import { Routes, Route } from 'react-router-dom'
import RequireAuth from './RequireAuth'
import AdminLayout from '../layouts/AdminLayout'
import LoginPage from '../pages/LoginPage'
import DashboardPage from '../pages/DashboardPage'
import VendorsListPage from '../pages/vendors/VendorsListPage'
import ProductsListPage from '../pages/products/ProductsListPage'
import ProductUpsertPage from '../pages/products/ProductUpsertPage'
import ProductViewPage from '../pages/products/ProductViewPage'
import OrdersListPage from '../pages/orders/OrdersListPage'
import CategoryListPage from '../pages/categories/CategoryListPage'
import CategoryUpsertPage from '../pages/categories/CategoryUpsertPage'
import CategoryViewPage from '../pages/categories/CategoryViewPage'
import BrandListPage from '../pages/brands/BrandListPage'
import BrandUpsertPage from '../pages/brands/BrandUpsertPage'
import BrandViewPage from '../pages/brands/BrandViewPage'
import ComingSoonPage from '../pages/ComingSoonPage'

export default function AppRoutes() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />

      <Route element={<RequireAuth />}>
        <Route element={<AdminLayout />}>
          <Route path="/" element={<DashboardPage />} />
          <Route path="/vendors" element={<VendorsListPage />} />
          <Route path="/vendors/approvals" element={<VendorsListPage defaultStatus="pending" />} />
          <Route path="/products" element={<ProductsListPage />} />
          <Route path="/products/new" element={<ProductUpsertPage />} />
          <Route path="/products/:id/edit" element={<ProductUpsertPage />} />
          <Route path="/products/:id" element={<ProductViewPage />} />
          <Route path="/categories" element={<CategoryListPage />} />
          <Route path="/categories/new" element={<CategoryUpsertPage />} />
          <Route path="/categories/:id/edit" element={<CategoryUpsertPage />} />
          <Route path="/categories/:id" element={<CategoryViewPage />} />
          <Route path="/brands" element={<BrandListPage />} />
          <Route path="/brands/new" element={<BrandUpsertPage />} />
          <Route path="/brands/:id/edit" element={<BrandUpsertPage />} />
          <Route path="/brands/:id" element={<BrandViewPage />} />
          <Route path="/orders" element={<OrdersListPage />} />
          <Route path="*" element={<ComingSoonPage />} />
        </Route>
      </Route>
    </Routes>
  )
}
