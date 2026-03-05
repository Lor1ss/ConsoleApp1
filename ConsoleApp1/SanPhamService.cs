using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class SanPhamService
    {
        private List<SanPham> sanPhams = new List<SanPham>();

        public SanPhamService()
        {
            sanPhams.Add(new SanPham
            {
                Ma = "SP001",
                Ten = "Laptop Dell XPS 13",
                NamBaoHanh = 24,
                Gia = 999.99f,
                SoLuong = 10,
                DanhMuc = "Laptop"
            });
        }

        public bool KiemTraMa(string ma)
        {
            return sanPhams.Any(sp => sp.Ma == ma);
        }

        // Sửa sản phẩm
        public bool SuaSanPham(SanPham sp)
        {
            var sanpham = sanPhams.FirstOrDefault(x => x.Ma == sp.Ma);

            if (sanpham == null)
                return false;

            sanpham.Ten = sp.Ten;
            sanpham.NamBaoHanh = sp.NamBaoHanh;
            sanpham.Gia = sp.Gia;
            sanpham.SoLuong = sp.SoLuong;
            sanpham.DanhMuc = sp.DanhMuc;

            return true;
        }
    }
}
