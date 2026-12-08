using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi05_SapXep
{
    class SinhVien
    {
        public string MaSV;
        public string HoTen;
        public double Diem1;
        public double Diem2;
        public double Diem3;

        public SinhVien(string maSV, string hoTen, double d1, double d2, double d3)
        {
            MaSV = maSV;
            HoTen = hoTen;
            Diem1 = d1;
            Diem2 = d2;
            Diem3 = d3;
        }

        public double TinhDiemTrungBinh()
        {
            return (Diem1 + Diem2 + Diem3) / 3.0;
        }

        public void HienThi()
        {
            Console.WriteLine(string.Format("{0,-10} | {1,-22} | {2,6:F1} | {3,6:F1} | {4,6:F1} | {5,8:F2}", MaSV, HoTen, Diem1, Diem2, Diem3, TinhDiemTrungBinh()));
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            SinhVien[] danhSachGoc = new SinhVien[]
            {
                new SinhVien("SV001", "Nguyen Van An", 7.5, 8.0, 7.0),
                new SinhVien("SV002", "Tran Thi Bich", 9.0, 8.5, 9.5),
                new SinhVien("SV003", "Le Hoang Cuong", 6.0, 6.5, 7.0),
                new SinhVien("SV004", "Pham Minh Dung", 8.0, 8.5, 8.0),
                new SinhVien("SV005", "Hoang Thu Ha", 5.5, 6.0, 6.5)
            };

            Console.WriteLine("=== DANH SÁCH SINH VIÊN BAN ĐẦU ===");
            InDanhSach(danhSachGoc);

            Console.WriteLine("\n=== BÀI TẬP 1: SẮP XẾP ĐIỂM TRUNG BÌNH TỪ CAO XUỐNG THẤP (SELECTION SORT) ===");
            Bai1(SaoChepDanhSach(danhSachGoc));

            Console.WriteLine("\n=== BÀI TẬP 2: SẮP XẾP THEO HỌ TÊN SINH VIÊN TỪ A -> Z (BUBBLE SORT + CompareTo) ===");
            Bai2(SaoChepDanhSach(danhSachGoc));
        }

        static void Bai1(SinhVien[] ds)
        {
            int n = ds.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int maxIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[j].TinhDiemTrungBinh() > ds[maxIdx].TinhDiemTrungBinh())
                    {
                        maxIdx = j;
                    }
                }
                // Hoán vị
                if (maxIdx != i)
                {
                    SinhVien temp = ds[i];
                    ds[i] = ds[maxIdx];
                    ds[maxIdx] = temp;
                }
            }
            InDanhSach(ds);
        }

        static void Bai2(SinhVien[] ds)
        {
            int n = ds.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (ds[j].HoTen.CompareTo(ds[j + 1].HoTen) > 0)
                    {
                        SinhVien temp = ds[j];
                        ds[j] = ds[j + 1];
                        ds[j + 1] = temp;
                    }
                }
            }
            InDanhSach(ds);
        }

        static void InDanhSach(SinhVien[] ds)
        {
            Console.WriteLine("--------------------------------------------------------------------------");
            Console.WriteLine(string.Format("{0,-10} | {1,-22} | {2,6} | {3,6} | {4,6} | {5,8}","Mã SV", "Họ tên", "Môn 1", "Môn 2", "Môn 3", "Điểm TB"));
            Console.WriteLine("--------------------------------------------------------------------------");
            for (int i = 0; i < ds.Length; i++)
            {
                ds[i].HienThi();
            }
            Console.WriteLine("--------------------------------------------------------------------------");
        }

        static SinhVien[] SaoChepDanhSach(SinhVien[] nguon)
        {
            SinhVien[] banSao = new SinhVien[nguon.Length];
            for (int i = 0; i < nguon.Length; i++)
            {
                banSao[i] = nguon[i];
            }
            return banSao;
        }
    }
}
