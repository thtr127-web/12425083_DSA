using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi06_TimKiem
{
    class NguoiDung
    {
        public string Ten;
        public string SoDienThoai;

        public NguoiDung(string ten, string sdt)
        {
            Ten = ten;
            SoDienThoai = sdt;
        }
    }

    class SinhVien
    {
        public string MaSV;
        public string Ten;
        public string NgaySinh;
        public string QueQuan;
        public string Lop;
        public double DiemTB;

        public SinhVien(string maSV, string ten, double diemTB, string ngaySinh = "01/01/2005", string queQuan = "Hà Nội", string lop = "CNTT1")
        {
            MaSV = maSV;
            Ten = ten;
            DiemTB = diemTB;
            NgaySinh = ngaySinh;
            QueQuan = queQuan;
            Lop = lop;
        }
    }

    class NodeSV
    {
        public SinhVien Data;
        public NodeSV Left;
        public NodeSV Right;

        public NodeSV(SinhVien sv)
        {
            Data = sv;
            Left = null;
            Right = null;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("MỤC 8.9.2. BÀI TẬP ÁP DỤNG (TRANG 323 - 324)\n");
            Console.WriteLine("=== BÀI TẬP 1: QUẢN LÝ DANH BẠ (TÌM TUẦN TỰ & NHỊ PHÂN) ===");
            Bai1_892();

            Console.WriteLine("\n=== BÀI TẬP 2: QUẢN LÝ SINH VIÊN BẰNG CÂY BST ===");
            Bai2_892();

            Console.WriteLine("MỤC 5.3. BÀI TẬP TỰ THỰC HÀNH (TRANG 391 - 392)\n");
            Console.WriteLine("=== BÀI 3: SẮP XẾP DÃY SỐ NGUYÊN ===");
            Bai3_53();

            Console.WriteLine("\n=== BÀI 4: QUẢN LÝ SINH VIÊN (SẮP XẾP ĐA TIÊU CHÍ) ===");
            Bai4_53();

            Console.WriteLine("\n=== BÀI 5: TÌM KIẾM TRONG DÃY SỐ (LINEAR & BINARY SEARCH) ===");
            Bai5_53();

            Console.WriteLine("\n=== BÀI 6: QUẢN LÝ SINH VIÊN (LỌC ĐIỂM & CÂY NHỊ PHÂN) ===");
            Bai6_53();

            Console.ReadKey();
        }

        static void Bai1_892()
        {
            List<NguoiDung> danhBa = new List<NguoiDung>();
            danhBa.Add(new NguoiDung("Tran Thi Bich", "0912345678"));
            danhBa.Add(new NguoiDung("Nguyen Van An", "0987654321"));
            danhBa.Add(new NguoiDung("Pham Minh Dung", "0905112233"));
            danhBa.Add(new NguoiDung("Le Hoang Cuong", "0933445566"));

            Console.WriteLine("1. Danh sách danh bạ ban đầu:");
            InDanhBa(danhBa);
            string sdtCanTim = "0905112233";
            int vtTuanTu = TimKiemTuanTuDanhBa(danhBa, sdtCanTim);
            Console.WriteLine("2. Tìm kiếm tuần tự SĐT '" + sdtCanTim + "': " + (vtTuanTu != -1 ? "Tìm thấy -> " + danhBa[vtTuanTu].Ten : "Không tìm thấy"));

            SapXepDanhBaTheoTen(danhBa);
            Console.WriteLine("3. Danh bạ sau khi sắp xếp theo tên (A -> Z):");
            InDanhBa(danhBa);

            string tenCanTim = "Nguyen Van An";
            int vtNhiPhan = TimKiemNhiPhanDanhBa(danhBa, tenCanTim);
            Console.WriteLine("4. Tìm kiếm nhị phân tên '" + tenCanTim + "': " +(vtNhiPhan != -1 ? "Tìm thấy tại vị trí " + vtNhiPhan + " -> SĐT: " + danhBa[vtNhiPhan].SoDienThoai : "Không tìm thấy"));

            danhBa.Add(new NguoiDung("Hoang Thu Ha", "0977889900"));
            SapXepDanhBaTheoTen(danhBa);
            XoaNguoiDung(danhBa, "Tran Thi Bich");
            Console.WriteLine("5. Danh bạ sau khi thêm 'Hoang Thu Ha' và xóa 'Tran Thi Bich':");
            InDanhBa(danhBa);
        }

        static void InDanhBa(List<NguoiDung> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine("- " + list[i].Ten.PadRight(20) + " | SĐT: " + list[i].SoDienThoai);
            }
        }

        static int TimKiemTuanTuDanhBa(List<NguoiDung> list, string tuKhoa)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].SoDienThoai == tuKhoa || list[i].Ten.Equals(tuKhoa, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        static void SapXepDanhBaTheoTen(List<NguoiDung> list)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = i + 1; j < list.Count; j++)
                {
                    if (list[i].Ten.CompareTo(list[j].Ten) > 0)
                    {
                        NguoiDung temp = list[i];
                        list[i] = list[j];
                        list[j] = temp;
                    }
                }
            }
        }

        static int TimKiemNhiPhanDanhBa(List<NguoiDung> list, string tenCanTim)
        {
            int left = 0;
            int right = list.Count - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                int cmp = list[mid].Ten.CompareTo(tenCanTim);
                if (cmp == 0)
                {
                    return mid;
                }
                if (cmp < 0)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return -1;
        }

        static void XoaNguoiDung(List<NguoiDung> list, string ten)
        {
            int idx = TimKiemTuanTuDanhBa(list, ten);
            if (idx != -1)
            {
                list.RemoveAt(idx);
            }
        }

        static void Bai2_892()
        {
            NodeSV root = null;
            root = ThemSinhVienBST(root, new SinhVien("SV03", "Le Hoang Cuong", 7.2));
            root = ThemSinhVienBST(root, new SinhVien("SV01", "Nguyen Van An", 8.5));
            root = ThemSinhVienBST(root, new SinhVien("SV05", "Hoang Thu Ha", 6.8));
            root = ThemSinhVienBST(root, new SinhVien("SV02", "Tran Thi Bich", 9.1));
            root = ThemSinhVienBST(root, new SinhVien("SV04", "Pham Minh Dung", 7.9));

            Console.WriteLine("1. Danh sách sinh viên duyệt theo MaSV tăng dần (LNR):");
            DuyetLNR_SV(root);

            // 2. Tìm kiếm sinh viên theo MaSV
            string maTim = "SV02";
            NodeSV kqTim = TimSinhVienBST(root, maTim);
            Console.WriteLine("2. Tìm kiếm sinh viên mã '" + maTim + "': " +(kqTim != null ? "Tìm thấy -> " + kqTim.Data.Ten + " (ĐTB: " + kqTim.Data.DiemTB + ")" : "Không tìm thấy"));

            // 3. Xóa sinh viên khỏi cây BST và vẫn duy trì tính chất BST
            string maXoa = "SV03";
            Console.WriteLine("3. Xóa sinh viên có mã '" + maXoa + "' khỏi cây BST:");
            root = XoaSinhVienBST(root, maXoa);
            DuyetLNR_SV(root);
        }

        static NodeSV ThemSinhVienBST(NodeSV root, SinhVien sv)
        {
            if (root == null)
            {
                return new NodeSV(sv);
            }
            int cmp = sv.MaSV.CompareTo(root.Data.MaSV);
            if (cmp < 0)
            {
                root.Left = ThemSinhVienBST(root.Left, sv);
            }
            else if (cmp > 0)
            {
                root.Right = ThemSinhVienBST(root.Right, sv);
            }
            return root;
        }

        static NodeSV TimSinhVienBST(NodeSV root, string maSV)
        {
            if (root == null || root.Data.MaSV == maSV)
            {
                return root;
            }
            if (maSV.CompareTo(root.Data.MaSV) < 0)
            {
                return TimSinhVienBST(root.Left, maSV);
            }
            return TimSinhVienBST(root.Right, maSV);
        }

        static NodeSV TimNodeNhoNhat(NodeSV root)
        {
            NodeSV current = root;
            while (current != null && current.Left != null)
            {
                current = current.Left;
            }
            return current;
        }

        static NodeSV XoaSinhVienBST(NodeSV root, string maSV)
        {
            if (root == null)
            {
                return root;
            }
            int cmp = maSV.CompareTo(root.Data.MaSV);
            if (cmp < 0)
            {
                root.Left = XoaSinhVienBST(root.Left, maSV);
            }

            else if (cmp > 0)
            {
                root.Right = XoaSinhVienBST(root.Right, maSV);
            }
            else
            {
                // Trường hợp nút có 0 hoặc 1 con
                if (root.Left == null)
                {
                    return root.Right;
                }
                else if (root.Right == null)
                {
                    return root.Left;
                }
                // Trường hợp nút có đủ 2 con: lấy phần tử nhỏ nhất bên nhánh phải thế chỗ
                NodeSV temp = TimNodeNhoNhat(root.Right);
                root.Data = temp.Data;
                root.Right = XoaSinhVienBST(root.Right, temp.Data.MaSV);
            }
            return root;
        }

        static void DuyetLNR_SV(NodeSV root)
        {
            if (root != null)
            {
                DuyetLNR_SV(root.Left);
                Console.WriteLine("   - " + root.Data.MaSV + " | " + root.Data.Ten.PadRight(18) + " | ĐTB: " + root.Data.DiemTB);
                DuyetLNR_SV(root.Right);
            }
        }

        static void Bai3_53()
        {
            int[] arr = { 42, 15, 8, 99, 23, 4, 16 };
            Console.WriteLine("Mảng ban đầu:     " + string.Join(" ", arr));
            // Sắp xếp tăng dần bằng Selection Sort
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[minIdx])
                    {
                        minIdx = j;
                    }
                }
                int temp = arr[i];
                arr[i] = arr[minIdx];
                arr[minIdx] = temp;
            }
            Console.WriteLine("Mảng sau sắp xếp: " + string.Join(" ", arr));
        }

        static void Bai4_53()
        {
            SinhVien[] ds = new SinhVien[]{
                        new SinhVien("SV03", "Le Hoang Cuong", 7.2, "12/05/2005", "Hải Phòng", "CNTT1"),
                        new SinhVien("SV01", "Nguyen Van An", 8.5, "20/08/2005", "Hà Nội", "CNTT2"),
                        new SinhVien("SV04", "Pham Minh Dung", 6.5, "03/11/2005", "Nam Định", "CNTT1"),
                        new SinhVien("SV02", "Tran Thi Bich", 9.1, "15/02/2005", "Hưng Yên", "CNTT2")};
            Console.WriteLine("1. Danh sách ban đầu:");
            InBangSinhVienDayDu(ds);

            // Sắp xếp theo Tên 
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].Ten.CompareTo(ds[j].Ten) > 0)
                    {
                        SinhVien tmp = ds[i]; ds[i] = ds[j]; ds[j] = tmp;
                    }
                }
            }
            Console.WriteLine("2. Sắp xếp theo Tên (Alphabet):");
            InBangSinhVienDayDu(ds);

            // Sắp xếp theo MaSV (Tăng dần)
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].MaSV.CompareTo(ds[j].MaSV) > 0)
                    {
                        SinhVien tmp = ds[i]; ds[i] = ds[j]; ds[j] = tmp;
                    }
                }
            }
            Console.WriteLine("3. Sắp xếp theo MaSV (Tăng dần):");
            InBangSinhVienDayDu(ds);

            // Sắp xếp theo DiemTB (Giảm dần)
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].DiemTB < ds[j].DiemTB)
                    {
                        SinhVien tmp = ds[i]; ds[i] = ds[j]; ds[j] = tmp;
                    }
                }
            }
            Console.WriteLine("4. Sắp xếp theo DiemTB (Giảm dần):");
            InBangSinhVienDayDu(ds);
        }

        static void InBangSinhVienDayDu(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine("   - " + ds[i].MaSV + " | " + ds[i].Ten.PadRight(18) +
                " | NS: " + ds[i].NgaySinh + " | Quê: " + ds[i].QueQuan.PadRight(10) +
                " | Lớp: " + ds[i].Lop + " | ĐTB: " + ds[i].DiemTB);
            }
        }

        static void Bai5_53()
        {
            int[] arr = { 5, 12, 19, 24, 33, 47, 58, 64, 79 };
            int x1 = 47;
            int x2 = 50;
            Console.WriteLine("Dãy số đã sắp xếp: " + string.Join(" ", arr));

            int posLinear = LinearSearch(arr, x1);
            Console.WriteLine("Linear Search tìm X = " + x1 + ": " +(posLinear != -1 ? "Tìm thấy tại chỉ số (index) = " + posLinear : "Không tồn tại"));
       
            int posBinary1 = BinarySearch(arr, x1);
            Console.WriteLine("Binary Search tìm X = " + x1 + ": " +(posBinary1 != -1 ? "Tìm thấy tại chỉ số (index) = " + posBinary1 : "Không tồn tại"));
            int posBinary2 = BinarySearch(arr, x2);
            Console.WriteLine("Binary Search tìm X = " + x2 + ": " +(posBinary2 != -1 ? "Tìm thấy tại chỉ số (index) = " + posBinary2 : "Không tồn tại"));
        }

        static int LinearSearch(int[] arr, int x)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x)
                {
                    return i;
                }
            }
            return -1;
        }

        static int BinarySearch(int[] arr, int x)
        {
            int left = 0;
            int right = arr.Length - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (arr[mid] == x)
                {
                    return mid;
                }
                if (arr[mid] < x)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return -1;
        }

        static void Bai6_53()
        {
            SinhVien[] danhSach = new SinhVien[]{
                        new SinhVien("SV03", "Le Hoang Cuong", 7.5),
                        new SinhVien("SV01", "Nguyen Van An", 8.8),
                        new SinhVien("SV05", "Hoang Thu Ha", 6.2),
                        new SinhVien("SV02", "Tran Thi Bich", 9.0),
                        new SinhVien("SV04", "Pham Minh Dung", 5.9)
            };

            // 1. In danh sách sinh viên có ĐiểmTB > 7
            Console.WriteLine("1. Danh sách sinh viên có ĐiểmTB > 7:");
            for (int i = 0; i < danhSach.Length; i++)
            {
                if (danhSach[i].DiemTB > 7.0)
                {
                    Console.WriteLine("   - " + danhSach[i].MaSV + " | " + danhSach[i].Ten.PadRight(18) + " | ĐTB: " + danhSach[i].DiemTB);
                }
            }

            // 2. Xây dựng cây BST từ danh sách theo MaSV
            NodeSV caySV = null;
            for (int i = 0; i < danhSach.Length; i++)
            {
                caySV = ThemSinhVienBST(caySV, danhSach[i]);
            }
            Console.WriteLine("2. Duyệt cây BST theo MaSV tăng dần:");
            DuyetLNR_SV(caySV);

            // 3. Tìm kiếm nhanh sinh viên theo MaSV trong cây
            string maCanTim = "SV04";
            NodeSV timThay = TimSinhVienBST(caySV, maCanTim);
            Console.WriteLine("3. Tìm kiếm sinh viên mã '" + maCanTim + "' trong cây BST: " +
            (timThay != null ? "Tìm thấy -> " + timThay.Data.Ten + " (ĐTB: " + timThay.Data.DiemTB + ")" : "Không tìm thấy"));
        }
    }
}

