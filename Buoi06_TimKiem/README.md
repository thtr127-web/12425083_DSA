```markdown
# Buổi 06 – Thuật toán Tìm kiếm

Họ tên: Bùi Thị Thùy Trang - MSV: 12425083

## Bài đã làm

* **Mục 8.9.2. Bài tập áp dụng (Trang 323–324):**
  * Bài tập 1: Quản lý danh bạ (Tìm kiếm tuần tự, Sắp xếp, Tìm kiếm nhị phân, Thêm/Xóa).
  * Bài tập 2: Quản lý danh sách sinh viên bằng Cây nhị phân tìm kiếm (BST).
* **Mục 5.3. Bài tập tự thực hành (Trang 391–392):**
  * Bài 3: Sắp xếp dãy số nguyên tăng dần.
  * Bài 4: Quản lý sinh viên (Sắp xếp theo Tên, Mã SV, Điểm TB).
  * Bài 5: Tìm kiếm trong dãy số (Linear Search và Binary Search).
  * Bài 6: Quản lý sinh viên (Lọc ĐiểmTB > 7 và tìm kiếm trên cây BST).

## Cách chạy

```bash
dotnet run --project Buoi06_TimKiem

## Kết quả chạy
MỤC 8.9.2. BÀI TẬP ÁP DỤNG (TRANG 323 - 324)

=== BÀI TẬP 1: QUẢN LÝ DANH BẠ (TÌM TUẦN TỰ & NHỊ PHÂN) ===
1. Danh sách danh bạ ban đầu:
- Tran Thi Bich        | SĐT: 0912345678
- Nguyen Van An        | SĐT: 0987654321
- Pham Minh Dung       | SĐT: 0905112233
- Le Hoang Cuong       | SĐT: 0933445566
2. Tìm kiếm tuần tự SĐT '0905112233': Tìm thấy -> Pham Minh Dung
3. Danh bạ sau khi sắp xếp theo tên (A -> Z):
- Le Hoang Cuong       | SĐT: 0933445566
- Nguyen Van An        | SĐT: 0987654321
- Pham Minh Dung       | SĐT: 0905112233
- Tran Thi Bich        | SĐT: 0912345678
4. Tìm kiếm nhị phân tên 'Nguyen Van An': Tìm thấy tại vị trí 1 -> SĐT: 0987654321
5. Danh bạ sau khi thêm 'Hoang Thu Ha' và xóa 'Tran Thi Bich':
- Hoang Thu Ha         | SĐT: 0977889900
- Le Hoang Cuong       | SĐT: 0933445566
- Nguyen Van An        | SĐT: 0987654321
- Pham Minh Dung       | SĐT: 0905112233

=== BÀI TẬP 2: QUẢN LÝ SINH VIÊN BẰNG CÂY BST ===
1. Danh sách sinh viên duyệt theo MaSV tăng dần (LNR):
   - SV01 | Nguyen Van An      | ĐTB: 8.5
   - SV02 | Tran Thi Bich      | ĐTB: 9.1
   - SV03 | Le Hoang Cuong     | ĐTB: 7.2
   - SV04 | Pham Minh Dung     | ĐTB: 7.9
   - SV05 | Hoang Thu Ha       | ĐTB: 6.8
2. Tìm kiếm sinh viên mã 'SV02': Tìm thấy -> Tran Thi Bich (ĐTB: 9.1)
3. Xóa sinh viên có mã 'SV03' khỏi cây BST:
   - SV01 | Nguyen Van An      | ĐTB: 8.5
   - SV02 | Tran Thi Bich      | ĐTB: 9.1
   - SV04 | Pham Minh Dung     | ĐTB: 7.9
   - SV05 | Hoang Thu Ha       | ĐTB: 6.8
MỤC 5.3. BÀI TẬP TỰ THỰC HÀNH (TRANG 391 - 392)

=== BÀI 3: SẮP XẾP DÃY SỐ NGUYÊN ===
Mảng ban đầu:     42 15 8 99 23 4 16
Mảng sau sắp xếp: 4 8 15 16 23 42 99

=== BÀI 4: QUẢN LÝ SINH VIÊN (SẮP XẾP ĐA TIÊU CHÍ) ===
1. Danh sách ban đầu:
   - SV03 | Le Hoang Cuong     | NS: 12/05/2005 | Quê: Hải Phòng  | Lớp: CNTT1 | ĐTB: 7.2
   - SV01 | Nguyen Van An      | NS: 20/08/2005 | Quê: Hà Nội     | Lớp: CNTT2 | ĐTB: 8.5
   - SV04 | Pham Minh Dung     | NS: 03/11/2005 | Quê: Nam Định   | Lớp: CNTT1 | ĐTB: 6.5
   - SV02 | Tran Thi Bich      | NS: 15/02/2005 | Quê: Hưng Yên   | Lớp: CNTT2 | ĐTB: 9.1
2. Sắp xếp theo Tên (Alphabet):
   - SV03 | Le Hoang Cuong     | NS: 12/05/2005 | Quê: Hải Phòng  | Lớp: CNTT1 | ĐTB: 7.2
   - SV01 | Nguyen Van An      | NS: 20/08/2005 | Quê: Hà Nội     | Lớp: CNTT2 | ĐTB: 8.5
   - SV04 | Pham Minh Dung     | NS: 03/11/2005 | Quê: Nam Định   | Lớp: CNTT1 | ĐTB: 6.5
   - SV02 | Tran Thi Bich      | NS: 15/02/2005 | Quê: Hưng Yên   | Lớp: CNTT2 | ĐTB: 9.1
3. Sắp xếp theo MaSV (Tăng dần):
   - SV01 | Nguyen Van An      | NS: 20/08/2005 | Quê: Hà Nội     | Lớp: CNTT2 | ĐTB: 8.5
   - SV02 | Tran Thi Bich      | NS: 15/02/2005 | Quê: Hưng Yên   | Lớp: CNTT2 | ĐTB: 9.1
   - SV03 | Le Hoang Cuong     | NS: 12/05/2005 | Quê: Hải Phòng  | Lớp: CNTT1 | ĐTB: 7.2
   - SV04 | Pham Minh Dung     | NS: 03/11/2005 | Quê: Nam Định   | Lớp: CNTT1 | ĐTB: 6.5
4. Sắp xếp theo DiemTB (Giảm dần):
   - SV02 | Tran Thi Bich      | NS: 15/02/2005 | Quê: Hưng Yên   | Lớp: CNTT2 | ĐTB: 9.1
   - SV01 | Nguyen Van An      | NS: 20/08/2005 | Quê: Hà Nội     | Lớp: CNTT2 | ĐTB: 8.5
   - SV03 | Le Hoang Cuong     | NS: 12/05/2005 | Quê: Hải Phòng  | Lớp: CNTT1 | ĐTB: 7.2
   - SV04 | Pham Minh Dung     | NS: 03/11/2005 | Quê: Nam Định   | Lớp: CNTT1 | ĐTB: 6.5

=== BÀI 5: TÌM KIẾM TRONG DÃY SỐ (LINEAR & BINARY SEARCH) ===
Dãy số đã sắp xếp: 5 12 19 24 33 47 58 64 79
Linear Search tìm X = 47: Tìm thấy tại chỉ số (index) = 5
Binary Search tìm X = 47: Tìm thấy tại chỉ số (index) = 5
Binary Search tìm X = 50: Không tồn tại

=== BÀI 6: QUẢN LÝ SINH VIÊN (LỌC ĐIỂM & CÂY NHỊ PHÂN) ===
1. Danh sách sinh viên có ĐiểmTB > 7:
   - SV03 | Le Hoang Cuong     | ĐTB: 7.5
   - SV01 | Nguyen Van An      | ĐTB: 8.8
   - SV02 | Tran Thi Bich      | ĐTB: 9
2. Duyệt cây BST theo MaSV tăng dần:
   - SV01 | Nguyen Van An      | ĐTB: 8.8
   - SV02 | Tran Thi Bich      | ĐTB: 9
   - SV03 | Le Hoang Cuong     | ĐTB: 7.5
   - SV04 | Pham Minh Dung     | ĐTB: 5.9
   - SV05 | Hoang Thu Ha       | ĐTB: 6.2
3. Tìm kiếm sinh viên mã 'SV04' trong cây BST: Tìm thấy -> Pham Minh Dung (ĐTB: 5.9)