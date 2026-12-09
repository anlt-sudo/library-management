// Chuỗi giao diện dùng chung. Thông báo lỗi nghiệp vụ do backend trả về (architecture.md §5.3), không khai báo ở đây.
export const MESSAGES = {
  loading: 'Đang tải…',
  emptyBooks: 'Không có sách nào',
  emptyMembers: 'Không có thành viên nào',
  emptyLoans: 'Không có phiếu mượn nào',
  confirm: 'Xác nhận',
  cancel: 'Huỷ',
  close: 'Đóng',
  save: 'Lưu',
  edit: 'Sửa',
  delete: 'Xoá',
  allCategories: 'Tất cả thể loại',
  addBook: '+ Thêm sách',
  publishedYearColumn: 'Năm XB',
  publishedYear: 'Năm xuất bản',
  noValue: '—',
  addMember: '+ Thêm thành viên',
  addLoan: '+ Lập phiếu',
  returnLoan: 'Trả sách',
  // Dùng khi lỗi không đến từ ApiResponse (mất mạng, máy chủ không trả JSON); khớp INTERNAL_ERROR ở §5.3.
  internalErrorCode: 'INTERNAL_ERROR',
  internalErrorMessage: 'Hệ thống gặp lỗi, vui lòng thử lại.',
} as const
