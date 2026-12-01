import type { ApiError } from '../api/types'

interface ErrorBannerProps {
  error: ApiError | null | undefined
}

export default function ErrorBanner({ error }: ErrorBannerProps) {
  if (!error) {
    return null
  }

  return (
    <div className="error-banner" role="alert">
      [{error.code}] {error.message}
    </div>
  )
}
