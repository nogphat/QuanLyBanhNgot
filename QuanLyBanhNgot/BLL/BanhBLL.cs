using System;
using System.Collections.Generic;
using System.Linq;
using DoAnNhom15.DTO;
using DoAnNhom15.DAL;

namespace DoAnNhom15.BLL
{
public class BanhBLL
    {
        private BanhDAL banhDAL;
        private List<BanhDTO> danhSachBanh;

        public List<BanhDTO> DanhSachBanh
        {
            get { return danhSachBanh; }
        }

        public BanhBLL()
        {
            banhDAL = new BanhDAL();
            danhSachBanh = new List<BanhDTO>();
        }

        public void DocDuLieu()
        {
            try
            {
                danhSachBanh = banhDAL.DocDanhSachBanh();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi đọc dữ liệu bánh: " + ex.Message);
            }
        }

        public void LuuDuLieu()
        {
            try
            {
                banhDAL.LuuDanhSachBanh(danhSachBanh);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lưu dữ liệu bánh: " + ex.Message);
            }
        }

        public bool ThemBanh(BanhDTO banh)
        {
            if (banh == null)
                return false;

            danhSachBanh.Add(banh);
            return true;
        }

        public BanhDTO TimKiemTheoTen(string ten)
        {
            if (string.IsNullOrWhiteSpace(ten))
                return null;

            return danhSachBanh.FirstOrDefault(b => 
                b.TenBanh.Equals(ten, StringComparison.OrdinalIgnoreCase));
        }

        public int CapNhatGiaBanhHandmade()
        {
            var handmadeBanhs = danhSachBanh.OfType<BanhHandmadeDTO>();
            int count = 0;

            foreach (var banh in handmadeBanhs)
            {
                banh.GiaBan = banh.GiaBan * 1.03;
                count++;
            }

            return count;
        }

        public List<BanhDTO> LayBanhGiaTren(double gia)
        {
            return danhSachBanh.Where(b => b.GiaBan > gia).ToList();
        }

        public List<BanhDTO> LayTatCaBanhHandmade()
        {
            return danhSachBanh.OfType<BanhHandmadeDTO>().Cast<BanhDTO>().ToList();
        }

        public List<BanhDTO> LayBanhSanXuatTren3Thang()
        {
            DateTime thoiDiem3ThangTruoc = DateTime.Now.AddMonths(-3);
            return danhSachBanh.Where(b => b.NgaySanXuat < thoiDiem3ThangTruoc).ToList();
        }
        public List<BanhDTO> LayBanhTheoLoai(string loai)
        {
            List<BanhDTO> ketQua = new List<BanhDTO>();

            if (loai.Equals("BanhKem", StringComparison.OrdinalIgnoreCase))
                ketQua.AddRange(danhSachBanh.OfType<BanhKemDTO>());
            else if (loai.Equals("BanhHandmade", StringComparison.OrdinalIgnoreCase))
                ketQua.AddRange(danhSachBanh.OfType<BanhHandmadeDTO>());
            else if (loai.Equals("BanhNgot", StringComparison.OrdinalIgnoreCase))
                ketQua.AddRange(danhSachBanh.OfType<BanhNgotDTO>());

            return ketQua;
        }
    }
}