using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLuanVan
{
    public class GiangVien : Nguoi
    {
        private string magiangvien;
        private string nganh;
        public GiangVien(string ten, string cccd, DateTime ngaysinh, string gioitinh, string quequan, string sodienthoai, string diachi, string email, string magiangvien, string nganh) :
            base(ten, cccd, ngaysinh, gioitinh, quequan, sodienthoai, diachi, email)
        {
            this.magiangvien = magiangvien;
            this.nganh = nganh;
        }
        public string MSGV
        {
            get { return magiangvien; }
        }
        public string Nganh
        {
            get { return nganh; }
        }
    }
}