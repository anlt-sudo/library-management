import { useState } from 'react'
import type { FormEvent } from 'react'
import ErrorBanner from '../../components/ErrorBanner'
import FormField from '../../components/FormField'
import Modal from '../../components/Modal'
import { MESSAGES } from '../../constants/messages'
import { useApiError } from '../../hooks/useApiError'
import { useGetBooksQuery } from '../books/booksApi'
import { useGetMembersQuery } from '../members/membersApi'
import { todayIso, useCreateLoanMutation } from './loansApi'

interface LoanFormProps {
  onClose: () => void
}

export default function LoanForm({ onClose }: LoanFormProps) {
  const [memberCode, setMemberCode] = useState('')
  const [bookCode, setBookCode] = useState('')
  // null = chưa đổi ô ngày: hiện hôm nay nhưng không gửi, backend tự dùng "hôm nay" (FR-032).
  const [loanDateInput, setLoanDateInput] = useState<string | null>(null)

  // Hai danh sách chỉ có thành viên, sách chưa xoá (FR-009, FR-016).
  const members = useGetMembersQuery({})
  const books = useGetBooksQuery({})
  const [createLoan, createState] = useCreateLoanMutation()
  const error = useApiError(createState.error ?? members.error ?? books.error)
  const fieldError = (field: string) => (error?.field === field ? error.message : null)

  const onSubmit = async (event: FormEvent) => {
    event.preventDefault()
    // Backend là nơi kiểm tra luật (kể cả ô trống, BR-01..BR-03, sách hết); form để noValidate.
    const result = await createLoan({ memberCode, bookCode, loanDate: loanDateInput ?? undefined })
    if (!('error' in result)) {
      onClose()
    }
  }

  return (
    <Modal title="Lập phiếu" onClose={onClose}>
      <form onSubmit={onSubmit} noValidate>
        {error && !error.field && <ErrorBanner error={error} />}
        <div className="form-grid">
          <FormField label="Thành viên" htmlFor="loan-member" error={fieldError('memberCode')}>
            <select
              id="loan-member"
              className="input"
              value={memberCode}
              onChange={(event) => setMemberCode(event.target.value)}
            >
              <option value="">{members.isLoading ? MESSAGES.loading : '— Chọn thành viên —'}</option>
              {members.data?.map((member) => (
                <option key={member.code} value={member.code}>
                  {member.code} — {member.fullName}
                </option>
              ))}
            </select>
          </FormField>
          <FormField label="Sách" htmlFor="loan-book" error={fieldError('bookCode')}>
            <select id="loan-book" className="input" value={bookCode} onChange={(event) => setBookCode(event.target.value)}>
              <option value="">{books.isLoading ? MESSAGES.loading : '— Chọn sách —'}</option>
              {/* Sách còn 0 vẫn hiện; backend trả LOAN_BOOK_UNAVAILABLE (FE không tự kiểm tra luật). */}
              {books.data?.map((book) => (
                <option key={book.code} value={book.code}>
                  {book.code} — {book.title} (còn {book.available})
                </option>
              ))}
            </select>
          </FormField>
          <FormField label="Ngày mượn" htmlFor="loan-date" error={fieldError('loanDate')}>
            <input
              id="loan-date"
              className="input"
              type="date"
              value={loanDateInput ?? todayIso()}
              onChange={(event) => setLoanDateInput(event.target.value)}
            />
          </FormField>
        </div>
        <div className="modal__actions">
          <button type="button" className="btn btn--outline" onClick={onClose}>
            {MESSAGES.cancel}
          </button>
          <button type="submit" className="btn" disabled={createState.isLoading}>
            {MESSAGES.save}
          </button>
        </div>
      </form>
    </Modal>
  )
}
