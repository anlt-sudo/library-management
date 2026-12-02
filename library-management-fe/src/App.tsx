import { Navigate, Route, Routes } from 'react-router-dom'
import AppLayout from './components/layout/AppLayout'
import { ROUTES } from './constants/routes'
import BookListPage from './features/books/BookListPage'
import MemberListPage from './features/members/MemberListPage'

export default function App() {
  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route path={ROUTES.home} element={<Navigate to={ROUTES.books} replace />} />
        <Route path={ROUTES.books} element={<BookListPage />} />
        <Route path={ROUTES.members} element={<MemberListPage />} />
        <Route path={ROUTES.loans} element={null} />
      </Route>
    </Routes>
  )
}
