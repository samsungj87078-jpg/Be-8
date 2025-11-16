using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
// Thêm thư viện PagedList
using PagedList;
// Thêm thư viện Model của bạn
using _24dh111896_Nike.Models;

namespace _24dh111896_Nike.Models.ViewModel
{
    public class ProductSearchVM
    {
        // Tiêu chí tìm kiếm theo từ khóa
        public string SearchTerm { get; set; }

        // Tiêu chí tìm kiếm theo khoảng giá (Sử dụng decimal? để cho phép giá trị null)
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // Tiêu chí sắp xếp (ví dụ: "name_asc", "price_desc")
        public string SortOrder { get; set; }

        // Số trang hiện tại (mặc định là 1)
        public int PageNumber { get; set; } = 1;

        // Kích thước trang (mặc định 10 sản phẩm/trang)
        public int PageSize { get; set; } = 2; // Ví dụ

        // Danh sách sản phẩm thỏa điều kiện tìm kiếm (Đã đổi sang IPagedList để hỗ trợ phân trang)
        public IPagedList<Product> Products { get; set; }
    }
}