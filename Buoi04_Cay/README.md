# Buổi 04 – Cấu trúc dữ liệu Cây (Cây nhị phân tìm kiếm)

Họ tên: [Điền họ tên của bạn] · MSV: 12425083

## Bài đã làm

* **Mục 6.7.2. Bài tập áp dụng:** Đã hoàn thành đầy đủ 8 bài (Bài 1, Bài 2, Bài 3, Bài 4, Bài 5, Bài 6, Bài 7, Bài 8) — Kiểm thử trên cây BST phân nhánh đều có cả nút chẵn và lẻ (`50, 30, 70, 20, 40, 60, 85, 15, 25`).
* **Mục 4.3. Bài tập tự thực hành:** Đã hoàn thành đầy đủ 6 bài (Bài 3, Bài 4, Bài 5, Bài 6, Bài 7, Bài 8) — Kiểm thử trên cây BST suy biến lệch phải, toàn số lẻ, khuyết nhánh trái (`11, 23, 35, 47, 59`).

## Cách chạy

```bash
dotnet run --project Buoi04_Cay
```

## Kết quả chạy
```text
PHẦN 1: MỤC 6.7.2. BÀI TẬP ÁP DỤNG
Cây BST phân nhánh đều (50, 30, 70, 20, 40, 60, 85, 15, 25)
=== Bài 1 (6.7.2): Đếm số nút trên cây nhị phân ===
Tổng số nút trên cây: 9

=== Bài 2 (6.7.2): Tính tổng giá trị các nút trên cây nhị ===
Tổng giá trị các nút: 395

=== Bài 3 (6.7.2): Hiển thị giá trị các nút trên cây nhị phân ===
Các giá trị trên cây (LNR): 15 20 25 30 40 50 60 70 85

=== Bài 4 (6.7.2): Hiển thị giá trị các nút có giá trị chẵn ===
Các nút có giá trị chẵn: 50 30 20 40 70 60

===Bài 5 (6.7.2): Đếm số nút có giá trị chẵn ===
Số lượng nút có giá trị chẵn: 6

=== Bài 6 (6.7.2): Đếm số con của một nút trên cây nhị phân ===
Nút 30 có 2 con.
Nút 85 có 0 con.

=== Bài 7 (6.7.2): Hiển thị giá trị các nút trên cây con trái của gốc ===
Các nút trên cây con trái của gốc: 15 20 25 30 40

===Bài 8 (6.7.2): Duyệt cây nhị phân theo các thứ tự ===
  - Thứ tự NLR (Pre-order):  50 30 20 15 25 40 70 60 85
  - Thứ tự LNR (In-order):   15 20 25 30 40 50 60 70 85
  - Thứ tự LRN (Post-order): 15 25 20 40 30 60 85 70 50



PHẦN 2: MỤC 4.3. BÀI TẬP TỰ THỰC HÀNH
Cây lệch phải, toàn số lẻ, khuyết nhánh trái (11, 23, 35, 47, 59)

=== Bài 3 (4.3): Cài đặt giải thuật đếm số nút trên cây nhị phân ===
Count(T) = 5

=== Bài 4 (4.3): Cài đặt thuật toán hiển thị giá trị các nút (NLR, LNR, LRN) ===
  - NLR (Pre-order):  11 23 35 47 59
  - LNR (In-order):   11 23 35 47 59
  - LRN (Post-order): 59 47 35 23 11

=== Bài 5(4.3): Cài đặt giải thuật Tính tổng giá trị các nút ===
Sum(T) = 175

=== Bài 6 (4.3): Cài đặt giải thuật In ra các giá trị chẵn (NLR) ===
PrintEven(T): (Không có nút chẵn nào)

=== Bài7 (4.3): Cài đặt giải thuật đếm số nút có giá trị chẵn ===
CountEven(T) = 0

=== Bài 8 (4.3): Hiển thị giá trị nằm trên cây con trái của gốc (LNR) ===
PrintLeftSubtree(T): Cây rỗng hoặc không có cây con trái.
```