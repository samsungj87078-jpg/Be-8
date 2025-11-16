using System;
using PagedList;
using _24dh111896_Nike.Models;

namespace _24dh111896_Nike.Models.ViewModel
{
    public class CustomerSearchVM
    {
        // Thêm các thuộc tính bạn đã định nghĩa trong DB cho bảng Customer/User (Ví dụ: Username, Name, Email)
        public string SearchTerm { get; set; }
        public string SortOrder { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Danh sách khách hàng đã phân trang
        public IPagedList<Customer> Customers { get; set; }
    }
}