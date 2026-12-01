import { NavLink } from 'react-router-dom'
import { ROUTES } from '../../constants/routes'

const NAV_ITEMS = [
  { to: ROUTES.books, label: 'Sách' },
  { to: ROUTES.members, label: 'Thành viên' },
  { to: ROUTES.loans, label: 'Phiếu mượn' },
]

export default function Sidebar() {
  return (
    <aside className="sidebar">
      <div className="sidebar__brand">Thư viện Mini</div>
      <nav className="sidebar__nav">
        {NAV_ITEMS.map((item) => (
          <NavLink
            key={item.to}
            to={item.to}
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            {item.label}
          </NavLink>
        ))}
      </nav>
    </aside>
  )
}
