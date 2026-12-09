namespace Library.Api.Domain;

// Thứ tự danh sách sách (FR-034); API nhận "year_asc" | "year_desc", bỏ trống = theo mã.
public enum BookSort
{
    Code,
    YearAsc,
    YearDesc,
}
