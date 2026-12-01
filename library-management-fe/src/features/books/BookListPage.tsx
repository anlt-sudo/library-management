import { useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import type { BookDto } from '../../api/types'
import ConfirmDialog from '../../components/ConfirmDialog'
import EmptyState from '../../components/EmptyState'
import ErrorBanner from '../../components/ErrorBanner'
import Pagination, { PAGE_SIZE } from '../../components/Pagination'
import { MESSAGES } from '../../constants/messages'
import { SEARCH_PARAM } from '../../constants/routes'
import { useApiError } from '../../hooks/useApiError'
import { useDebounce } from '../../hooks/useDebounce'
import BookForm from './BookForm'
import { useDeleteBookMutation, useGetBookCategoriesQuery, useGetBooksQuery } from './booksApi'

type Dialog = { kind: 'create' } | { kind: 'edit'; book: BookDto } | { kind: 'delete'; book: BookDto } | null

export default function BookListPage() {
  const [searchParams] = useSearchParams()
  const search = useDebounce(searchParams.get(SEARCH_PARAM) ?? '')
  const [category, setCategory] = useState('')

  // Trang gắn với bộ lọc hiện tại: đổi tìm kiếm hoặc thể loại là về trang 1 (§5.2).
  const filterKey = `${search}|${category}`
  const [pageState, setPageState] = useState({ filterKey, page: 1 })
  const page = pageState.filterKey === filterKey ? pageState.page : 1

  const [dialog, setDialog] = useState<Dialog>(null)

  const books = useGetBooksQuery({ search, category })
  const categories = useGetBookCategoriesQuery()
  const [deleteBook, deleteState] = useDeleteBookMutation()
  const loadError = useApiError(books.error)
  const deleteError = useApiError(deleteState.error)

  const rows = books.data ?? []
  const pageRows = rows.slice((page - 1) * PAGE_SIZE, page * PAGE_SIZE)

  const openDelete = (book: BookDto) => {
    deleteState.reset()
    setDialog({ kind: 'delete', book })
  }

  const confirmDelete = async (book: BookDto) => {
    const result = await deleteBook(book.code)
    if (!('error' in result)) {
      setDialog(null)
    }
  }

  return (
    <section>
      <ErrorBanner error={loadError} />
      <div className="toolbar">
        <select
          className="input toolbar__filter"
          aria-label="Thể loại"
          value={category}
          onChange={(event) => setCategory(event.target.value)}
        >
          <option value="">{MESSAGES.allCategories}</option>
          {(categories.data ?? []).map((name) => (
            <option key={name} value={name}>
              {name}
            </option>
          ))}
        </select>
        <button type="button" className="btn" onClick={() => setDialog({ kind: 'create' })}>
          {MESSAGES.addBook}
        </button>
      </div>

      <div className="card">
        {books.isLoading ? (
          <EmptyState message={MESSAGES.loading} />
        ) : rows.length === 0 ? (
          !loadError && <EmptyState message={MESSAGES.emptyBooks} />
        ) : (
          <table className="table">
            <thead>
              <tr>
                <th>Mã</th>
                <th>Tên sách</th>
                <th>Tác giả</th>
                <th>Thể loại</th>
                <th className="table__number">Số lượng</th>
                <th className="table__number">Còn lại</th>
                <th aria-label="Thao tác" />
              </tr>
            </thead>
            <tbody>
              {pageRows.map((book) => (
                <tr key={book.code}>
                  <td>{book.code}</td>
                  <td>{book.title}</td>
                  <td>{book.author}</td>
                  <td>{book.category}</td>
                  <td className="table__number">{book.quantity}</td>
                  <td className="table__number">{book.available}</td>
                  <td className="table__actions">
                    <button
                      type="button"
                      className="btn btn--outline btn--sm"
                      onClick={() => setDialog({ kind: 'edit', book })}
                    >
                      {MESSAGES.edit}
                    </button>
                    <button type="button" className="btn btn--outline-danger btn--sm" onClick={() => openDelete(book)}>
                      {MESSAGES.delete}
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
      <Pagination page={page} total={rows.length} onPageChange={(next) => setPageState({ filterKey, page: next })} />

      {dialog?.kind === 'create' && <BookForm onClose={() => setDialog(null)} />}
      {dialog?.kind === 'edit' && <BookForm book={dialog.book} onClose={() => setDialog(null)} />}
      {dialog?.kind === 'delete' && (
        <ConfirmDialog
          title="Xoá sách"
          message={`Xoá sách ${dialog.book.title}?`}
          confirmLabel={MESSAGES.delete}
          error={deleteError}
          busy={deleteState.isLoading}
          onConfirm={() => confirmDelete(dialog.book)}
          onCancel={() => setDialog(null)}
        />
      )}
    </section>
  )
}
