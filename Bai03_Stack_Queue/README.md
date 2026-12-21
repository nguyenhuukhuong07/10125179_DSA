# Buổi 03 – STACK và QUEUE

Họ tên: Nguyễn Hữu Khương · MSV: 10125179

## Bài đã làm
Bài 1, 2, 3, 4, 5, 6

## Cách chạy
```
bash
dotnet run --project Buoi03_Stack_Queue

```

## Kết quả chạy
```
BUỔI 03: STACK và QUEUE

BÀI 1: Kiểm tra tính đúng đắn của biểu thức toán học
Nhập biểu thức cần kiểm tra: )A+B)*C
Biểu thức không hợp lệ!

BÀI 2: Mô phỏng lịch sử trình duyệt web
- Trang đang xem: Trang hiện tại
- Lịch sử Back: 0 ; Lịch sử Forward: 0
1. Truy cập trang web mới
2. Quay lại (Back)
3. Chuyển tiếp (Forward)
0. Thoát
Chọn thao tác: 1
Nhập địa chỉ trang web mới: google.com
- Trang đang xem: google.com
- Lịch sử Back: 1 ; Lịch sử Forward: 0
1. Truy cập trang web mới
2. Quay lại (Back)
3. Chuyển tiếp (Forward)
0. Thoát
Chọn thao tác: 1
Nhập địa chỉ trang web mới: youtube.com
- Trang đang xem: youtube.com
- Lịch sử Back: 2 ; Lịch sử Forward: 0
1. Truy cập trang web mới
2. Quay lại (Back)
3. Chuyển tiếp (Forward)
0. Thoát
Chọn thao tác: 2
- Trang đang xem: google.com
- Lịch sử Back: 1 ; Lịch sử Forward: 1
1. Truy cập trang web mới
2. Quay lại (Back)
3. Chuyển tiếp (Forward)
0. Thoát
Chọn thao tác: 3
- Trang đang xem: youtube.com
- Lịch sử Back: 2 ; Lịch sử Forward: 0
1. Truy cập trang web mới
2. Quay lại (Back)
3. Chuyển tiếp (Forward)
0. Thoát
Chọn thao tác: 0

BÀI 3: Mô phỏng quá trình thực thi chương trình (Function Call Stack)
Gọi hàm: Main(args) ; Trả về: OS
Gọi hàm: TinhTong(5, 10) ; Trả về: Dòng 12 Main
Gọi hàm: KiemTra(5) ; Trả về: Dòng 5 TinhTong
Kết thúc: KiemTra -> Quay về Dòng 5 TinhTong
Kết thúc: TinhTong -> Quay về Dòng 12 Main
Kết thúc: Main -> Quay về OS

BÀI 4: Mô phỏng hệ thống in ấn - FIFO

HỆ THỐNG IN ẤN
1. Thêm yêu cầu in (Enqueue)
2. Xử lý yêu cầu in (Dequeue)
3. Hiển thị hàng đợi in
0. Thoát
Chọn thao tác: 1
Nhập tên tài liệu cần in: DSA
Đã thêm yêu cầu in vào hàng đợi!

HỆ THỐNG IN ẤN
1. Thêm yêu cầu in (Enqueue)
2. Xử lý yêu cầu in (Dequeue)
3. Hiển thị hàng đợi in
0. Thoát
Chọn thao tác: 1
Nhập tên tài liệu cần in: C#
Đã thêm yêu cầu in vào hàng đợi!

HỆ THỐNG IN ẤN
1. Thêm yêu cầu in (Enqueue)
2. Xử lý yêu cầu in (Dequeue)
3. Hiển thị hàng đợi in
0. Thoát
Chọn thao tác: 2
Đang xử lý in tài liệu: DSA

HỆ THỐNG IN ẤN
1. Thêm yêu cầu in (Enqueue)
2. Xử lý yêu cầu in (Dequeue)
3. Hiển thị hàng đợi in
0. Thoát
Chọn thao tác: 2
Đang xử lý in tài liệu: C#

HỆ THỐNG IN ẤN
1. Thêm yêu cầu in (Enqueue)
2. Xử lý yêu cầu in (Dequeue)
3. Hiển thị hàng đợi in
0. Thoát
Chọn thao tác: 3
Hàng đợi in đang rỗng

HỆ THỐNG IN ẤN
1. Thêm yêu cầu in (Enqueue)
2. Xử lý yêu cầu in (Dequeue)
3. Hiển thị hàng đợi in
0. Thoát
Chọn thao tác: 0

BÀI 5: Mô phỏng đường truyền dữ liệu

ĐƯỜNG TRUYỀN DỮ LIỆU
1. Gửi gói tin (Enqueue)
2. Xử lý gói tin (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 1
Nhập nội dung gói tin: ABCDE
Đã gửi gói tin vào hàng đợi

ĐƯỜNG TRUYỀN DỮ LIỆU
1. Gửi gói tin (Enqueue)
2. Xử lý gói tin (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 1
Nhập nội dung gói tin: 12345
Đã gửi gói tin vào hàng đợi

ĐƯỜNG TRUYỀN DỮ LIỆU
1. Gửi gói tin (Enqueue)
2. Xử lý gói tin (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 3
Các gói tin đang chờ:
-> ABCDE
-> 12345

ĐƯỜNG TRUYỀN DỮ LIỆU
1. Gửi gói tin (Enqueue)
2. Xử lý gói tin (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 2
Đang xử lý gói tin: ABCDE

ĐƯỜNG TRUYỀN DỮ LIỆU
1. Gửi gói tin (Enqueue)
2. Xử lý gói tin (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 2
Đang xử lý gói tin: 12345

ĐƯỜNG TRUYỀN DỮ LIỆU
1. Gửi gói tin (Enqueue)
2. Xử lý gói tin (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 3
Hàng đợi dữ liệu đang rỗng

ĐƯỜNG TRUYỀN DỮ LIỆU
1. Gửi gói tin (Enqueue)
2. Xử lý gói tin (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 0

BÀI 6: Mô phỏng quản lý hàng đợi khách hàng

--- QUẢN LÝ HÀNG ĐỢI KHÁCH HÀNG ---
1. Thêm khách hàng (Enqueue)
2. Phục vụ khách hàng (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 1
Nhập tên khách hàng: NPH
Nhập thời gian đến: 14
Nhập loại dịch vụ: A
Đã thêm khách hàng vào hàng đợi!

--- QUẢN LÝ HÀNG ĐỢI KHÁCH HÀNG ---
1. Thêm khách hàng (Enqueue)
2. Phục vụ khách hàng (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 2

Đang phục vụ khách hàng:
Tên: NPH
Thời gian đến: 14
Loại dịch vụ: A

--- QUẢN LÝ HÀNG ĐỢI KHÁCH HÀNG ---
1. Thêm khách hàng (Enqueue)
2. Phục vụ khách hàng (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 3
Hàng đợi khách hàng đang rỗng!

--- QUẢN LÝ HÀNG ĐỢI KHÁCH HÀNG ---
1. Thêm khách hàng (Enqueue)
2. Phục vụ khách hàng (Dequeue)
3. Hiển thị hàng đợi
0. Thoát
Chọn thao tác: 0
```
