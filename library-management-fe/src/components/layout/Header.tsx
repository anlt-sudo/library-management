import { useLocation } from 'react-router-dom'
import { ROUTES } from '../../constants/routes'

const PAGE_TITLES: Record<string, string> = {
  [ROUTES.books]: 'Sách',
  [ROUTES.members]: 'Thành viên',
  [ROUTES.loans]: 'Phiếu mượn',
}

// Ô tìm kiếm là của màn hình hiện tại (FR-002, FR-011); /loans không có.
const SEARCHABLE = new Set<string>([ROUTES.books, ROUTES.members])

export default function Header() {
  const { pathname } = useLocation()

  return (
    <header className="header">
      <h1 className="header__title">{PAGE_TITLES[pathname] ?? ''}</h1>
      {SEARCHABLE.has(pathname) && (
        <input className="header__search" type="search" placeholder="Tìm kiếm…" aria-label="Tìm kiếm" />
      )}
    </header>
  )
}
