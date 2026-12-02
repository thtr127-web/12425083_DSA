# Buổi 03 – Ngăn xếp (Stack) và Hàng đợi (Queue)
Họ tên: Bùi Thị Thùy Trang · MSV: 12425083

## Bài đã làm
- Phần 5.5.2. Bài tập áp dụng (Trang 215–217): Bài 1, Bài 2, Bài 3, Bài 4, Bài 5, Bài 6.
- Phần 3.3. Bài tập tự thực hành (Trang 367–376): Bài 4, Bài 5, Bài 6, Bài 7, Bài 8, Bài 9, Bài 10, Bài 11.

## Cách chạy
```bash
dotnet run --project Buoi03_Stack_Queue
```

## Kết quả chạy
BUỔI 03: BÀI TẬP THỰC HÀNH STACK & QUEUE
--- PHẦN 5.5.2. BÀI TẬP ÁP DỤNG (Trang 215 - 217) ---
 1. Bài 1: Kiểm tra tính đúng đắn của biểu thức toán học
 2. Bài 2: Mô phỏng lịch sử trình duyệt web (2 Stack)
 3. Bài 3: Mô phỏng Function Call Stack
 4. Bài 4: Mô phỏng hệ thống in ấn (Queue)
 5. Bài 5: Mô phỏng đường truyền dữ liệu (Queue)
 6. Bài 6: Mô phỏng hàng đợi tại Ngân hàng / CSKH (Queue)
--- PHẦN 3.3. BÀI TẬP TỰ THỰC HÀNH (Trang 367 - 376) ---
 7. Bài 4: Mô phỏng Lịch sử trình duyệt web
 8. Bài 5: Kiểm tra chuỗi ngoặc () đúng
 9. Bài 6: Mô phỏng hệ thống in
 10. Bài 7: Mô phỏng đường truyền dữ liệu
 11. Bài 8: Mô phỏng Dịch vụ Khách hàng
 12. Bài 9: Tính giá trị của biểu thức hậu tố
 13. Bài 10: Kiểm tra tính hợp lệ của biểu thức trung tố
 14. Bài 11: Tính giá trị biểu thức trung tố
 99. Chạy tất cả các bài
 0. Thoát chương trình
=> Nhập lựa chọn của bạn: 99
--- PHẦN 5.5.2. BÀI TẬP ÁP DỤNG (Trang 215 - 217) ---

=== PHẦN 5.5.2 - BÀI 1: KIỂM TRA DẤU NGOẶC BIỂU THỨC ===
Biểu thức: {[a + b] * (c - d)} -> Hợp lệ
Biểu thức: ((a + b) * [c - d) -> Không hợp lệ
Biểu thức: ([)] -> Không hợp lệ

=== PHẦN 5.5.2 - BÀI 2: MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
Mở trình duyệt: Trang chủ (google.com)
Truy cập mới -> Đang ở: youtube.com
Truy cập mới -> Đang ở: github.com
Nhấn Back -> Đang ở: youtube.com
Nhấn Forward -> Đang ở: github.com

=== PHẦN 5.5.2 - BÀI 3: MÔ PHỎNG FUNCTION CALL STACK ===
Đẩy vào Stack: Main() [Địa chỉ trả về: OS]
-> Hàm đang thực thi trên đỉnh: Main() [Địa chỉ trả về: OS]
Đẩy vào Stack: TinhTong(a=3, b=5) [Trả về: Main dòng 12]
-> Hàm đang thực thi trên đỉnh: TinhTong(a=3, b=5) [Trả về: Main dòng 12]
Đẩy vào Stack: InKetQua(kq=8) [Trả về: TinhTong dòng 25]
-> Hàm đang thực thi trên đỉnh: InKetQua(kq=8) [Trả về: TinhTong dòng 25]
--- Bắt đầu quá trình trả về từ các hàm ---
Lấy khỏi Stack: InKetQua(kq=8) [Trả về: TinhTong dòng 25]
-> Quay lại thực thi: TinhTong(a=3, b=5) [Trả về: Main dòng 12]
Lấy khỏi Stack: TinhTong(a=3, b=5) [Trả về: Main dòng 12]
-> Quay lại thực thi: Main() [Địa chỉ trả về: OS]
Lấy khỏi Stack: Main() [Địa chỉ trả về: OS]
-> Stack rỗng, chương trình kết thúc!

=== PHẦN 5.5.2 - BÀI 4: MÔ PHỎNG HỆ THỐNG IN ẤN ===
[Gửi lệnh in] Đã thêm vào hàng đợi: BaoCao_DSA.pdf
[Gửi lệnh in] Đã thêm vào hàng đợi: Slide_ThuyetTrinh.pptx
[Gửi lệnh in] Đã thêm vào hàng đợi: DeThi_GiuaKy.docx
--- Máy in bắt đầu xử lý theo nguyên tắc FIFO ---
[Đang in] BaoCao_DSA.pdf | Số tài liệu còn chờ: 2
[Đang in] Slide_ThuyetTrinh.pptx | Số tài liệu còn chờ: 1
[Đang in] DeThi_GiuaKy.docx | Số tài liệu còn chờ: 0
Đã hoàn thành tất cả yêu cầu in!

=== PHẦN 5.5.2 - BÀI 5: MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU ===
[Bên gửi]  Đẩy lên mạng: Packet_01 [Dữ liệu phần 1]
[Bên gửi]  Đẩy lên mạng: Packet_02 [Dữ liệu phần 2]
[Bên gửi]  Đẩy lên mạng: Packet_03 [Dữ liệu phần 3]
[Bên gửi]  Đẩy lên mạng: Packet_04 [Dữ liệu phần 4]
--- Bên nhận xử lý các gói tin theo thứ tự đến ---
[Bên nhận] Đã xử lý: Packet_01 [Dữ liệu phần 1]
[Bên nhận] Đã xử lý: Packet_02 [Dữ liệu phần 2]
[Bên nhận] Đã xử lý: Packet_03 [Dữ liệu phần 3]
[Bên nhận] Đã xử lý: Packet_04 [Dữ liệu phần 4]

=== PHẦN 5.5.2 - BÀI 6: QUẢN LÝ HÀNG ĐỢI NGÂN HÀNG ===
Hiện có 3 khách hàng đang chờ tại quầy.
[Mời vào quầy] Khách hàng: Nguyễn Văn An | Đến lúc: 08:15 | Dịch vụ: Nộp tiền mặt
-> Số khách còn lại trong hàng đợi: 2
[Mời vào quầy] Khách hàng: Trần Thị Bình | Đến lúc: 08:20 | Dịch vụ: Mở thẻ tín dụng
-> Số khách còn lại trong hàng đợi: 1
[Mời vào quầy] Khách hàng: Lê Hoàng Cường | Đến lúc: 08:25 | Dịch vụ: Vay vốn sinh viên
-> Số khách còn lại trong hàng đợi: 0
Hàng đợi trống, tất cả khách hàng đã được phục vụ!
--- PHẦN 3.3. BÀI TẬP TỰ THỰC HÀNH (Trang 367 - 376) ---

=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 1
Nhập URL: google.com
Đang truy cập: google.com

=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 1
Nhập URL: youtube.com
Đang truy cập: youtube.com

=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 2
Quay lại: google.com

=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 3
Tiến lên: youtube.com

=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 4
Trang hiện tại: youtube.com

=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 0

=== PHẦN 3.3 - BÀI 5: KIỂM TRA CHUỖI NGOẶC () ĐÚNG ===
Nhập chuỗi chỉ chứa ký tự '(' và ')': (())()
Kết quả: Xâu đúng

=== MÔ PHỎNG HỆ THỐNG IN (QUEUE) ===
1. Thêm yêu cầu in mới
2. Xử lý (in) một yêu cầu
3. Hiển thị danh sách các yêu cầu còn lại
0. Thoát
Chọn: 1
Nhập tên tài liệu cần in: BaoCao_DSA.pdf
Đã thêm 'BaoCao_DSA.pdf' vào hàng đợi in.

=== MÔ PHỎNG HỆ THỐNG IN (QUEUE) ===
1. Thêm yêu cầu in mới
2. Xử lý (in) một yêu cầu
3. Hiển thị danh sách các yêu cầu còn lại
0. Thoát
Chọn: 1
Nhập tên tài liệu cần in: Slide_Nhom1.pptx
Đã thêm 'Slide_Nhom1.pptx' vào hàng đợi in.

=== MÔ PHỎNG HỆ THỐNG IN (QUEUE) ===
1. Thêm yêu cầu in mới
2. Xử lý (in) một yêu cầu
3. Hiển thị danh sách các yêu cầu còn lại
0. Thoát
Chọn: 2
Đang in tài liệu: BaoCao_DSA.pdf

=== MÔ PHỎNG HỆ THỐNG IN (QUEUE) ===
1. Thêm yêu cầu in mới
2. Xử lý (in) một yêu cầu
3. Hiển thị danh sách các yêu cầu còn lại
0. Thoát
Chọn: 3
Danh sách tài liệu đang chờ in:
  1. Slide_Nhom1.pptx

=== MÔ PHỎNG HỆ THỐNG IN (QUEUE) ===
1. Thêm yêu cầu in mới
2. Xử lý (in) một yêu cầu
3. Hiển thị danh sách các yêu cầu còn lại
0. Thoát
Chọn: 0

=== MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU (QUEUE) ===
1. Gửi dữ liệu (thêm gói dữ liệu vào hàng đợi)
2. Nhận dữ liệu (xử lý gói dữ liệu đầu tiên)
3. Hiển thị danh sách các gói dữ liệu còn trong hàng đợi
0. Thoát
Chọn: 1
Nhập gói dữ liệu cần gửi: Packet_01
Đã gửi gói dữ liệu: 'Packet_01' vào hàng đợi.

=== MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU (QUEUE) ===
1. Gửi dữ liệu (thêm gói dữ liệu vào hàng đợi)
2. Nhận dữ liệu (xử lý gói dữ liệu đầu tiên)
3. Hiển thị danh sách các gói dữ liệu còn trong hàng đợi
0. Thoát
Chọn: 1
Nhập gói dữ liệu cần gửi: Packet_02
Đã gửi gói dữ liệu: 'Packet_02' vào hàng đợi.

=== MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU (QUEUE) ===
1. Gửi dữ liệu (thêm gói dữ liệu vào hàng đợi)
2. Nhận dữ liệu (xử lý gói dữ liệu đầu tiên)
3. Hiển thị danh sách các gói dữ liệu còn trong hàng đợi
0. Thoát
Chọn: 2
Đã nhận và xử lý gói dữ liệu: Packet_01

=== MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU (QUEUE) ===
1. Gửi dữ liệu (thêm gói dữ liệu vào hàng đợi)
2. Nhận dữ liệu (xử lý gói dữ liệu đầu tiên)
3. Hiển thị danh sách các gói dữ liệu còn trong hàng đợi
0. Thoát
Chọn: 3
Danh sách các gói dữ liệu đang chờ trên đường truyền:
  1. Packet_02

=== MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU (QUEUE) ===
1. Gửi dữ liệu (thêm gói dữ liệu vào hàng đợi)
2. Nhận dữ liệu (xử lý gói dữ liệu đầu tiên)
3. Hiển thị danh sách các gói dữ liệu còn trong hàng đợi
0. Thoát
Chọn: 0

=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG (QUEUE) ===
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng tiếp theo
3. Hiển thị danh sách khách hàng đang chờ
0. Thoát
Chọn: 1
Nhập tên hoặc số thứ tự khách hàng: Nguyen Minh Anh
Khách hàng 'Nguyen Minh Anh' đã vào hàng đợi.

=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG (QUEUE) ===
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng tiếp theo
3. Hiển thị danh sách khách hàng đang chờ
0. Thoát
Chọn: 1
Nhập tên hoặc số thứ tự khách hàng: Tran Thuy Thanh
Khách hàng 'Tran Thuy Thanh' đã vào hàng đợi.

=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG (QUEUE) ===
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng tiếp theo
3. Hiển thị danh sách khách hàng đang chờ
0. Thoát
Chọn: 2
Đang phục vụ khách hàng: Nguyen Minh Anh

=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG (QUEUE) ===
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng tiếp theo
3. Hiển thị danh sách khách hàng đang chờ
0. Thoát
Chọn: 3
Danh sách khách hàng đang chờ:
  1. Tran Thuy Thanh

=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG (QUEUE) ===
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng tiếp theo
3. Hiển thị danh sách khách hàng đang chờ
0. Thoát
Chọn: 0

=== PHẦN 3.3 - BÀI 9: TÍNH GIÁ TRỊ BIỂU THỨC HẬU TỐ ===
Nhập biểu thức hậu tố (cách nhau bởi dấu cách, VD: 3 4 2 * +): 3 4 2 * +
Giá trị của biểu thức hậu tố là: 11

=== PHẦN 3.3 - BÀI 10: KIỂM TRA TÍNH HỢP LỆ BIỂU THỨC TRUNG TỐ ===
Nhập công thức toán học trung tố (VD: (3 + 4) * [5 - 2]): (3 + 4) * [5 - 2]
Kết quả: Biểu thức hợp lệ.

=== PHẦN 3.3 - BÀI 11: TÍNH GIÁ TRỊ BIỂU THỨC TRUNG TỐ ===
Nhập biểu thức trung tố (VD: (3 + 4) * 2 - 6 / 3): (3 + 4) * 2 - 6 / 3
Biểu thức hậu tố tương ứng: 3 4 + 2 * 6 3 / -
Giá trị của biểu thức là: 12
BUỔI 03: BÀI TẬP THỰC HÀNH STACK & QUEUE
--- PHẦN 5.5.2. BÀI TẬP ÁP DỤNG (Trang 215 - 217) ---
 1. Bài 1: Kiểm tra tính đúng đắn của biểu thức toán học
 2. Bài 2: Mô phỏng lịch sử trình duyệt web (2 Stack)
 3. Bài 3: Mô phỏng Function Call Stack
 4. Bài 4: Mô phỏng hệ thống in ấn (Queue)
 5. Bài 5: Mô phỏng đường truyền dữ liệu (Queue)
 6. Bài 6: Mô phỏng hàng đợi tại Ngân hàng / CSKH (Queue)
--- PHẦN 3.3. BÀI TẬP TỰ THỰC HÀNH (Trang 367 - 376) ---
 7. Bài 4: Mô phỏng Lịch sử trình duyệt web
 8. Bài 5: Kiểm tra chuỗi ngoặc () đúng
 9. Bài 6: Mô phỏng hệ thống in
 10. Bài 7: Mô phỏng đường truyền dữ liệu
 11. Bài 8: Mô phỏng Dịch vụ Khách hàng
 12. Bài 9: Tính giá trị của biểu thức hậu tố
 13. Bài 10: Kiểm tra tính hợp lệ của biểu thức trung tố
 14. Bài 11: Tính giá trị biểu thức trung tố
 99. Chạy tất cả các bài
 0. Thoát chương trình
=> Nhập lựa chọn của bạn: 0
Đã thoát chương trình!