using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLuanVan
{
    public class SinhVien : Nguoi
    {
        private string masinhvien;
        private string nganh;
        public SinhVien(string ten, string cccd, DateTime ngaysinh, string gioitinh, string quequan, string sodienthoai, string diachi, string email, string masinhvien, string nganh) :
            base(ten, cccd, ngaysinh, gioitinh, quequan, sodienthoai, diachi, email)
        {
            this.masinhvien = masinhvien;
            this.nganh = nganh;
        }
        public string MSSV
        {
            get { return masinhvien; }
        }
        public string Nganh
        {
            get { return nganh; }
        }
    }

}