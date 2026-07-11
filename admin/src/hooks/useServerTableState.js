import { useMemo, useState } from 'react'

/**
 * Owns the page/pageSize/search/filters state every list page needs, plus the query params
 * actually sent to the API — matches the `page` (1-based)/`pageSize`/`search` convention already
 * used by useVendors/useProducts/useOrders in this project.
 */
export function useServerTableState({ initialPageSize = 10, initialFilters = {} } = {}) {
  const [page, setPage] = useState(0)
  const [pageSize, setPageSize] = useState(initialPageSize)
  const [search, setSearch] = useState('')
  const [filters, setFilters] = useState(initialFilters)

  const queryParams = useMemo(
    () => ({
      page: page + 1,
      pageSize,
      search: search || undefined,
      ...filters,
    }),
    [page, pageSize, search, filters]
  )

  function updateFilter(key, value) {
    setPage(0)
    setFilters((prev) => ({ ...prev, [key]: value }))
  }

  function updateSearch(value) {
    setPage(0)
    setSearch(value)
  }

  return {
    page,
    pageSize,
    search,
    filters,
    queryParams,
    setPage,
    setPageSize: (size) => {
      setPage(0)
      setPageSize(size)
    },
    setSearch: updateSearch,
    updateFilter,
  }
}
