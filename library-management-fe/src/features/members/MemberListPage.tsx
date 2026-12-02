import { useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import type { MemberDto } from '../../api/types'
import ConfirmDialog from '../../components/ConfirmDialog'
import EmptyState from '../../components/EmptyState'
import ErrorBanner from '../../components/ErrorBanner'
import Pagination, { PAGE_SIZE } from '../../components/Pagination'
import { MESSAGES } from '../../constants/messages'
import { SEARCH_PARAM } from '../../constants/routes'
import { useApiError } from '../../hooks/useApiError'
import { useDebounce } from '../../hooks/useDebounce'
import MemberForm from './MemberForm'
import { useDeleteMemberMutation, useGetMembersQuery } from './membersApi'

type Dialog =
  | { kind: 'create' }
  | { kind: 'edit'; member: MemberDto }
  | { kind: 'delete'; member: MemberDto }
  | null

export default function MemberListPage() {
  const [searchParams] = useSearchParams()
  const search = useDebounce(searchParams.get(SEARCH_PARAM) ?? '')

  // Trang gắn với từ khoá hiện tại: đổi tìm kiếm là về trang 1 (§5.2).
  const [pageState, setPageState] = useState({ search, page: 1 })
  const page = pageState.search === search ? pageState.page : 1

  const [dialog, setDialog] = useState<Dialog>(null)

  const members = useGetMembersQuery({ search })
  const [deleteMember, deleteState] = useDeleteMemberMutation()
  const loadError = useApiError(members.error)
  const deleteError = useApiError(deleteState.error)

  const rows = members.data ?? []
  const pageRows = rows.slice((page - 1) * PAGE_SIZE, page * PAGE_SIZE)

  const openDelete = (member: MemberDto) => {
    deleteState.reset()
    setDialog({ kind: 'delete', member })
  }

  const confirmDelete = async (member: MemberDto) => {
    const result = await deleteMember(member.code)
    if (!('error' in result)) {
      setDialog(null)
    }
  }

  return (
    <section>
      <ErrorBanner error={loadError} />
      <div className="toolbar">
        <button type="button" className="btn" onClick={() => setDialog({ kind: 'create' })}>
          {MESSAGES.addMember}
        </button>
      </div>

      <div className="card">
        {members.isLoading ? (
          <EmptyState message={MESSAGES.loading} />
        ) : rows.length === 0 ? (
          !loadError && <EmptyState message={MESSAGES.emptyMembers} />
        ) : (
          <table className="table">
            <thead>
              <tr>
                <th>Mã</th>
                <th>Họ tên</th>
                <th>Email</th>
                <th>Ngày đăng ký</th>
                <th className="table__number">Số sách chưa trả</th>
                <th aria-label="Thao tác" />
              </tr>
            </thead>
            <tbody>
              {pageRows.map((member) => (
                <tr key={member.code}>
                  <td>{member.code}</td>
                  <td>{member.fullName}</td>
                  <td>{member.email}</td>
                  <td>{member.registeredDate}</td>
                  <td className="table__number">{member.activeLoanCount}</td>
                  <td className="table__actions">
                    <button
                      type="button"
                      className="btn btn--outline btn--sm"
                      onClick={() => setDialog({ kind: 'edit', member })}
                    >
                      {MESSAGES.edit}
                    </button>
                    <button
                      type="button"
                      className="btn btn--outline-danger btn--sm"
                      onClick={() => openDelete(member)}
                    >
                      {MESSAGES.delete}
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
      <Pagination page={page} total={rows.length} onPageChange={(next) => setPageState({ search, page: next })} />

      {dialog?.kind === 'create' && <MemberForm onClose={() => setDialog(null)} />}
      {dialog?.kind === 'edit' && <MemberForm member={dialog.member} onClose={() => setDialog(null)} />}
      {dialog?.kind === 'delete' && (
        <ConfirmDialog
          title="Xoá thành viên"
          message={`Xoá thành viên ${dialog.member.fullName}?`}
          confirmLabel={MESSAGES.delete}
          error={deleteError}
          busy={deleteState.isLoading}
          onConfirm={() => confirmDelete(dialog.member)}
          onCancel={() => setDialog(null)}
        />
      )}
    </section>
  )
}
