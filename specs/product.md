# Thư viện Sách Mini — Product Spec

**Status**: Draft | **Created**: 2026-12-01 | **Updated**: 2026-12-09 (yêu cầu thay đổi: năm xuất bản của sách; bỏ phân trang)
**Input**: "docs/Bài_tập_sử_dụng_AI.md — mục 1. Yêu cầu nghiệp vụ: ứng dụng web quản lý mượn trả sách cho một thư viện nhỏ; người dùng duy nhất là thủ thư."

> Tệp này đóng vai trò **RD (Requirement Definition)**: chức năng, luật nghiệp vụ, tiêu chí chấp nhận và danh sách câu hỏi còn mơ hồ (§9).

## 1. Vision

Thủ thư của một thư viện nhỏ đang theo dõi sách, thành viên và việc mượn trả bằng tay nên dễ sai số lượng và khó biết ai đang giữ sách quá hạn. Ứng dụng giúp thủ thư quản lý sách và thành viên, lập phiếu mượn và ghi nhận trả sách. Hệ thống tự áp dụng các luật mượn của thư viện, nên số sách còn lại luôn đúng và phiếu quá hạn được nhận ra ngay.

## 2. Users

| Persona | Goal | Notes |
|---------|------|-------|
| Thủ thư | Tra cứu và cập nhật sách, thành viên; lập phiếu mượn, ghi nhận trả sách; theo dõi phiếu quá hạn | Người dùng duy nhất, không cần đăng nhập. Dùng trình duyệt trên máy tính tại quầy |

## 3. User Stories

### US1 — Quản lý sách (P1 · MVP)

Thủ thư xem danh sách sách cùng số cuốn còn lại và năm xuất bản, tìm theo tên hoặc tác giả, lọc theo thể loại, sắp xếp theo năm xuất bản, và thêm, sửa, xoá sách.

**Why P1**: chưa có sách thì không có gì để cho mượn; đây là entity đầu tiên trong thứ tự làm.
**Independent test**: chỉ với màn hình Sách, thủ thư thêm một sách, tìm thấy nó, sửa số lượng rồi xoá nó.

**Acceptance**:
1. **Given** có sách trong hệ thống, **When** thủ thư mở danh sách sách, **Then** mỗi dòng hiển thị mã, tên, tác giả, thể loại, năm xuất bản (để trống nếu không có), số lượng và số còn lại; danh sách sắp theo mã sách tăng dần và hiện toàn bộ kết quả, không chia trang. (updated 2026-12-09)
2. **Given** có sách "Dế Mèn phiêu lưu ký" của Tô Hoài, **When** thủ thư tìm "dế mèn" hoặc "tô hoài", **Then** sách đó xuất hiện trong kết quả.
3. **Given** có sách thuộc nhiều thể loại, **When** thủ thư lọc theo một thể loại, **Then** chỉ hiện sách thuộc thể loại đó.
4. **Given** sách cuối cùng có mã `B0007`, **When** thủ thư mở form thêm sách, **Then** ô mã được điền sẵn `B0008` và thủ thư sửa được trước khi lưu.
5. **Given** form thêm sách hợp lệ, **When** thủ thư lưu, **Then** sách xuất hiện trong danh sách với số còn lại bằng số lượng.
6. **Given** mã nhập vào sai định dạng hoặc đã được dùng, **When** thủ thư lưu, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
7. **Given** một sách đã lưu, **When** thủ thư mở form sửa, **Then** mã sách không sửa được.
8. **Given** sách có 5 cuốn và 3 cuốn đang được mượn, **When** thủ thư sửa số lượng thành 2, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
9. **Given** sách còn phiếu chưa trả, **When** thủ thư xoá sách, **Then** hệ thống từ chối theo BR-04 và hiện mã lỗi kèm thông báo tiếng Việt.
10. **Given** sách không còn phiếu chưa trả, **When** thủ thư xoá sách, **Then** sách biến mất khỏi danh sách và khỏi lựa chọn khi lập phiếu, còn các phiếu đã trả của sách vẫn hiển thị đủ tên sách.
11. **Given** form thêm hoặc sửa sách, **When** thủ thư nhập năm xuất bản từ 1900 đến năm hiện tại hoặc để trống, **Then** sách được lưu với năm đó (hoặc không có năm); khi sửa, thủ thư xoá được năm đã nhập. (added 2026-12-09)
12. **Given** năm hiện tại là 2026, **When** thủ thư nhập năm xuất bản là 1899, 2027, chữ "abc" hoặc số thập phân 2001.5 rồi lưu, **Then** hệ thống từ chối, hiện mã lỗi kèm thông báo tiếng Việt và chỉ rõ lỗi ở ô năm xuất bản. (added 2026-12-09)
13. **Given** có sách năm 1952, sách năm 1988 và sách không có năm, **When** thủ thư chọn sắp theo năm tăng dần, **Then** thứ tự là 1952 → 1988 → sách không có năm; chọn giảm dần thì 1988 → 1952 → sách không có năm. Sách cùng năm, hoặc cùng không có năm, xếp theo mã tăng dần. (added 2026-12-09)
14. **Given** thủ thư đang tìm kiếm hoặc lọc theo thể loại, **When** thủ thư sắp theo năm, **Then** toàn bộ kết quả tìm/lọc được sắp xếp, tìm kiếm và bộ lọc vẫn giữ nguyên. (added 2026-12-09)

### US2 — Quản lý thành viên (P1 · MVP)

Thủ thư xem danh sách thành viên cùng số sách họ chưa trả, tìm theo tên hoặc email, và thêm, sửa, xoá thành viên.

**Why P1**: phải có thành viên mới lập được phiếu mượn; đây là entity thứ hai trong thứ tự làm.
**Independent test**: chỉ với màn hình Thành viên, thủ thư thêm một thành viên, tìm thấy họ theo email, sửa họ tên rồi xoá họ.

**Acceptance**:
1. **Given** có thành viên trong hệ thống, **When** thủ thư mở danh sách thành viên, **Then** mỗi dòng hiển thị mã, họ tên, email, ngày đăng ký và số sách chưa trả.
2. **Given** có thành viên "Nguyễn Văn An" với email `an.nguyen@example.com`, **When** thủ thư tìm "văn an" hoặc "an.nguyen", **Then** thành viên đó xuất hiện trong kết quả.
3. **Given** thành viên cuối cùng có mã `M0012`, **When** thủ thư mở form thêm thành viên, **Then** ô mã được điền sẵn `M0013` và thủ thư sửa được trước khi lưu.
4. **Given** form thêm thành viên hợp lệ, **When** thủ thư lưu, **Then** thành viên xuất hiện với ngày đăng ký là hôm nay và số sách chưa trả là 0.
5. **Given** email đã thuộc về một thành viên khác, **When** thủ thư thêm hoặc sửa thành viên với email đó, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
6. **Given** email sai định dạng hoặc mã thành viên sai định dạng hay đã được dùng, **When** thủ thư lưu, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
7. **Given** thành viên còn phiếu chưa trả, **When** thủ thư xoá thành viên, **Then** hệ thống từ chối theo BR-04 và hiện mã lỗi kèm thông báo tiếng Việt.
8. **Given** thành viên không còn phiếu chưa trả, **When** thủ thư xoá thành viên, **Then** thành viên biến mất khỏi danh sách và khỏi lựa chọn khi lập phiếu, còn các phiếu đã trả của họ vẫn hiển thị đủ họ tên.

### US3 — Mượn và trả sách (P1 · MVP)

Thủ thư lập phiếu mượn cho một thành viên và một cuốn sách, với ngày mượn do thủ thư chọn. Hệ thống tự tính hạn trả và áp dụng các luật mượn. Khi thành viên trả sách, thủ thư ghi nhận ngày trả.

**Why P1**: đây là nghiệp vụ chính của thư viện và là nơi áp dụng BR-01, BR-02, BR-03.
**Independent test**: với một sách và một thành viên có sẵn, thủ thư lập phiếu, thấy số còn lại giảm 1, ghi nhận trả, thấy số còn lại tăng lại; các trường hợp vi phạm luật đều bị từ chối.

**Acceptance**:
1. **Given** thành viên chưa có phiếu nào và sách còn ít nhất 1 cuốn, **When** thủ thư lập phiếu với ngày mượn 2026-12-01, **Then** phiếu được tạo với hạn trả 2026-12-15 (BR-02); số còn lại của sách giảm 1 và số sách chưa trả của thành viên tăng 1.
2. **Given** form lập phiếu, **When** thủ thư không chọn ngày mượn, **Then** ngày mượn mặc định là hôm nay.
3. **Given** ngày mượn sau hôm nay, **When** thủ thư lưu phiếu, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
4. **Given** thành viên đang có 3 phiếu chưa trả, **When** thủ thư lập phiếu thứ 4, **Then** hệ thống từ chối theo BR-01 và hiện mã lỗi kèm thông báo tiếng Việt.
5. **Given** thành viên đang có ít nhất 1 phiếu quá hạn, **When** thủ thư lập phiếu mới cho họ, **Then** hệ thống từ chối theo BR-03 và hiện mã lỗi kèm thông báo tiếng Việt.
6. **Given** sách có số còn lại là 0, **When** thủ thư lập phiếu cho sách đó, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
7. **Given** thành viên đang mượn chưa trả một cuốn của sách X, **When** thủ thư lập thêm phiếu cho cùng sách X và các luật khác đều thoả, **Then** phiếu được tạo.
8. **Given** một phiếu chưa trả, **When** thủ thư ghi nhận trả với ngày trả mặc định là hôm nay, **Then** phiếu chuyển sang "Đã trả"; số còn lại của sách tăng 1 và số sách chưa trả của thành viên giảm 1.
9. **Given** một phiếu chưa trả, **When** thủ thư chọn ngày trả trước ngày mượn hoặc sau hôm nay, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
10. **Given** một phiếu đã trả, **When** thủ thư ghi nhận trả lần nữa, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.

### US4 — Danh sách phiếu mượn và theo dõi quá hạn (P2)

Thủ thư xem tất cả phiếu mượn, lọc theo trạng thái Đang mượn / Quá hạn / Đã trả. Phiếu quá hạn được hiển thị nổi bật.

**Why P2**: đề bài bắt buộc, nhưng chỉ dùng được khi đã lập được phiếu (US3).
**Independent test**: với dữ liệu mẫu có đủ ba trạng thái, thủ thư lọc từng trạng thái và nhận ra ngay phiếu quá hạn.

**Acceptance**:
1. **Given** có phiếu ở cả ba trạng thái, **When** thủ thư mở danh sách phiếu, **Then** mỗi dòng hiển thị mã phiếu, thành viên, sách, ngày mượn, hạn trả, ngày trả (nếu có) và trạng thái.
2. **Given** hôm nay là 2026-12-16 và một phiếu chưa trả có hạn trả 2026-12-15, **When** thủ thư xem danh sách, **Then** phiếu có trạng thái "Quá hạn" và được hiển thị nổi bật.
3. **Given** hôm nay là 2026-12-15 và một phiếu chưa trả có hạn trả 2026-12-15, **When** thủ thư xem danh sách, **Then** phiếu có trạng thái "Đang mượn".
4. **Given** có phiếu ở cả ba trạng thái, **When** thủ thư lọc theo một trạng thái, **Then** chỉ hiện phiếu thuộc trạng thái đó; mỗi phiếu thuộc đúng một trạng thái.
5. **Given** ứng dụng vừa được cài với dữ liệu mẫu, **When** thủ thư mở danh sách phiếu, **Then** có ít nhất 1 phiếu quá hạn.

### Edge cases

- Danh sách rỗng hoặc tìm kiếm không có kết quả: hiển thị thông báo "không có dữ liệu", không hiện bảng trống.
- Lập phiếu lùi ngày khiến hạn trả đã qua: phiếu là "Quá hạn" ngay khi tạo, và thành viên bị BR-03 chặn ở lần mượn sau (xem §9, câu hỏi mở OQ-02).
- Sách hoặc thành viên đã xoá không xuất hiện trong lựa chọn khi lập phiếu.
- Một lần lập phiếu vi phạm nhiều luật cùng lúc: hệ thống báo một lỗi theo thứ tự kiểm tra cố định (thứ tự này chốt trong DD của Phiếu mượn).
- Trả sách đúng vào hạn trả, hoặc sau hạn trả: phiếu đều chuyển sang "Đã trả". Không có tiền phạt.

## 4. Functional Requirements

**Sách**
- **FR-001** (US1): Danh sách sách MUST hiển thị mã, tên, tác giả, thể loại, năm xuất bản (nếu có), số lượng và số còn lại. Số còn lại = số lượng − số phiếu chưa trả của sách. Mặc định sắp theo mã sách tăng dần. (updated 2026-12-09)
- **FR-002** (US1): Thủ thư MUST tìm được sách theo tên hoặc tác giả, khớp một phần, không phân biệt hoa thường.
- **FR-003** (US1): Thủ thư MUST lọc được sách theo thể loại; bộ lọc kết hợp được với tìm kiếm.
- **FR-004** (US1): Khi thêm sách, ô mã MUST được điền sẵn mã kế tiếp; thủ thư sửa được trước khi lưu. Mã MUST có dạng `B` + 4 chữ số và chưa từng được dùng, kể cả bởi sách đã xoá.
- **FR-005** (US1): Tên, tác giả, thể loại MUST bắt buộc; số lượng MUST là số nguyên ≥ 1.
- **FR-006** (US1): Thủ thư MUST sửa được sách, trừ mã sách.
- **FR-007** (US1): Hệ thống MUST từ chối sửa số lượng xuống thấp hơn số phiếu chưa trả của sách.
- **FR-008** (US1, BR-04): Hệ thống MUST từ chối xoá sách còn phiếu chưa trả.
- **FR-009** (US1): Xoá sách MUST ẩn sách khỏi danh sách và khỏi lựa chọn khi lập phiếu, đồng thời giữ nguyên thông tin sách trên các phiếu cũ.
- **FR-033** (US1, added 2026-12-09): Sách MUST có năm xuất bản **không bắt buộc**. Thủ thư nhập được năm khi thêm và khi sửa sách, và xoá được năm khi sửa. Nếu có, năm MUST là số nguyên từ 1900 đến năm hiện tại (năm của "hôm nay" theo FR-032; năm hiện tại hợp lệ). Nhập sai (ngoài khoảng, chữ, số thập phân) MUST bị từ chối bằng **một** mã lỗi chung, thông báo tiếng Việt và chỉ rõ trường năm xuất bản.
- **FR-034** (US1, added 2026-12-09): Thủ thư MUST sắp được danh sách sách theo năm xuất bản tăng dần hoặc giảm dần. Ở cả hai chiều, sách không có năm xếp cuối; sách cùng năm (hoặc cùng không có năm) xếp theo mã tăng dần. Sắp xếp áp dụng trên toàn bộ kết quả và kết hợp được với tìm kiếm (FR-002) và lọc thể loại (FR-003).

**Thành viên**
- **FR-010** (US2): Danh sách thành viên MUST hiển thị mã, họ tên, email, ngày đăng ký và số sách chưa trả.
- **FR-011** (US2): Thủ thư MUST tìm được thành viên theo họ tên hoặc email, khớp một phần, không phân biệt hoa thường.
- **FR-012** (US2): Khi thêm thành viên, ô mã MUST được điền sẵn mã kế tiếp; thủ thư sửa được trước khi lưu. Mã MUST có dạng `M` + 4 chữ số và chưa từng được dùng. Ngày đăng ký MUST là ngày tạo (hôm nay).
- **FR-013** (US2): Họ tên MUST bắt buộc. Email MUST bắt buộc, đúng định dạng và duy nhất trong số các thành viên chưa xoá.
- **FR-014** (US2): Thủ thư MUST sửa được họ tên và email của thành viên; mã và ngày đăng ký không sửa được.
- **FR-015** (US2, BR-04): Hệ thống MUST từ chối xoá thành viên còn phiếu chưa trả.
- **FR-016** (US2): Xoá thành viên MUST ẩn thành viên khỏi danh sách và khỏi lựa chọn khi lập phiếu, đồng thời giữ nguyên thông tin thành viên trên các phiếu cũ.

**Mượn và trả**
- **FR-017** (US3): Thủ thư MUST lập được phiếu mượn gồm đúng một thành viên chưa xoá, một sách chưa xoá và ngày mượn (mặc định hôm nay). Mỗi phiếu là một cuốn.
- **FR-018** (US3): Hệ thống MUST từ chối ngày mượn sau hôm nay.
- **FR-019** (US3, BR-02): Hạn trả MUST bằng ngày mượn + 14 ngày.
- **FR-020** (US3, BR-01): Hệ thống MUST từ chối lập phiếu khi thành viên đang có 3 phiếu chưa trả.
- **FR-021** (US3, BR-03): Hệ thống MUST từ chối lập phiếu khi thành viên đang có ít nhất 1 phiếu quá hạn.
- **FR-022** (US3): Hệ thống MUST từ chối lập phiếu khi sách có số còn lại là 0.
- **FR-023** (US3): Thành viên MUST được mượn nhiều cuốn của cùng một sách cùng lúc, miễn là thoả FR-020, FR-021, FR-022.
- **FR-024** (US3): Thủ thư MUST ghi nhận trả được một phiếu chưa trả với ngày trả do thủ thư chọn (mặc định hôm nay). Ngày trả không được trước ngày mượn và không được sau hôm nay.
- **FR-025** (US3): Hệ thống MUST từ chối ghi nhận trả một phiếu đã trả.

**Danh sách phiếu**
- **FR-026** (US4): Danh sách phiếu MUST hiển thị mã phiếu, thành viên, sách, ngày mượn, hạn trả, ngày trả (nếu có) và trạng thái.
- **FR-027** (US4): Trạng thái phiếu MUST được xác định như sau: **Đã trả** nếu đã có ngày trả; **Quá hạn** nếu chưa trả và hôm nay sau hạn trả; **Đang mượn** nếu chưa trả và hôm nay không sau hạn trả.
- **FR-028** (US4): Thủ thư MUST lọc được phiếu theo một trong ba trạng thái, hoặc xem tất cả.
- **FR-029** (US4): Phiếu quá hạn MUST được hiển thị nổi bật so với các phiếu khác.

**Chung**
- **FR-030** (US1–US4): Mọi lỗi MUST có mã lỗi và thông báo tiếng Việt rõ ràng, hiển thị cho thủ thư.
- **FR-031** (US4): Ứng dụng MUST có dữ liệu mẫu gồm sách, thành viên và phiếu ở cả ba trạng thái, trong đó có ít nhất 1 phiếu quá hạn.
- **FR-032** (US3, US4): Ngày "hôm nay" mà mọi luật sử dụng MUST đến từ một nguồn duy nhất và thay được khi kiểm thử.

## 5. Key Entities

- **Sách**: một đầu sách của thư viện. Có mã (`B0001`), tên, tác giả, thể loại, năm xuất bản (không bắt buộc, FR-033), số lượng. Số còn lại được suy ra từ số lượng và các phiếu chưa trả. Có thể ở trạng thái đã xoá (ẩn).
- **Thành viên**: người được mượn sách. Có mã (`M0001`), họ tên, email, ngày đăng ký. Số sách chưa trả được suy ra từ các phiếu. Có thể ở trạng thái đã xoá (ẩn).
- **Phiếu mượn**: ghi nhận một thành viên mượn một cuốn của một sách. Có mã phiếu, ngày mượn, hạn trả, ngày trả (khi đã trả). Trạng thái được suy ra theo FR-027. Một thành viên có nhiều phiếu; một sách có nhiều phiếu.

## 6. Success Criteria

- **SC-001**: 100% thao tác vi phạm BR-01, BR-02, BR-03, BR-04 và các luật ở FR-004…FR-025, FR-033 bị từ chối, kèm mã lỗi và thông báo tiếng Việt. (updated 2026-12-09)
- **SC-002**: Sau mọi thao tác mượn, trả, sửa số lượng, số còn lại của sách và số sách chưa trả của thành viên luôn khớp với các phiếu (0 sai lệch khi kiểm tra trên dữ liệu mẫu).
- **SC-003**: Thủ thư lập xong một phiếu mượn trong không quá 30 giây và không quá 4 thao tác, tính từ màn hình danh sách phiếu.
- **SC-004**: Mở danh sách phiếu, thủ thư nhận ra mọi phiếu quá hạn mà không cần dùng bộ lọc.
- **SC-005**: Thủ thư tìm thấy một sách hoặc thành viên đã biết tên trong không quá 10 giây.

## 7. Scope

**In (MVP)**: US1, US2, US3. US4 cũng bắt buộc theo đề bài, làm ngay sau MVP. Dữ liệu mẫu, thông báo lỗi tiếng Việt có mã lỗi.

**Out (not now)**: đăng nhập, phân quyền, tiền phạt, gia hạn, đặt trước sách (đề bài cấm, không làm kể cả khi AI đề xuất). Ngoài ra không làm: sửa hoặc xoá phiếu mượn, quản lý nhiều chi nhánh, mã vạch, gửi thông báo hay email nhắc hạn, báo cáo thống kê, nhập/xuất dữ liệu, khôi phục sách hoặc thành viên đã xoá, **phân trang** danh sách (đề không yêu cầu; người ra đề trả lời OQ-12 ngày 2026-12-09), tìm kiếm hoặc lọc theo năm xuất bản (OQ-13).

## 8. Assumptions

- Phiếu quá hạn là phiếu chưa trả mà hôm nay **sau** hạn trả; đúng ngày hạn trả vẫn là "Đang mượn".
- Ba trạng thái loại trừ nhau: phiếu quá hạn không đồng thời thuộc "Đang mượn".
- Sách có số còn lại là 0 thì không cho mượn (đề không ghi thành luật, nhưng không thể cho mượn cuốn không có).
- Thể loại là chữ tự do; bộ lọc thể loại lấy từ các giá trị đang có.
- Mã phiếu do hệ thống tự sinh; thủ thư không nhập.
- Phiếu mượn không sửa và không xoá được; chỉ ghi nhận trả.
- Tìm kiếm khớp một phần, không phân biệt hoa thường.
- Chỉ có một thủ thư thao tác tại một thời điểm; không xử lý nhiều người sửa cùng lúc.

## 9. Clarifications

- 2026-12-01 Q: Mã sách và mã thành viên do ai tạo? → A: Hệ thống điền sẵn mã kế tiếp, thủ thư sửa được trước khi lưu (C). → FR-004, FR-012.
- 2026-12-01 Q: Xoá sách hoặc thành viên chỉ còn phiếu đã trả thì lịch sử phiếu xử lý thế nào? → A: Xoá mềm (ẩn), phiếu cũ vẫn hiển thị đủ thông tin (A). → FR-009, FR-016.
- 2026-12-01 Q: Sửa số lượng sách xuống thấp hơn số cuốn đang mượn? → A: Từ chối, báo lỗi có mã lỗi (A). → FR-007.
- 2026-12-01 Q: Ngày mượn và ngày trả có chọn được không? → A: Thủ thư chọn được, không quá hôm nay (B). → FR-017, FR-018, FR-024.
- 2026-12-01 Q: Một thành viên có được mượn 2 cuốn của cùng một sách khi cuốn trước chưa trả? → A: Có, chỉ bị giới hạn bởi BR-01 và số còn lại (B). → FR-023.

**2026-12-09 — Yêu cầu thay đổi "Thêm năm xuất bản cho sách"** (`docs/Yêu_cầu_thay_đổi.md`; câu hỏi và trả lời đầy đủ: `docs/Câu_hỏi_làm_rõ_năm_xuất_bản.md`)

- 2026-12-09 OQ-06 Q: Sắp theo năm chỉ tăng dần hay cả hai chiều? → A: Cả tăng dần và giảm dần; ở cả hai chiều sách không có năm xếp cuối. → FR-034.
- 2026-12-09 OQ-07 Q: Thứ tự mặc định của danh sách sách? → A: Theo mã sách tăng dần. → FR-001.
- 2026-12-09 OQ-08 Q: Sách cùng năm (hoặc cùng không có năm) xếp thế nào? → A: Theo mã sách tăng dần. → FR-034.
- 2026-12-09 OQ-09 Q: "Năm hiện tại" lấy theo đâu, có hợp lệ không? → A: Năm của ngày hôm nay của hệ thống (giờ Việt Nam, FR-032); năm hiện tại hợp lệ. → FR-033.
- 2026-12-09 OQ-10 Q: Khi sửa có xoá được năm đã nhập không? → A: Được. → FR-033.
- 2026-12-09 OQ-11 Q: "Nhập sai" gồm những gì? → A: Ngoài khoảng 1900 – năm hiện tại, chữ, số thập phân; báo một lỗi chung, có mã lỗi và chỉ rõ trường sai. → FR-033.
- 2026-12-09 OQ-12 Q: Sắp xếp có kết hợp tìm kiếm/lọc, sắp trên toàn bộ kết quả hay trang đang xem? → A: Kết hợp được, trên toàn bộ kết quả. Đề không yêu cầu phân trang → không thêm; phân trang đã có thì bỏ. → FR-001, FR-034, §7.
- 2026-12-09 OQ-13 Q: Có tìm kiếm/lọc theo năm không? → A: Không. → §7.
- 2026-12-09 OQ-14 Q: Năm có hiện ở chỗ khác (lập phiếu, danh sách phiếu) không? → A: Không, chỉ ở danh sách sách và form thêm/sửa sách. → FR-001, FR-033.
- 2026-12-09 OQ-15 Q: Sách có sẵn (kể cả dữ liệu mẫu) có phải điền năm không? → A: Không bắt buộc; dữ liệu mẫu có cả sách có năm và không có năm. → FR-033, FR-031.

### Câu hỏi còn mở (chờ người ra đề trả lời)

Hiện đang chạy theo giả định tạm thời. Khi có câu trả lời, MUST cập nhật tệp này trước rồi mới sửa code.

| Mã | Câu hỏi | Giả định tạm thời |
|----|---------|-------------------|
| OQ-01 | Ngày mượn có được trước ngày đăng ký của thành viên không? | Không kiểm tra |
| OQ-02 | Lập phiếu lùi ngày mà hạn trả đã qua (phiếu quá hạn ngay khi tạo) có được phép không? | Được phép |
| OQ-03 | Email của thành viên đã xoá có được dùng lại cho thành viên mới không? | Được (FR-013 chỉ xét thành viên chưa xoá) |
| OQ-04 | Mã thành viên có sửa được sau khi lưu không? (Đề chỉ nói mã sách không sửa được.) | Không sửa được (FR-014) |
| OQ-05 | Mã của sách hoặc thành viên đã xoá có được dùng lại không? | Không (FR-004, FR-012) |
