import '@testing-library/jest-dom/vitest'
import { cleanup } from '@testing-library/react'
import { afterEach } from 'vitest'

// Vitest không bật globals nên RTL không tự dọn DOM sau mỗi test.
afterEach(cleanup)

// Request của Node (undici) không nhận URL tương đối như "/api/books" mà RTK Query tạo ra;
// trình duyệt thì ghép với origin của trang. Làm giống trình duyệt để test gọi API giả được.
class BrowserLikeRequest extends Request {
  constructor(input: RequestInfo | URL, init?: RequestInit) {
    super(typeof input === 'string' ? new URL(input, window.location.origin) : input, init)
  }
}
globalThis.Request = BrowserLikeRequest
