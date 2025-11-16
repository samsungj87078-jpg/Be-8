using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24dh111896_Nike.Models.ViewModel
{
    public class PersonalMenuVM
    {
        // Trạng thái đăng nhập
        public bool IsLoggedIn { get; set; }

        // Tên người dùng đã đăng nhập
        public string Username { get; set; }

        // Số lượng mặt hàng trong giỏ hàng
        public int CartCount { get; set; }
    }
}