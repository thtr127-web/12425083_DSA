using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi03_Stack_Queue
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int luaChon;
            do
            {
                Console.WriteLine("BUỔI 03: BÀI TẬP THỰC HÀNH STACK & QUEUE");
                Console.WriteLine("--- PHẦN 5.5.2. BÀI TẬP ÁP DỤNG (Trang 215 - 217) ---");
                Console.WriteLine(" 1. Bài 1: Kiểm tra tính đúng đắn của biểu thức toán học");
                Console.WriteLine(" 2. Bài 2: Mô phỏng lịch sử trình duyệt web (2 Stack)");
                Console.WriteLine(" 3. Bài 3: Mô phỏng Function Call Stack");
                Console.WriteLine(" 4. Bài 4: Mô phỏng hệ thống in ấn (Queue)");
                Console.WriteLine(" 5. Bài 5: Mô phỏng đường truyền dữ liệu (Queue)");
                Console.WriteLine(" 6. Bài 6: Mô phỏng hàng đợi tại Ngân hàng / CSKH (Queue)");
                Console.WriteLine("--- PHẦN 3.3. BÀI TẬP TỰ THỰC HÀNH (Trang 367 - 376) ---");
                Console.WriteLine(" 7. Bài 4: Mô phỏng Lịch sử trình duyệt web");
                Console.WriteLine(" 8. Bài 5: Kiểm tra chuỗi ngoặc () đúng");
                Console.WriteLine(" 9. Bài 6: Mô phỏng hệ thống in");
                Console.WriteLine(" 10. Bài 7: Mô phỏng đường truyền dữ liệu");
                Console.WriteLine(" 11. Bài 8: Mô phỏng Dịch vụ Khách hàng");
                Console.WriteLine(" 12. Bài 9: Tính giá trị của biểu thức hậu tố");
                Console.WriteLine(" 13. Bài 10: Kiểm tra tính hợp lệ của biểu thức trung tố");
                Console.WriteLine(" 14. Bài 11: Tính giá trị biểu thức trung tố");
                Console.WriteLine(" 99. Chạy tất cả các bài ");
                Console.WriteLine(" 0. Thoát chương trình");
                Console.Write("=> Nhập lựa chọn của bạn: ");

                if (!int.TryParse(Console.ReadLine(), out luaChon))
                {
                    luaChon = -1;
                }

                switch (luaChon)
                {
                    case 1: Phan5_Bai1(); break;
                    case 2: Phan5_Bai2(); break;
                    case 3: Phan5_Bai3(); break;
                    case 4: Phan5_Bai4(); break;
                    case 5: Phan5_Bai5(); break;
                    case 6: Phan5_Bai6(); break;
                    case 7: Phan3_Bai4(); break;
                    case 8: Phan3_Bai5(); break;
                    case 9: Phan3_Bai6(); break;
                    case 10: Phan3_Bai7(); break;
                    case 11: Phan3_Bai8(); break;
                    case 12: Phan3_Bai9(); break;
                    case 13: Phan3_Bai10(); break;
                    case 14: Phan3_Bai11(); break;
                    case 99:
                        Console.WriteLine("--- PHẦN 5.5.2. BÀI TẬP ÁP DỤNG (Trang 215 - 217) ---");
                        Phan5_Bai1();
                        Phan5_Bai2();
                        Phan5_Bai3();
                        Phan5_Bai4();
                        Phan5_Bai5();
                        Phan5_Bai6();
                        Console.WriteLine("--- PHẦN 3.3. BÀI TẬP TỰ THỰC HÀNH (Trang 367 - 376) ---");
                        Phan3_Bai4();
                        Phan3_Bai5();
                        Phan3_Bai6();
                        Phan3_Bai7();
                        Phan3_Bai8();
                        Phan3_Bai9();
                        Phan3_Bai10();
                        Phan3_Bai11();
                        
                        break;
                    case 0:
                        Console.WriteLine("Đã thoát chương trình!");
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng nhập lại!");
                        break;
                }
            } while (luaChon != 0);
        }

        static void Phan5_Bai1()
        {
            Console.WriteLine("\n=== PHẦN 5.5.2 - BÀI 1: KIỂM TRA DẤU NGOẶC BIỂU THỨC ===");
            string[] danhSachBieuThuc = {
        "{[a + b] * (c - d)}",
        "((a + b) * [c - d)",
        "([)]"};

            foreach (string bt in danhSachBieuThuc)
            {
                bool hopLe = KiemTraNgoac(bt);
                Console.WriteLine($"Biểu thức: {bt} -> {(hopLe ? "Hợp lệ" : "Không hợp lệ")}");
            }
        }

        static bool KiemTraNgoac(string bieuThuc)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in bieuThuc)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0) return false;
                    char mo = stack.Pop();
                    if ((c == ')' && mo != '(') ||
                        (c == ']' && mo != '[') ||
                        (c == '}'&& mo != '{'))
                    {
                        return false;
                    }
                }
            }
            return stack.Count == 0;
        }

        static void Phan5_Bai2()
        {
            Console.WriteLine("\n=== PHẦN 5.5.2 - BÀI 2: MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===");
            Stack<string> backStack = new Stack<string>();
            Stack<string> forwardStack = new Stack<string>();
            string trangHienTai = "Trang chủ (google.com)";

            Console.WriteLine("Mở trình duyệt: " + trangHienTai);

            backStack.Push(trangHienTai);
            trangHienTai = "youtube.com";
            forwardStack.Clear();
            Console.WriteLine("Truy cập mới -> Đang ở: " + trangHienTai);

            backStack.Push(trangHienTai);
            trangHienTai = "github.com";
            forwardStack.Clear();
            Console.WriteLine("Truy cập mới -> Đang ở: " + trangHienTai);

            if (backStack.Count > 0)
            {
                forwardStack.Push(trangHienTai);
                trangHienTai = backStack.Pop();
                Console.WriteLine("Nhấn Back -> Đang ở: " + trangHienTai);
            }

            if (forwardStack.Count > 0)
            {
                backStack.Push(trangHienTai);
                trangHienTai = forwardStack.Pop();
                Console.WriteLine("Nhấn Forward -> Đang ở: " + trangHienTai);
            }
        }

        static void Phan5_Bai3()
        {
            Console.WriteLine("\n=== PHẦN 5.5.2 - BÀI 3: MÔ PHỎNG FUNCTION CALL STACK ===");
            Stack<string> callStack = new Stack<string>();

            GoiHam(callStack, "Main() [Địa chỉ trả về: OS]");
            GoiHam(callStack, "TinhTong(a=3, b=5) [Trả về: Main dòng 12]");
            GoiHam(callStack, "InKetQua(kq=8) [Trả về: TinhTong dòng 25]");

            Console.WriteLine("--- Bắt đầu quá trình trả về từ các hàm ---");
            TraVeHam(callStack);
            TraVeHam(callStack);
            TraVeHam(callStack);
        }

        static void GoiHam(Stack<string> stack, string stackFrame)
        {
            stack.Push(stackFrame);
            Console.WriteLine($"Đẩy vào Stack: {stackFrame}");
            Console.WriteLine($"-> Hàm đang thực thi trên đỉnh: {stack.Peek()}");
        }

        static void TraVeHam(Stack<string> stack)
        {
            if (stack.Count > 0)
            {
                string ketThuc = stack.Pop();
                Console.WriteLine($"Lấy khỏi Stack: {ketThuc}");
                if (stack.Count > 0)
                    Console.WriteLine($"-> Quay lại thực thi: {stack.Peek()}");
                else
                    Console.WriteLine("-> Stack rỗng, chương trình kết thúc!");
            }
        }

        static void Phan5_Bai4()
        {
            Console.WriteLine("\n=== PHẦN 5.5.2 - BÀI 4: MÔ PHỎNG HỆ THỐNG IN ẤN ===");
            Queue<string> hangDoiIn = new Queue<string>();

            string[] taiLieu = { "BaoCao_DSA.pdf", "Slide_ThuyetTrinh.pptx", "DeThi_GiuaKy.docx" };
            foreach (string tl in taiLieu)
            {
                hangDoiIn.Enqueue(tl);
                Console.WriteLine($"[Gửi lệnh in] Đã thêm vào hàng đợi: {tl}");
            }

            Console.WriteLine("--- Máy in bắt đầu xử lý theo nguyên tắc FIFO ---");
            while (hangDoiIn.Count > 0)
            {
                string dangIn = hangDoiIn.Dequeue();
                Console.WriteLine($"[Đang in] {dangIn} | Số tài liệu còn chờ: {hangDoiIn.Count}");
            }
            Console.WriteLine("Đã hoàn thành tất cả yêu cầu in!");
        }

        static void Phan5_Bai5()
        {
            Console.WriteLine("\n=== PHẦN 5.5.2 - BÀI 5: MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU ===");
            Queue<string> duongTruyen = new Queue<string>();

            for (int i = 1; i <= 4; i++)
            {
                string goiTin = $"Packet_0{i} [Dữ liệu phần {i}]";
                duongTruyen.Enqueue(goiTin);
                Console.WriteLine($"[Bên gửi]  Đẩy lên mạng: {goiTin}");
            }

            Console.WriteLine("--- Bên nhận xử lý các gói tin theo thứ tự đến ---");
            while (duongTruyen.Count > 0)
            {
                string nhanDuoc = duongTruyen.Dequeue();
                Console.WriteLine($"[Bên nhận] Đã xử lý: {nhanDuoc}");
            }
        }

        struct KhachHang
        {
            public string Ten;
            public string ThoiGianDen;
            public string LoaiDichVu;
        }

        static void Phan5_Bai6()
        {
            Console.WriteLine("\n=== PHẦN 5.5.2 - BÀI 6: QUẢN LÝ HÀNG ĐỢI NGÂN HÀNG ===");
            Queue<KhachHang> hangDoiKH = new Queue<KhachHang>();

            hangDoiKH.Enqueue(new KhachHang { Ten = "Nguyễn Văn An", ThoiGianDen = "08:15", LoaiDichVu = "Nộp tiền mặt" });
            hangDoiKH.Enqueue(new KhachHang { Ten = "Trần Thị Bình", ThoiGianDen = "08:20", LoaiDichVu = "Mở thẻ tín dụng" });
            hangDoiKH.Enqueue(new KhachHang { Ten = "Lê Hoàng Cường", ThoiGianDen = "08:25", LoaiDichVu = "Vay vốn sinh viên" });

            Console.WriteLine($"Hiện có {hangDoiKH.Count} khách hàng đang chờ tại quầy.");

            while (hangDoiKH.Count > 0)
            {
                KhachHang kh = hangDoiKH.Dequeue();
                Console.WriteLine($"[Mời vào quầy] Khách hàng: {kh.Ten} | Đến lúc: {kh.ThoiGianDen} | Dịch vụ: {kh.LoaiDichVu}");
                Console.WriteLine($"-> Số khách còn lại trong hàng đợi: {hangDoiKH.Count}");
            }
            Console.WriteLine("Hàng đợi trống, tất cả khách hàng đã được phục vụ!");
        }

        static void Phan3_Bai4()
        {
            Stack<string> backStack = new Stack<string>();
            Stack<string> forwardStack = new Stack<string>();
            string currentPage = "";
            int chon;

            do
            {
                Console.WriteLine("\n=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===");
                Console.WriteLine("1. Truy cập trang mới");
                Console.WriteLine("2. Quay lại");
                Console.WriteLine("3. Tiến lên");
                Console.WriteLine("4. Hiển thị trang hiện tại");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                int.TryParse(Console.ReadLine(), out chon);

                switch (chon)
                {
                    case 1:
                        Console.Write("Nhập URL: ");
                        string url = Console.ReadLine() ?? "";
                        if (!string.IsNullOrEmpty(currentPage))
                        {
                            backStack.Push(currentPage);
                        }
                        currentPage = url;
                        forwardStack.Clear();
                        Console.WriteLine("Đang truy cập: " + currentPage);
                        break;

                    case 2:
                        if (backStack.Count > 0)
                        {
                            forwardStack.Push(currentPage);
                            currentPage = backStack.Pop();
                            Console.WriteLine("Quay lại: " + currentPage);
                        }
                        else
                        {
                            Console.WriteLine("Không thể quay lại!");
                        }
                        break;

                    case 3:
                        if (forwardStack.Count > 0)
                        {
                            backStack.Push(currentPage);
                            currentPage = forwardStack.Pop();
                            Console.WriteLine("Tiến lên: " + currentPage);
                        }
                        else
                        {
                            Console.WriteLine("Không thể tiến lên!");
                        }
                        break;

                    case 4:
                        if (string.IsNullOrEmpty(currentPage))
                            Console.WriteLine("Chưa truy cập trang nào!");
                        else
                            Console.WriteLine("Trang hiện tại: " + currentPage);
                        break;
                }
            } while (chon != 0);
        }

        static void Phan3_Bai5()
        {
            Console.WriteLine("\n=== PHẦN 3.3 - BÀI 5: KIỂM TRA CHUỖI NGOẶC () ĐÚNG ===");
            Console.Write("Nhập chuỗi chỉ chứa ký tự '(' và ')': ");
            string chuoi = Console.ReadLine() ?? "";

            Stack<char> stack = new Stack<char>();
            bool hopLe = true;

            foreach (char c in chuoi)
            {
                if (c == '(')
                {
                    stack.Push(c);
                }
                else if (c == ')')
                {
                    if (stack.Count == 0)
                    {
                        hopLe = false;
                        break;
                    }
                    stack.Pop();
                }
                else
                {
                    // Gặp ký tự khác '(' và ')' theo giải thuật trang 370
                    hopLe = false;
                    break;
                }
            }

            if (hopLe && stack.Count == 0)
                Console.WriteLine("Kết quả: Xâu đúng");
            else
                Console.WriteLine("Kết quả: Xâu sai");
        }

        static void Phan3_Bai6()
        {
            Queue<string> hangDoiIn = new Queue<string>();
            int chon;

            do
            {
                Console.WriteLine("\n=== MÔ PHỎNG HỆ THỐNG IN (QUEUE) ===");
                Console.WriteLine("1. Thêm yêu cầu in mới");
                Console.WriteLine("2. Xử lý (in) một yêu cầu");
                Console.WriteLine("3. Hiển thị danh sách các yêu cầu còn lại");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                int.TryParse(Console.ReadLine(), out chon);

                switch (chon)
                {
                    case 1:
                        Console.Write("Nhập tên tài liệu cần in: ");
                        string taiLieu = Console.ReadLine() ?? "";
                        hangDoiIn.Enqueue(taiLieu);
                        Console.WriteLine($"Đã thêm '{taiLieu}' vào hàng đợi in.");
                        break;

                    case 2:
                        if (hangDoiIn.Count > 0)
                        {
                            string dangIn = hangDoiIn.Dequeue();
                            Console.WriteLine("Đang in tài liệu: " + dangIn);
                        }
                        else
                        {
                            Console.WriteLine("Không có yêu cầu in nào!");
                        }
                        break;

                    case 3:
                        if (hangDoiIn.Count == 0)
                        {
                            Console.WriteLine("Hàng đợi in đang trống.");
                        }
                        else
                        {
                            Console.WriteLine("Danh sách tài liệu đang chờ in:");
                            int stt = 1;
                            foreach (string item in hangDoiIn)
                            {
                                Console.WriteLine($"  {stt++}. {item}");
                            }
                        }
                        break;
                }
            } while (chon != 0);
        }

        static void Phan3_Bai7()
        {
            Queue<string> hangDoiDuLieu = new Queue<string>();
            int chon;

            do
            {
                Console.WriteLine("\n=== MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU (QUEUE) ===");
                Console.WriteLine("1. Gửi dữ liệu (thêm gói dữ liệu vào hàng đợi)");
                Console.WriteLine("2. Nhận dữ liệu (xử lý gói dữ liệu đầu tiên)");
                Console.WriteLine("3. Hiển thị danh sách các gói dữ liệu còn trong hàng đợi");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                int.TryParse(Console.ReadLine(), out chon);

                switch (chon)
                {
                    case 1:
                        Console.Write("Nhập gói dữ liệu cần gửi: ");
                        string goiTin = Console.ReadLine() ?? "";
                        hangDoiDuLieu.Enqueue(goiTin);
                        Console.WriteLine($"Đã gửi gói dữ liệu: '{goiTin}' vào hàng đợi.");
                        break;

                    case 2:
                        if (hangDoiDuLieu.Count > 0)
                        {
                            string nhanDuoc = hangDoiDuLieu.Dequeue();
                            Console.WriteLine("Đã nhận và xử lý gói dữ liệu: " + nhanDuoc);
                        }
                        else
                        {
                            Console.WriteLine("Không có dữ liệu để nhận!");
                        }
                        break;

                    case 3:
                        if (hangDoiDuLieu.Count == 0)
                        {
                            Console.WriteLine("Hàng đợi đường truyền đang trống.");
                        }
                        else
                        {
                            Console.WriteLine("Danh sách các gói dữ liệu đang chờ trên đường truyền:");
                            int stt = 1;
                            foreach (string item in hangDoiDuLieu)
                            {
                                Console.WriteLine($"  {stt++}. {item}");
                            }
                        }
                        break;
                }
            } while (chon != 0);
        }

        static void Phan3_Bai8()
        {
            Queue<string> hangDoiKhachHang = new Queue<string>();
            int chon;

            do
            {
                Console.WriteLine("\n=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG (QUEUE) ===");
                Console.WriteLine("1. Thêm khách hàng mới vào hàng đợi");
                Console.WriteLine("2. Phục vụ khách hàng tiếp theo");
                Console.WriteLine("3. Hiển thị danh sách khách hàng đang chờ");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                int.TryParse(Console.ReadLine(), out chon);

                switch (chon)
                {
                    case 1:
                        Console.Write("Nhập tên hoặc số thứ tự khách hàng: ");
                        string khachHang = Console.ReadLine() ?? "";
                        hangDoiKhachHang.Enqueue(khachHang);
                        Console.WriteLine($"Khách hàng '{khachHang}' đã vào hàng đợi.");
                        break;

                    case 2:
                        if (hangDoiKhachHang.Count > 0)
                        {
                            string dangPhucVu = hangDoiKhachHang.Dequeue();
                            Console.WriteLine("Đang phục vụ khách hàng: " + dangPhucVu);
                        }
                        else
                        {
                            Console.WriteLine("Không có khách hàng nào trong hàng đợi!");
                        }
                        break;

                    case 3:
                        if (hangDoiKhachHang.Count == 0)
                        {
                            Console.WriteLine("Hiện không có khách hàng nào đang chờ.");
                        }
                        else
                        {
                            Console.WriteLine("Danh sách khách hàng đang chờ:");
                            int stt = 1;
                            foreach (string kh in hangDoiKhachHang)
                            {
                                Console.WriteLine($"  {stt++}. {kh}");
                            }
                        }
                        break;
                }
            } while (chon != 0);
        }

        static void Phan3_Bai9()
        {
            Console.WriteLine("\n=== PHẦN 3.3 - BÀI 9: TÍNH GIÁ TRỊ BIỂU THỨC HẬU TỐ ===");
            Console.Write("Nhập biểu thức hậu tố (cách nhau bởi dấu cách, VD: 3 4 2 * +): ");
            string postfix = Console.ReadLine() ?? "";

            float ketQua = TinhGiaTriHauTo(postfix);
            Console.WriteLine($"Giá trị của biểu thức hậu tố là: {ketQua}");
        }

        static float TinhGiaTriHauTo(string postfix)
        {
            Stack<float> stack = new Stack<float>();
            string[] tokens = postfix.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string s in tokens)
            {
                if (IsOperand(s))
                {
                    stack.Push(float.Parse(s));
                }
                else // Là toán tử +, -, *, /
                {
                    float a = stack.Pop(); // Toán hạng thứ 2 (lấy ra trước)
                    float b = stack.Pop(); // Toán hạng thứ 1 (lấy ra sau)
                    float r = 0;

                    switch (s)
                    {
                        case "+": r = b + a; break;
                        case "-": r = b - a; break;
                        case "*": r = b * a; break;
                        case "/": r = b / a; break;
                    }
                    stack.Push(r);
                }
            }
            return stack.Pop();
        }

        // Hàm kiểm tra s có phải là toán hạng (số) hay không theo gợi ý trang 375
        static bool IsOperand(string s)
        {
            return float.TryParse(s, out _);
        }

        static void Phan3_Bai10()
        {
            Console.WriteLine("\n=== PHẦN 3.3 - BÀI 10: KIỂM TRA TÍNH HỢP LỆ BIỂU THỨC TRUNG TỐ ===");
            Console.Write("Nhập công thức toán học trung tố (VD: (3 + 4) * [5 - 2]): ");
            string bieuThuc = Console.ReadLine() ?? "";

            if (KiemTraTrungToHopLe(bieuThuc))
                Console.WriteLine("Kết quả: Biểu thức hợp lệ.");
            else
                Console.WriteLine("Kết quả: Biểu thức không hợp lệ.");
        }

        static bool KiemTraTrungToHopLe(string expr)
        {
            // Xóa khoảng trắng để dễ kiểm tra các ký tự liền kề
            string s = expr.Replace(" ", "");
            if (string.IsNullOrEmpty(s)) return false;

            // 1. Kiểm tra không bắt đầu hoặc kết thúc bằng toán tử
            if (LaToanTu(s[0]) || LaToanTu(s[s.Length - 1]))
                return false;

            Stack<char> stack = new Stack<char>();

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];

                // Kiểm tra ngoặc mở
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                // Kiểm tra ngoặc đóng
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0) return false;
                    char mo = stack.Pop();
                    if ((c == ')' && mo != '(') ||
                        (c == ']' && mo != '[') ||
                        (c == '}' && mo != '{'))
                    {
                        return false;
                    }
                }
                // Kiểm tra 2 toán tử đứng liền nhau
                else if (LaToanTu(c))
                {
                    if (i + 1 < s.Length && LaToanTu(s[i + 1]))
                        return false;
                }
            }

            // Stack rỗng nghĩa là tất cả ngoặc đều được đóng đủ
            return stack.Count == 0;
        }

        static bool LaToanTu(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/';
        }

        static void Phan3_Bai11()
        {
            Console.WriteLine("\n=== PHẦN 3.3 - BÀI 11: TÍNH GIÁ TRỊ BIỂU THỨC TRUNG TỐ ===");
            Console.Write("Nhập biểu thức trung tố (VD: (3 + 4) * 2 - 6 / 3): ");
            string infix = Console.ReadLine() ?? "";

            // Bước 1: Kiểm tra tính hợp lệ
            if (!KiemTraTrungToHopLe(infix))
            {
                Console.WriteLine("Lỗi: Biểu thức trung tố không hợp lệ!");
                return;
            }

            // Bước 2: Chuyển trung tố sang hậu tố
            string postfix = TrungToSangHauTo(infix);
            Console.WriteLine("Biểu thức hậu tố tương ứng: " + postfix);

            // Bước 3: Tính giá trị biểu thức hậu tố
            float ketQua = TinhGiaTriHauTo(postfix);
            Console.WriteLine("Giá trị của biểu thức là: " + ketQua);
        }

        static int DoUuTien(char op)
        {
            if (op == '*' || op == '/') return 2;
            if (op == '+' || op == '-') return 1;
            return 0;
        }

        static string TrungToSangHauTo(string infix)
        {
            Stack<char> stack = new Stack<char>();
            string postfix = "";
            int i = 0;

            while (i < infix.Length)
            {
                char c = infix[i];

                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }

                // Nếu là số (hỗ trợ cả số nhiều chữ số và số thập phân)
                if (char.IsDigit(c))
                {
                    string so = "";
                    while (i < infix.Length && (char.IsDigit(infix[i]) || infix[i] == '.'))
                    {
                        so += infix[i];
                        i++;
                    }
                    postfix += so + " ";
                    continue;
                }
                // Nếu là ngoặc mở
                else if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                // Nếu là ngoặc đóng
                else if (c == ')' || c == ']' || c == '}')
                {
                    char ngoacMoTuongUng = (c == ')') ? '(' : (c == ']') ? '[' : '{';
                    while (stack.Count > 0 && stack.Peek() != ngoacMoTuongUng)
                    {
                        postfix += stack.Pop() + " ";
                    }
                    if (stack.Count > 0) stack.Pop(); // Bỏ ngoặc mở khỏi Stack
                }
                // Nếu là toán tử +, -, *, /
                else if (LaToanTu(c))
                {
                    while (stack.Count > 0 && DoUuTien(stack.Peek()) >= DoUuTien(c))
                    {
                        postfix += stack.Pop() + " ";
                    }
                    stack.Push(c);
                }
                i++;
            }

            // Lấy nốt các toán tử còn lại trong Stack
            while (stack.Count > 0)
            {
                postfix += stack.Pop() + " ";
            }

            return postfix.Trim();
        }

    }
}
