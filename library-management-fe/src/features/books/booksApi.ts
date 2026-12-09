import { baseApi } from '../../api/baseApi'
import type { BookDto } from '../../api/types'

// Bỏ trống = theo mã (FR-034, architecture §5.1).
export type BookSort = 'year_asc' | 'year_desc'

export interface BookQuery {
  search?: string
  category?: string
  sort?: BookSort
}

export interface BookInput {
  title: string
  author: string
  category: string
  // Chuỗi chỉ dùng khi ô năm không đọc được số, để backend trả BOOK_PUBLISHED_YEAR_INVALID (dd/book.md §5).
  publishedYear: number | string | null
  quantity: number | null
}

export interface CreateBookInput extends BookInput {
  code: string
}

// Bỏ tham số rỗng để URL gọn và cache RTK Query không tách "" với undefined.
function toParams({ search, category, sort }: BookQuery): Record<string, string> {
  const params: Record<string, string> = {}
  if (search?.trim()) params.search = search.trim()
  if (category) params.category = category
  if (sort) params.sort = sort
  return params
}

export const booksApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getBooks: build.query<BookDto[], BookQuery>({
      query: (args) => ({ url: '/books', params: toParams(args) }),
      providesTags: ['Books'],
    }),
    getBookCategories: build.query<string[], void>({
      query: () => '/books/categories',
      providesTags: ['Books'],
    }),
    // Không cache: mỗi lần mở form thêm phải lấy mã mới nhất (FR-004).
    getNextBookCode: build.query<{ code: string }, void>({
      query: () => '/books/next-code',
      keepUnusedDataFor: 0,
    }),
    createBook: build.mutation<BookDto, CreateBookInput>({
      query: (body) => ({ url: '/books', method: 'POST', body }),
      invalidatesTags: ['Books'],
    }),
    // Không gửi code trong body: mã sách không sửa được (FR-006).
    updateBook: build.mutation<BookDto, BookInput & { code: string }>({
      query: ({ code, ...body }) => ({ url: `/books/${encodeURIComponent(code)}`, method: 'PUT', body }),
      invalidatesTags: ['Books'],
    }),
    deleteBook: build.mutation<null, string>({
      query: (code) => ({ url: `/books/${encodeURIComponent(code)}`, method: 'DELETE' }),
      invalidatesTags: ['Books'],
    }),
  }),
})

export const {
  useGetBooksQuery,
  useGetBookCategoriesQuery,
  useGetNextBookCodeQuery,
  useCreateBookMutation,
  useUpdateBookMutation,
  useDeleteBookMutation,
} = booksApi
