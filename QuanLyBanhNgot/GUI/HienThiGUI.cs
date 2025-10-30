using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DoAnNhom15.BLL;
using DoAnNhom15.DTO;
using DoAnNhom15.DAL;


namespace DoAnNhom15.GUI
{
 public static class HienThiHelper
    {
        // 
        public static void HienThiTieuDeBanh()
        {
            Console.WriteLine("------------------------------------------------------------------------------------------------");
            Console.WriteLine($"{"Tên Bánh",-40}{"Ngày SX",-15}{"HSD(Ngày)",-10}{"Đặc Trưng",-20}{"Giá Bán"}");
            Console.WriteLine("------------------------------------------------------------------------------------------------");
        }

        // 
        public static void HienThiBanh(BanhDTO banh)
        {
            if (banh == null) return;

            if (banh is BanhKemDTO banhKem)
            {
                Console.WriteLine($"{banhKem.TenBanh,-40}{banhKem.NgaySanXuat,-15:dd/MM/yyyy}{banhKem.HanSuDung,-10}{"Size " + banhKem.KichThuoc + " cm",-20}{banhKem.GiaBan,10:N0} VND");
                Console.WriteLine($"\t\tSố tiền giảm giá: {banhKem.TinhGiaKhuyenMai(1):N0} VND");
            }
            else if (banh is BanhHandmadeDTO banhHandmade)
            {
                Console.WriteLine($"{banhHandmade.TenBanh,-40}{banhHandmade.NgaySanXuat,-15:dd/MM/yyyy}{banhHandmade.HanSuDung,-10}{"Dòng " + banhHandmade.DongBanh,-20}{banhHandmade.GiaBan,10:N0} VND");
                Console.WriteLine($"\t\tSố tiền giảm giá: {banhHandmade.TinhGiaKhuyenMai(1):N0} VND");
                Console.WriteLine($"\t\tSố tiền trợ giá: {banhHandmade.TinhGiaTroGia():N0} VND");
            }
            else if (banh is BanhNgotDTO banhNgot)
            {
                Console.WriteLine($"{banhNgot.TenBanh,-40}{banhNgot.NgaySanXuat,-15:dd/MM/yyyy}{banhNgot.HanSuDung,-10}{banhNgot.CachBaoQuan,-20}{banhNgot.GiaBan,10:N0} VND");
                Console.WriteLine($"\t\tSố tiền giảm giá: {banhNgot.TinhGiaKhuyenMai(1):N0} VND");
                Console.WriteLine($"\t\tSố tiền trợ giá: {banhNgot.TinhGiaTroGia():N0} VND");
            }
        }

        // 
        public static void HienThiDanhSachBanh(List<BanhDTO> danhSach, string tieuDe = "")
        {
            if (!string.IsNullOrEmpty(tieuDe))
            {
                Console.WriteLine($"\n{tieuDe}");
            }

            if (danhSach == null || danhSach.Count == 0)
            {
                Console.WriteLine("\t\t\t(Không có sản phẩm nào)");
                return;
            }

            HienThiTieuDeBanh();
            foreach (var banh in danhSach)
            {
                HienThiBanh(banh);
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------");
        }

        // 
        public static void HienThiTieuDeKhachHang()
        {
            Console.WriteLine("-----------------------------------------------------------------");
            Console.WriteLine($"{"Mã KH",-10}{"Tên Khách Hàng",-30}{"SĐT",-15}");
            Console.WriteLine("-----------------------------------------------------------------");
        }

        // 
        public static void HienThiKhachHangCoBan(KhachHangDTO kh)
        {
            if (kh == null) return;
            Console.WriteLine($"{kh.MaKH,-10}{kh.TenKH,-30}{kh.SDT,-15}");
        }

        // 
        public static void HienThiKhachHangChiTiet(KhachHangDTO kh)
        {
            if (kh == null) return;

            HienThiKhachHangCoBan(kh);
            Console.WriteLine("\t\tDanh sách bánh đã mua:");
            
            if (kh.DanhSachBanhDaMua == null || kh.DanhSachBanhDaMua.Count == 0)
            {
                Console.WriteLine("\t\t\t(Khách hàng chưa mua sản phẩm nào)");
            }
            else
            {
                Console.WriteLine("\t\t------------------------------------------------------------------------------------------------");
                Console.WriteLine($"\t\t{"Tên Bánh",-40}{"Ngày SX",-15}{"HSD(Ngày)",-10}{"Đặc Trưng",-20}{"Giá Bán"}");
                Console.WriteLine("\t\t------------------------------------------------------------------------------------------------");
                foreach (var banh in kh.DanhSachBanhDaMua)
                {
                    Console.Write("\t\t");
                    HienThiBanh(banh);
                }
                Console.WriteLine("\t\t------------------------------------------------------------------------------------------------");
            }
        }

        // 
        public static void HienThiDanhSachKhachHang(List<KhachHangDTO> danhSach)
        {
            if (danhSach == null || danhSach.Count == 0)
            {
                Console.WriteLine("Không có khách hàng nào.");
                return;
            }

            HienThiTieuDeKhachHang();
            foreach (var kh in danhSach)
            {
                HienThiKhachHangCoBan(kh);
            }
            Console.WriteLine("-----------------------------------------------------------------");
        }
    }
}