import { Navigate, Route, Routes } from 'react-router-dom'
import AppLayout from './components/layout/AppLayout'
import { ROUTES } from './constants/routes'

export default function App() {
  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route path={ROUTES.home} element={<Navigate to={ROUTES.books} replace />} />
        <Route path={ROUTES.books} element={null} />
        <Route path={ROUTES.members} element={null} />
        <Route path={ROUTES.loans} element={null} />
      </Route>
    </Routes>
  )
}
