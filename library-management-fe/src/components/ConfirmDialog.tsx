import type { ApiError } from '../api/types'
import { MESSAGES } from '../constants/messages'
import ErrorBanner from './ErrorBanner'
import Modal from './Modal'

interface ConfirmDialogProps {
  title: string
  message: string
  confirmLabel?: string
  error?: ApiError | null
  busy?: boolean
  onConfirm: () => void
  onCancel: () => void
}

export default function ConfirmDialog({
  title,
  message,
  confirmLabel = MESSAGES.confirm,
  error,
  busy = false,
  onConfirm,
  onCancel,
}: ConfirmDialogProps) {
  return (
    <Modal title={title} onClose={onCancel}>
      <ErrorBanner error={error} />
      <p>{message}</p>
      <div className="modal__actions">
        <button type="button" className="btn btn--outline" onClick={onCancel}>
          {MESSAGES.cancel}
        </button>
        <button type="button" className="btn btn--danger" disabled={busy} onClick={onConfirm}>
          {confirmLabel}
        </button>
      </div>
    </Modal>
  )
}
