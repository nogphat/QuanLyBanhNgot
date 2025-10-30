using System.Collections.Generic;
using System.Linq;
using System.Xml;
using DoAnNhom15.DTO;
using System.IO; //
namespace DoAnNhom15.DAL
{
public class KhachHangDAL
    {
        
        private readonly string duongDanFile =
            Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\QuanLyBanhNgot.xml"));

        private BanhDAL banhDAL;

        public KhachHangDAL()
        {
            banhDAL = new BanhDAL();
        }

        // Đọc danh sách khách hàng từ XML
        public List<KhachHangDTO> DocDanhSachKhachHang(List<BanhDTO> danhSachBanh)
        {
            List<KhachHangDTO> danhSach = new List<KhachHangDTO>();

            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(duongDanFile);
                XmlNodeList nodeList = doc.SelectNodes("/CuaHangBanh/DanhSachKhachHang/KhachHang");

                foreach (XmlNode node in nodeList)
                {
                    string ma = node["MaKhachHang"].InnerText;
                    string ten = node["TenKhachHang"].InnerText;
                    string sdt = node["SoDienThoai"].InnerText;

                    List<BanhDTO> banhDaMua = new List<BanhDTO>();
                    XmlNodeList listTenBanh = node.SelectNodes("DanhSachBanhDaMua/TenBanh");

                    foreach (XmlNode tenBanhNode in listTenBanh)
                    {
                        string tenBanh = tenBanhNode.InnerText;
                        // Tìm bánh trong danh sách theo tên
                        BanhDTO banh = danhSachBanh.FirstOrDefault(b => 
                            b.TenBanh.Equals(tenBanh, StringComparison.OrdinalIgnoreCase));
                        
                        if (banh != null)
                            banhDaMua.Add(banh);
                    }

                    KhachHangDTO kh = new KhachHangDTO(ma, ten, sdt, banhDaMua);
                    danhSach.Add(kh);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi đọc danh sách khách hàng: " + ex.Message);
            }

            return danhSach;
        }

        // Lưu danh sách khách hàng vào XML
        public void LuuDanhSachKhachHang(List<KhachHangDTO> danhSach)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(duongDanFile);
                XmlNode rootNode = doc.SelectSingleNode("/CuaHangBanh/DanhSachKhachHang");
                rootNode.RemoveAll();

                foreach (KhachHangDTO kh in danhSach)
                {
                    XmlElement khNode = doc.CreateElement("KhachHang");

                    XmlElement maNode = doc.CreateElement("MaKhachHang");
                    maNode.InnerText = kh.MaKH;
                    khNode.AppendChild(maNode);

                    XmlElement tenNode = doc.CreateElement("TenKhachHang");
                    tenNode.InnerText = kh.TenKH;
                    khNode.AppendChild(tenNode);

                    XmlElement sdtNode = doc.CreateElement("SoDienThoai");
                    sdtNode.InnerText = kh.SDT;
                    khNode.AppendChild(sdtNode);

                    XmlElement dsBanhNode = doc.CreateElement("DanhSachBanhDaMua");
                    foreach (BanhDTO banh in kh.DanhSachBanhDaMua)
                    {
                        XmlElement tenBanhNode = doc.CreateElement("TenBanh");
                        tenBanhNode.InnerText = banh.TenBanh;
                        dsBanhNode.AppendChild(tenBanhNode);
                    }
                    khNode.AppendChild(dsBanhNode);

                    rootNode.AppendChild(khNode);
                }

                doc.Save(duongDanFile);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lưu danh sách khách hàng: " + ex.Message);
            }
        }
    }
}