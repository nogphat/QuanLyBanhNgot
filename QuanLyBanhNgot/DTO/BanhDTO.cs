using System;
using System.Collections.Generic;

namespace DoAnNhom15.DTO
{
public abstract class BanhDTO
    {
        protected string tenBanh;
        protected DateTime ngaySanXuat;
        protected int hanSuDung;
        protected double giaBan;

        public string TenBanh
        {
            get { return tenBanh; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    tenBanh = "Chưa đặt tên";
                else
                    tenBanh = value.Trim();
            }
        }

        public DateTime NgaySanXuat
        {
            get { return ngaySanXuat; }
            set
            {
                if (value > DateTime.Now)
                    ngaySanXuat = DateTime.Now;
                else
                    ngaySanXuat = value;
            }
        }

        public int HanSuDung 
        {
            get { return hanSuDung; }
            set
            {
                if (value <= 0 || value > 365)
                    hanSuDung = 7;
                else
                    hanSuDung = value;
            }
        }

        public double GiaBan 
        {
            get { return giaBan; }
            set
            {
                if (value < 0)
                    giaBan = 0;
                else
                    giaBan = value;
            }
        }

        public BanhDTO()
        {
            TenBanh = string.Empty;
            NgaySanXuat = DateTime.Now;
            HanSuDung = 1;
            GiaBan = 100000;
        }

        public BanhDTO(string tenBanh, DateTime ngaySanXuat, int hanSuDung, double giaBan)
        {
            TenBanh = tenBanh;
            NgaySanXuat = ngaySanXuat;
            HanSuDung = hanSuDung;
            GiaBan = giaBan;
        }

        
        public int TinhSoNgayConLai()
        {
            DateTime ngayHetHan = NgaySanXuat.AddDays(HanSuDung);
            return (ngayHetHan - DateTime.Now).Days;
        }

        // Phương thức trừu tượng 
        public abstract double TinhGiaKhuyenMai(int soLuong);
    }
}