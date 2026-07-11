# Local Dev Login Credentials

Seeded automatically by `DevDataSeeder` on backend startup (Development environment only, idempotent — only runs if the respective table is empty). Database: LocalDB `ECommerceMarketplaceDb`.

## Platform (marketplace superadmin)
- Login route: `POST /api/platform/auth/login`
- Email: `admin@marketplace.local`
- Password: `Passw0rd!123`
- Role: `SUPER_ADMIN`

## Vendor (seller/store owner)
- Login route: `POST /api/vendor/auth/login`
- Email: `vendor@acme.local`
- Password: `Passw0rd!123`
- Vendor: "Acme Supplies" (slug `acme-supplies`), owner user (`IsOwner = true` → full `"*"` permissions)

Note: the admin frontend's login page (`admin/src/pages/LoginPage.jsx`) currently authenticates against the **vendor** login route — this is the credential pair to use when logging into the admin panel UI. Platform login has no dedicated UI yet; use the credentials above via a direct API call (curl/Postman) if needed.

Backend runs on `http://localhost:5080` (fixed in `launchSettings.json`). Frontend dev server runs on `http://localhost:5173` and points at the backend via `admin/.env` (`VITE_API_BASE_URL`).
