# Buổi 05 – Thuật toán Sắp xếp

Họ tên: Bùi Thị Thùy Trang - MSV: 12425083

## Bài đã làm

* **Mục 7.7.2. Bài tập áp dụng (Trang 293):**
  * Bài tập 1: Sắp xếp điểm trung bình của sinh viên từ cao xuống thấp (Selection Sort).
  * Bài tập 2: Sắp xếp danh sách sinh viên theo họ tên (Bubble Sort + `string.CompareTo`).

## Cách chạy

```bash
dotnet run --project Buoi05_SapXep
```

## Kết quả chạy

```text
=== DANH SÁCH SINH VIÊN BAN ĐẦU ===
--------------------------------------------------------------------------
Mã SV      | Họ tên                 |  Môn 1 |  Môn 2 |  Môn 3 |  Điểm TB
--------------------------------------------------------------------------
SV001      | Nguyen Van An          |    7.5 |    8.0 |    7.0 |     7.50
SV002      | Tran Thi Bich          |    9.0 |    8.5 |    9.5 |     9.00
SV003      | Le Hoang Cuong         |    6.0 |    6.5 |    7.0 |     6.50
SV004      | Pham Minh Dung         |    8.0 |    8.5 |    8.0 |     8.17
SV005      | Hoang Thu Ha           |    5.5 |    6.0 |    6.5 |     6.00
--------------------------------------------------------------------------

=== BÀI TẬP 1: SẮP XẾP ĐIỂM TRUNG BÌNH TỪ CAO XUỐNG THẤP (SELECTION SORT) ===
--------------------------------------------------------------------------
Mã SV      | Họ tên                 |  Môn 1 |  Môn 2 |  Môn 3 |  Điểm TB
--------------------------------------------------------------------------
SV002      | Tran Thi Bich          |    9.0 |    8.5 |    9.5 |     9.00
SV004      | Pham Minh Dung         |    8.0 |    8.5 |    8.0 |     8.17
SV001      | Nguyen Van An          |    7.5 |    8.0 |    7.0 |     7.50
SV003      | Le Hoang Cuong         |    6.0 |    6.5 |    7.0 |     6.50
SV005      | Hoang Thu Ha           |    5.5 |    6.0 |    6.5 |     6.00
--------------------------------------------------------------------------

=== BÀI TẬP 2: SẮP XẾP THEO HỌ TÊN SINH VIÊN TỪ A -> Z (BUBBLE SORT + CompareTo) ===
--------------------------------------------------------------------------
Mã SV      | Họ tên                 |  Môn 1 |  Môn 2 |  Môn 3 |  Điểm TB
--------------------------------------------------------------------------
SV005      | Hoang Thu Ha           |    5.5 |    6.0 |    6.5 |     6.00
SV003      | Le Hoang Cuong         |    6.0 |    6.5 |    7.0 |     6.50
SV001      | Nguyen Van An          |    7.5 |    8.0 |    7.0 |     7.50
SV004      | Pham Minh Dung         |    8.0 |    8.5 |    8.0 |     8.17
SV002      | Tran Thi Bich          |    9.0 |    8.5 |    9.5 |     9.00
--------------------------------------------------------------------------
```
