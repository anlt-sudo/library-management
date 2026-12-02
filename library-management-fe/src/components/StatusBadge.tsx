import type { LoanStatus } from '../api/types'
import { LOAN_STATUS_BADGE_CLASS, LOAN_STATUS_LABELS } from '../constants/loanStatus'

interface StatusBadgeProps {
  status: LoanStatus
}

export default function StatusBadge({ status }: StatusBadgeProps) {
  return <span className={`status-badge ${LOAN_STATUS_BADGE_CLASS[status]}`}>{LOAN_STATUS_LABELS[status]}</span>
}
