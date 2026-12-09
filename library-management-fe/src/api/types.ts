export interface ApiError {
  code: string
  message: string
  field: string | null
}

export interface ApiResponse<T> {
  success: boolean
  data: T | null
  error: ApiError | null
}

export type LoanStatus = 'Borrowing' | 'Overdue' | 'Returned'

export interface BookDto {
  code: string
  title: string
  author: string
  category: string
  publishedYear: number | null
  quantity: number
  available: number
}

export interface MemberDto {
  code: string
  fullName: string
  email: string
  registeredDate: string
  activeLoanCount: number
}

export interface LoanDto {
  code: string
  memberCode: string
  memberName: string
  bookCode: string
  bookTitle: string
  loanDate: string
  dueDate: string
  returnDate: string | null
  status: LoanStatus
}
