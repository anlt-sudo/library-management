import { useState } from 'react'
import type { LoanDto, LoanStatus } from '../../api/types'
import EmptyState from '../../components/EmptyState'
import ErrorBanner from '../../components/ErrorBanner'
import Pagination, { PAGE_SIZE } from '../../components/Pagination'
import StatusBadge from '../../components/StatusBadge'
import Tabs from '../../components/Tabs'
import { LOAN_STATUS_TABS } from '../../constants/loanStatus'
import { MESSAGES } from '../../constants/messages'
import { useApiError } from '../../hooks/useApiError'
import LoanForm from './LoanForm'
import { useGetLoansQuery } from './loansApi'
import ReturnDialog from './ReturnDialog'

type Dialog = { kind: 'create' } | { kind: 'return'; loan: LoanDto } | null

// Tab lọc trạng thái và dòng quá hạn tô đỏ (FR-028, FR-029, dd/loan.md §5).
export default function LoanListPage() {
  const [status, setStatus] = useState<LoanStatus | ''>('')
  const [page, setPage] = useState(1)
  const [dialog, setDialog] = useState<Dialog>(null)

  const loans = useGetLoansQuery({ status: status || undefined })
  const loadError = useApiError(loans.error)

  const rows = loans.data ?? []
  const pageRows = rows.slice((page - 1) * PAGE_SIZE, page * PAGE_SIZE)

  return (
    <section>
      <ErrorBanner error={loadError} />
      <div className="toolbar">
        <Tabs
          items={LOAN_STATUS_TABS}
          value={status}
          onChange={(next) => {
            setStatus(next)
            setPage(1)
          }}
        />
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
                <th>Trạng thái</th>
                <th aria-label="Thao tác" />
              </tr>
            </thead>
            <tbody>
              {pageRows.map((loan) => (
                <tr key={loan.code} className={loan.status === 'Overdue' ? 'table__row--overdue' : undefined}>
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
                  <td>
                    <StatusBadge status={loan.status} />
                  </td>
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
