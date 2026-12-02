import { baseApi } from '../../api/baseApi'
import type { LoanDto } from '../../api/types'

export interface CreateLoanInput {
  memberCode: string
  bookCode: string
  // Bỏ trống = backend dùng "hôm nay" của nó (FR-017, FR-032).
  loanDate?: string
}

export interface ReturnLoanInput {
  code: string
  // Bỏ trống = hôm nay (FR-024).
  returnDate?: string
}

// Ngày hiện tại theo giờ máy, dạng yyyy-MM-dd; chỉ để điền sẵn ô ngày (dd/loan.md §5).
export function todayIso(now = new Date()): string {
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`
}

export const loansApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getLoans: build.query<LoanDto[], void>({
      query: () => '/loans',
      providesTags: ['Loans'],
    }),
    // Lập/trả phiếu đổi số còn lại của sách và số sách chưa trả của thành viên → làm mới cả ba.
    createLoan: build.mutation<LoanDto, CreateLoanInput>({
      query: (body) => ({ url: '/loans', method: 'POST', body }),
      invalidatesTags: ['Loans', 'Books', 'Members'],
    }),
    returnLoan: build.mutation<LoanDto, ReturnLoanInput>({
      query: ({ code, ...body }) => ({ url: `/loans/${encodeURIComponent(code)}/return`, method: 'POST', body }),
      invalidatesTags: ['Loans', 'Books', 'Members'],
    }),
  }),
})

export const { useGetLoansQuery, useCreateLoanMutation, useReturnLoanMutation } = loansApi
