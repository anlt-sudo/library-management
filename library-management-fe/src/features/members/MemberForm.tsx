import { useState } from 'react'
import type { FormEvent } from 'react'
import type { MemberDto } from '../../api/types'
import ErrorBanner from '../../components/ErrorBanner'
import FormField from '../../components/FormField'
import Modal from '../../components/Modal'
import { MESSAGES } from '../../constants/messages'
import { useApiError } from '../../hooks/useApiError'
import { useCreateMemberMutation, useGetNextMemberCodeQuery, useUpdateMemberMutation } from './membersApi'

interface MemberFormProps {
  // Không truyền member = thêm mới; có member = sửa.
  member?: MemberDto
  onClose: () => void
}

interface FormValues {
  fullName: string
  email: string
}

export default function MemberForm({ member, onClose }: MemberFormProps) {
  const isEdit = Boolean(member)
  const [values, setValues] = useState<FormValues>({
    fullName: member?.fullName ?? '',
    email: member?.email ?? '',
  })
  // null = chưa sửa tay, hiện mã gợi ý từ next-code (FR-012).
  const [codeInput, setCodeInput] = useState<string | null>(null)

  const nextCode = useGetNextMemberCodeQuery(undefined, { skip: isEdit, refetchOnMountOrArgChange: true })
  const [createMember, createState] = useCreateMemberMutation()
  const [updateMember, updateState] = useUpdateMemberMutation()
  const saving = createState.isLoading || updateState.isLoading
  const error = useApiError(isEdit ? updateState.error : createState.error ?? nextCode.error)

  const code = member?.code ?? codeInput ?? nextCode.data?.code ?? ''
  const fieldError = (field: string) => (error?.field === field ? error.message : null)

  const setValue = (field: keyof FormValues) => (event: { target: { value: string } }) =>
    setValues((current) => ({ ...current, [field]: event.target.value }))

  const onSubmit = async (event: FormEvent) => {
    event.preventDefault()
    // Backend là nơi kiểm tra luật (kể cả định dạng email); form để noValidate.
    const result = member
      ? await updateMember({ code: member.code, ...values })
      : await createMember({ code, ...values })
    if (!('error' in result)) {
      onClose()
    }
  }

  return (
    <Modal title={isEdit ? 'Sửa thành viên' : 'Thêm thành viên'} onClose={onClose}>
      <form onSubmit={onSubmit} noValidate>
        {error && !error.field && <ErrorBanner error={error} />}
        <div className="form-grid">
          <FormField label="Mã thành viên" htmlFor="member-code" error={fieldError('code')}>
            <input
              id="member-code"
              className="input"
              value={code}
              placeholder={nextCode.isLoading ? MESSAGES.loading : undefined}
              disabled={isEdit}
              onChange={(event) => setCodeInput(event.target.value)}
            />
          </FormField>
          <FormField label="Họ tên" htmlFor="member-full-name" error={fieldError('fullName')}>
            <input id="member-full-name" className="input" value={values.fullName} onChange={setValue('fullName')} />
          </FormField>
          <FormField label="Email" htmlFor="member-email" error={fieldError('email')}>
            <input
              id="member-email"
              className="input"
              type="email"
              value={values.email}
              onChange={setValue('email')}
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
