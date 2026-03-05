using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1;

namespace TestProject1
{
    public class Test
    {
        private SanPhamService service;

        [SetUp]
        public void Setup()
        {
            service = new SanPhamService();
        }

        [Test]
        public void Test_KiemTraMa_TonTai()
        {
            var result = service.KiemTraMa("SP001");

            Assert.IsTrue(result);
        }

        [Test]
        public void Test_KiemTraMa_KhongTonTai()
        {
            var result = service.KiemTraMa("SP999");

            Assert.IsFalse(result);
        }

        [Test]
        public void Test_SuaSanPham_ThanhCong()
        {
            SanPham sp = new SanPham
            {
                Ma = "SP001",
                Ten = "Laptop HP",
                NamBaoHanh = 12,
                Gia = 800,
                SoLuong = 5,
                DanhMuc = "Laptop"
            };

            var result = service.SuaSanPham(sp);

            Assert.IsTrue(result);
        }

        [Test]
        public void Test_SuaSanPham_MaKhongTonTai()
        {
            SanPham sp = new SanPham
            {
                Ma = "SP999"
            };

            var result = service.SuaSanPham(sp);

            Assert.IsFalse(result);
        }

        [Test]
        public void Test_SuaSanPham_GiaMoi()
        {
            SanPham sp = new SanPham
            {
                Ma = "SP001",
                Ten = "Laptop Asus",
                NamBaoHanh = 12,
                Gia = 700,
                SoLuong = 20,
                DanhMuc = "Laptop"
            };

            var result = service.SuaSanPham(sp);

            Assert.IsTrue(result);
        }
    }
}
