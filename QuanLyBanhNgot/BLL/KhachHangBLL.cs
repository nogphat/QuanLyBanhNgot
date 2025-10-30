using System;
using System.Collections.Generic;
using System.Linq;
using DoAnNhom15.DTO;
using DoAnNhom15.DAL;

namespace DoAnNhom15.BLL
{
public class KhachHangBLL
    {
        private KhachHangDAL khachHangDAL;
        private List<KhachHangDTO> danhSachKhachHang;
        private BanhBLL banhBLL;

        public List<KhachHangDTO> DanhSachKhachHang
        {
            get { return danhSachKhachHang; }
        }

        public KhachHangBLL(BanhBLL banhBLL)
        {
            khachHangDAL = new KhachHangDAL();
            danhSachKhachHang = new List<KhachHangDTO>();
            this.banhBLL = banhBLL;
        }

        
        public void DocDuLieu()
        {
            try
            {
                danhSachKhachHang = khachHangDAL.DocDanhSachKhachHang(banhBLL.DanhSachBanh);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi đọc dữ liệu khách hàng: " + ex.Message);
            }
        }

        
        public void LuuDuLieu()
        {
            try
            {
                khachHangDAL.LuuDanhSachKhachHang(danhSachKhachHang);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lưu dữ liệu khách hàng: " + ex.Message);
            }
        }

        
        public bool ThemKhachHang(KhachHangDTO khachHang)
        {
            if (khachHang == null)
                return false;

            // Kiểm tra trùng mã khách hàng
            if (danhSachKhachHang.Any(kh => kh.MaKH.Equals(khachHang.MaKH, StringComparison.OrdinalIgnoreCase)))
                return false;

            danhSachKhachHang.Add(khachHang);
            return true;
        }   
       public bool KiemTraMaTonTai(string maKH)
        {
            return danhSachKhachHang.Any(kh => 
                kh.MaKH.Equals(maKH, StringComparison.OrdinalIgnoreCase));
        }

        
        public bool KiemTraSDTTonTai(string sdt)
        {
            return danhSachKhachHang.Any(kh => 
                kh.SDT.Equals(sdt, StringComparison.OrdinalIgnoreCase));
        }

        
        public KhachHangDTO TimKhachHangTheoTen(string ten)
        {
            if (string.IsNullOrWhiteSpace(ten))
                return null;

            return danhSachKhachHang.FirstOrDefault(kh => 
                kh.TenKH.Equals(ten, StringComparison.OrdinalIgnoreCase));
        }

        
        public List<KhachHangDTO> LayKhachHangMuaNhieuHon(int soLuong)
        {
            return danhSachKhachHang.Where(kh => kh.DanhSachBanhDaMua.Count > soLuong).ToList();
        }

        
        public bool ThemBanhVaoGioHang(KhachHangDTO khachHang, BanhDTO banh)
        {
            if (khachHang == null || banh == null)
                return false;

            khachHang.DanhSachBanhDaMua.Add(banh);
            return true;
        }
    }
}