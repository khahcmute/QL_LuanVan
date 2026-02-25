using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLuanVan
{
    public class Nguoi
    {
        private string ten;
        private string cccd;
        private DateTime ngaysinh;
        private string gioitinh;
        private string quequan;
        private string sodienthoai;
        private string diachi;
        private string email;
        public Nguoi(string ten, string cccd, DateTime ngaysinh, string gioitinh, string quequan, string sodienthoai, string diachi, string email)
        {
            this.ten = ten;
            this.cccd = cccd;
            this.ngaysinh = ngaysinh;
            this.gioitinh = gioitinh;
            this.quequan = quequan;
            this.sodienthoai = sodienthoai;
            this.diachi = diachi;
            this.email = email;
        }

        public string Ten
        {
            get { return ten; }
        }
        public string CCCD
        {
            get { return cccd; }
        }
        public DateTime NgaySinh
        {
            get { return ngaysinh; }
        }
        public string GioiTinh
        {
            get { return gioitinh; }
        }
        public string QueQuan
        {
            get { return quequan; }
        }
        public string SoDienThoai
        {
            get { return sodienthoai; }
        }
        public string Diachi
        {
            get { return diachi; }
        }
        public string Email
        {
            get { return email; }
        }
    }

}