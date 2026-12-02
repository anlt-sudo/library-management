import { baseApi } from '../../api/baseApi'
import type { MemberDto } from '../../api/types'

export interface MemberQuery {
  search?: string
}

export interface MemberInput {
  fullName: string
  email: string
}

export interface CreateMemberInput extends MemberInput {
  code: string
}

// Bỏ tham số rỗng để URL gọn và cache RTK Query không tách "" với undefined.
function toParams({ search }: MemberQuery): Record<string, string> {
  return search?.trim() ? { search: search.trim() } : {}
}

export const membersApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getMembers: build.query<MemberDto[], MemberQuery>({
      query: (args) => ({ url: '/members', params: toParams(args) }),
      providesTags: ['Members'],
    }),
    // Không cache: mỗi lần mở form thêm phải lấy mã mới nhất (FR-012).
    getNextMemberCode: build.query<{ code: string }, void>({
      query: () => '/members/next-code',
      keepUnusedDataFor: 0,
    }),
    createMember: build.mutation<MemberDto, CreateMemberInput>({
      query: (body) => ({ url: '/members', method: 'POST', body }),
      invalidatesTags: ['Members'],
    }),
    // Không gửi code trong body: mã thành viên không sửa được (FR-014).
    updateMember: build.mutation<MemberDto, MemberInput & { code: string }>({
      query: ({ code, ...body }) => ({ url: `/members/${encodeURIComponent(code)}`, method: 'PUT', body }),
      invalidatesTags: ['Members'],
    }),
    deleteMember: build.mutation<null, string>({
      query: (code) => ({ url: `/members/${encodeURIComponent(code)}`, method: 'DELETE' }),
      invalidatesTags: ['Members'],
    }),
  }),
})

export const {
  useGetMembersQuery,
  useGetNextMemberCodeQuery,
  useCreateMemberMutation,
  useUpdateMemberMutation,
  useDeleteMemberMutation,
} = membersApi
