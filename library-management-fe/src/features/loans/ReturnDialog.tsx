import { useState } from 'react'
import type { FormEvent } from 'react'
import type { LoanDto } from '../../api/types'
import ErrorBanner from '../../components/ErrorBanner'
import FormField from '../../components/FormField'
import Modal from '../../components/Modal'
import { MESSAGES } from '../../constants/messages'
import { useApiError } from '../../hooks/useApiError'
import { todayIso, useReturnLoanMutation } from './loansApi'

interface ReturnDialogProps {
  loan: LoanDto
  onClose: () => void
}

export default function ReturnDialog({ loan, onClose }: ReturnDialogProps) {
  // null = chưa đổi ô ngày: hiện hôm nay nhưng không gửi, backend tự dùng "hôm nay" (FR-032).
  const [returnDateInput, setReturnDateInput] = useState<string | null>(null)
  const [returnLoan, returnState] = useReturnLoanMutation()
  const error = useApiError(returnState.error)

  const onSubmit = async (event: FormEvent) => {
    event.preventDefault()
    const result = await returnLoan({ code: loan.code, returnDate: returnDateInput ?? undefined })
    if (!('error' in result)) {
      onClose()
    }
  }

  return (
    <Modal title={`${MESSAGES.returnLoan} — ${loan.code}`} onClose={onClose}>
      <form onSubmit={onSubmit} noValidate>
        {error && error.field !== 'returnDate' && <ErrorBanner error={error} />}
        <p>
          {loan.memberName} ({loan.memberCode}) mượn “{loan.bookTitle}” ngày {loan.loanDate}, hạn trả {loan.dueDate}.
        </p>
        <div className="form-grid">
          <FormField
            label="Ngày trả"
            htmlFor="return-date"
            error={error?.field === 'returnDate' ? error.message : null}
          >
            <input
              id="return-date"
              className="input"
              type="date"
              value={returnDateInput ?? todayIso()}
              onChange={(event) => setReturnDateInput(event.target.value)}
            />
          </FormField>
        </div>
        <div className="modal__actions">
          <button type="button" className="btn btn--outline" onClick={onClose}>
            {MESSAGES.cancel}
          </button>
          <button type="submit" className="btn" disabled={returnState.isLoading}>
            {MESSAGES.returnLoan}
          </button>
        </div>
      </form>
    </Modal>
  )
}
