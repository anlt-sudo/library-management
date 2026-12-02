import { useState } from 'react'
import type { LoanDto } from '../../api/types'
import EmptyState from '../../components/EmptyState'
import ErrorBanner from '../../components/ErrorBanner'
import Pagination, { PAGE_SIZE } from '../../components/Pagination'
import { MESSAGES } from '../../constants/messages'
import { useApiError } from '../../hooks/useApiError'
import LoanForm from './LoanForm'
import { useGetLoansQuery } from './loansApi'
import ReturnDialog from './ReturnDialog'

type Dialog = { kind: 'create' } | { kind: 'return'; loan: LoanDto } | null

// Phase 5: chưa có cột trạng thái và tab lọc (thêm ở Phase 6, dd/loan.md §5).
export default function LoanListPage() {
  const [page, setPage] = useState(1)
  const [dialog, setDialog] = useState<Dialog>(null)

  const loans = useGetLoansQuery()
  const loadError = useApiError(loans.error)

  const rows = loans.data ?? []
  const pageRows = rows.slice((page - 1) * PAGE_SIZE, page * PAGE_SIZE)

  return (
    <section>
      <ErrorBanner error={loadError} />
      <div className="toolbar">
        <button type="button" className="btn" onClick={() => setDialog({ kind: 'create' })}>
          {MESSAGES.addLoan}
        </button>
      </div>

      <div className="card">
        {loans.isLoading ? (
          <EmptyState message={MESSAGES.loading} />
        ) : rows.length === 0 ? (
          !loadError && <EmptyState message={MESSAGES.emptyLoans} />
        ) : (
          <table className="table">
            <thead>
              <tr>
                <th>Mã phiếu</th>
                <th>Thành viên</th>
                <th>Sách</th>
                <th>Ngày mượn</th>
                <th>Hạn trả</th>
                <th>Ngày trả</th>
                <th aria-label="Thao tác" />
              </tr>
            </thead>
            <tbody>
              {pageRows.map((loan) => (
                <tr key={loan.code}>
                  <td>{loan.code}</td>
                  <td>
                    {loan.memberName} <small>{loan.memberCode}</small>
                  </td>
                  <td>
                    {loan.bookTitle} <small>{loan.bookCode}</small>
                  </td>
                  <td>{loan.loanDate}</td>
                  <td>{loan.dueDate}</td>
                  <td>{loan.returnDate ?? '—'}</td>
                  <td className="table__actions">
                    {loan.returnDate === null && (
                      <button
                        type="button"
                        className="btn btn--outline btn--sm"
                        onClick={() => setDialog({ kind: 'return', loan })}
                      >
                        {MESSAGES.returnLoan}
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
      <Pagination page={page} total={rows.length} onPageChange={setPage} />

      {dialog?.kind === 'create' && <LoanForm onClose={() => setDialog(null)} />}
      {dialog?.kind === 'return' && <ReturnDialog loan={dialog.loan} onClose={() => setDialog(null)} />}
    </section>
  )
}
