// Placeholder permission check. Once the backend exposes role/permission data on
// the authenticated user, replace the `true` below with a real lookup against
// user.permissions[moduleKey].
export function hasPermission(_user, _moduleKey) {
  return true
}
