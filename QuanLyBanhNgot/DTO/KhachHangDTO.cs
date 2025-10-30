using System;
using System.Collections.Generic;

namespace DoAnNhom15.DTO
{
public class KhachHangDTO
    {
        private string maKH;
        private string tenKH;
        private string sDT;
        private List<BanhDTO> danhSachBanhDaMua;

        public string MaKH
        {
            get { return maKH; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    maKH = value.Trim().ToUpper();
                else
                    maKH = "KH001";
            }
        }

        public string TenKH
        {
            get { return tenKH; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    tenKH = value.Trim();
                else
                    tenKH = "Khách vãng lai";
            }
        }

        public string SDT
        {
            get { return sDT; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length == 10 && value.StartsWith("0"))
                    sDT = value;
                else
                    sDT = "0000000000";
            }
        }

        public List<BanhDTO> DanhSachBanhDaMua
        {
            get { return danhSachBanhDaMua; }
            set { danhSachBanhDaMua = value; }
        }

        public KhachHangDTO()
        {
            danhSachBanhDaMua = new List<BanhDTO>();
        }

        public KhachHangDTO(string maKH, string tenKH, string sDT, List<BanhDTO> danhSachBanh)
        {
            MaKH = maKH;
            TenKH = tenKH;
            SDT = sDT;
            this.danhSachBanhDaMua = danhSachBanh ?? new List<BanhDTO>();
        }
    }
}