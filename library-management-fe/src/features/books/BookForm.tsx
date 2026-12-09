import { useRef, useState } from 'react'
import type { FormEvent } from 'react'
import type { BookDto } from '../../api/types'
import ErrorBanner from '../../components/ErrorBanner'
import FormField from '../../components/FormField'
import Modal from '../../components/Modal'
import { MESSAGES } from '../../constants/messages'
import { useApiError } from '../../hooks/useApiError'
import { useCreateBookMutation, useGetNextBookCodeQuery, useUpdateBookMutation } from './booksApi'

interface BookFormProps {
  // Không truyền book = thêm mới; có book = sửa.
  book?: BookDto
  onClose: () => void
}

interface FormValues {
  title: string
  author: string
  category: string
  publishedYear: string
  quantity: string
}

export default function BookForm({ book, onClose }: BookFormProps) {
  const isEdit = Boolean(book)
  const [values, setValues] = useState<FormValues>({
    title: book?.title ?? '',
    author: book?.author ?? '',
    category: book?.category ?? '',
    publishedYear: book?.publishedYear == null ? '' : String(book.publishedYear),
    quantity: book ? String(book.quantity) : '',
  })
  // null = chưa sửa tay, hiện mã gợi ý từ next-code (FR-004).
  const [codeInput, setCodeInput] = useState<string | null>(null)
  const yearInput = useRef<HTMLInputElement>(null)

  const nextCode = useGetNextBookCodeQuery(undefined, { skip: isEdit, refetchOnMountOrArgChange: true })
  const [createBook, createState] = useCreateBookMutation()
  const [updateBook, updateState] = useUpdateBookMutation()
  const saving = createState.isLoading || updateState.isLoading
  const error = useApiError(isEdit ? updateState.error : createState.error ?? nextCode.error)

  const code = book?.code ?? codeInput ?? nextCode.data?.code ?? ''
  const fieldError = (field: string) => (error?.field === field ? error.message : null)

  const setValue = (field: keyof FormValues) => (event: { target: { value: string } }) =>
    setValues((current) => ({ ...current, [field]: event.target.value }))

  const onSubmit = async (event: FormEvent) => {
    event.preventDefault()
    // Backend là nơi kiểm tra luật; ô trống gửi null để nhận VALIDATION_REQUIRED.
    const input = {
      ...values,
      publishedYear: toPublishedYear(values.publishedYear, yearInput.current?.validity.badInput ?? false),
      quantity: values.quantity === '' ? null : Number(values.quantity),
    }
    const result = book
      ? await updateBook({ code: book.code, ...input })
      : await createBook({ code, ...input })
    if (!('error' in result)) {
      onClose()
    }
  }

  return (
    <Modal title={isEdit ? 'Sửa sách' : 'Thêm sách'} onClose={onClose}>
      <form onSubmit={onSubmit} noValidate>
        {error && !error.field && <ErrorBanner error={error} />}
        <div className="form-grid">
          <FormField label="Mã sách" htmlFor="book-code" error={fieldError('code')}>
            <input
              id="book-code"
              className="input"
              value={code}
              placeholder={nextCode.isLoading ? MESSAGES.loading : undefined}
              disabled={isEdit}
              onChange={(event) => setCodeInput(event.target.value)}
            />
          </FormField>
          <FormField label="Tên sách" htmlFor="book-title" error={fieldError('title')}>
            <input id="book-title" className="input" value={values.title} onChange={setValue('title')} />
          </FormField>
          <FormField label="Tác giả" htmlFor="book-author" error={fieldError('author')}>
            <input id="book-author" className="input" value={values.author} onChange={setValue('author')} />
          </FormField>
          <FormField label="Thể loại" htmlFor="book-category" error={fieldError('category')}>
            <input id="book-category" className="input" value={values.category} onChange={setValue('category')} />
          </FormField>
          <FormField label={MESSAGES.publishedYear} htmlFor="book-published-year" error={fieldError('publishedYear')}>
            <input
              id="book-published-year"
              ref={yearInput}
              className="input"
              type="number"
              value={values.publishedYear}
              onChange={setValue('publishedYear')}
            />
          </FormField>
          <FormField label="Số lượng" htmlFor="book-quantity" error={fieldError('quantity')}>
            <input
              id="book-quantity"
              className="input"
              type="number"
              min={1}
              max={9999}
              step={1}
              value={values.quantity}
              onChange={setValue('quantity')}
            />
          </FormField>
        </div>
        <div className="modal__actions">
          <button type="button" className="btn btn--outline" onClick={onClose}>
            {MESSAGES.cancel}
          </button>
          <button type="submit" className="btn" disabled={saving}>
            {MESSAGES.save}
          </button>
        </div>
      </form>
    </Modal>
  )
}

// Ô type="number" gõ chữ thì value rỗng nhưng badInput = true: gửi chuỗi không phải số để backend báo
// BOOK_PUBLISHED_YEAR_INVALID, không lưu im lặng thành "không có năm" (dd/book.md §5).
function toPublishedYear(value: string, badInput: boolean): number | string | null {
  if (badInput) return 'invalid'
  return value === '' ? null : Number(value)
}
