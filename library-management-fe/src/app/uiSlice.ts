import { createSlice } from '@reduxjs/toolkit'
import type { PayloadAction } from '@reduxjs/toolkit'

export interface Notice {
  type: 'success' | 'error'
  text: string
}

interface UiState {
  notice: Notice | null
}

const initialState: UiState = { notice: null }

const uiSlice = createSlice({
  name: 'ui',
  initialState,
  reducers: {
    showNotice(state, action: PayloadAction<Notice>) {
      state.notice = action.payload
    },
    clearNotice(state) {
      state.notice = null
    },
  },
})

export const { showNotice, clearNotice } = uiSlice.actions
export default uiSlice.reducer
