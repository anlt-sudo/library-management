import type { LoanStatus } from '../api/types'

// Nhãn và kiểu hiển thị trạng thái phiếu (architecture.md §5.2).
export const LOAN_STATUS_LABELS: Record<LoanStatus, string> = {
  Borrowing: 'Đang mượn',
  Overdue: 'Quá hạn',
  Returned: 'Đã trả',
}

export const LOAN_STATUS_BADGE_CLASS: Record<LoanStatus, string> = {
  Borrowing: 'status-badge--borrowing',
  Overdue: 'status-badge--overdue',
  Returned: 'status-badge--returned',
}

// Tab lọc trên /loans; '' = Tất cả (không gửi status).
export const LOAN_STATUS_TABS: { value: LoanStatus | ''; label: string }[] = [
  { value: '', label: 'Tất cả' },
  { value: 'Borrowing', label: LOAN_STATUS_LABELS.Borrowing },
  { value: 'Overdue', label: LOAN_STATUS_LABELS.Overdue },
  { value: 'Returned', label: LOAN_STATUS_LABELS.Returned },
]
