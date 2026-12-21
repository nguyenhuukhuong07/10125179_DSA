using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("BUỔI 03: STACK và QUEUE");

        Console.WriteLine("\nBÀI 1: Kiểm tra tính đúng đắn của biểu thức toán học");
        Bai1();

        Console.WriteLine("\nBÀI 2: Mô phỏng lịch sử trình duyệt web");
        Bai2();

        Console.WriteLine("\nBÀI 3: Mô phỏng quá trình thực thi chương trình (Function Call Stack)");
        Bai3();

        Console.WriteLine("\nBÀI 4: Mô phỏng hệ thống in ấn - FIFO");
        Bai4();

        Console.WriteLine("\nBÀI 5: Mô phỏng đường truyền dữ liệu");
        Bai5();

        Console.WriteLine("\nBÀI 6: Mô phỏng quản lý hàng đợi khách hàng");
        Bai6();
    }
    class KhachHang
    {
        public string Ten;
        public string ThoiGianDen;
        public string LoaiDichVu;

        public KhachHang(string ten, string thoiGianDen, string loaiDichVu)
        {
            Ten = ten;
            ThoiGianDen = thoiGianDen;
            LoaiDichVu = loaiDichVu;
        }
    }
    static void Bai1()
    {
        Console.Write("Nhập biểu thức cần kiểm tra: ");
        string bieuthuc = Console.ReadLine();

        Stack<char> nganXep = new Stack<char>();
        bool hopLe = true;

        for (int i = 0; i < bieuthuc.Length; i++)
        {
            char kiTu = bieuthuc[i];
            //TH1: ngoặc mở -> đẩy vào stack
            if (kiTu == '(' || kiTu == '[' || kiTu == '{') 
                nganXep.Push(kiTu);
            else if (kiTu == ')' || kiTu == ']' || kiTu == '}')
            {
                if (nganXep.Count == 0)
                {
                    hopLe = false;
                    break;
                }

                char ngoacMo = nganXep.Pop();

                if (kiTu == ')' && ngoacMo != '(') hopLe = false;
                if (kiTu == ']' && ngoacMo != '[') hopLe = false;
                if (kiTu == '}' && ngoacMo != '{') hopLe = false;

                if (hopLe == false) break;
            }
        }

        if (hopLe == true && nganXep.Count == 0) Console.WriteLine("Biểu thức hợp lệ!");
        else Console.WriteLine("Biểu thức không hợp lệ!");

        Console.ReadKey();
    }

    static void Bai2()
    {
        //tạo 2 stack Back và Forward + biến lưu trang hiện tại
        Stack<string> Back = new Stack<string>();
        Stack<string> Forward = new Stack<string>();
        string trangHienTai = "Trang hiện tại";

        while (true)
        {
            Console.WriteLine("- Trang đang xem: "+trangHienTai);
            Console.WriteLine($"- Lịch sử Back: {Back.Count} ; Lịch sử Forward: {Forward.Count}");
            Console.WriteLine("1. Truy cập trang web mới");
            Console.WriteLine("2. Quay lại (Back)");
            Console.WriteLine("3. Chuyển tiếp (Forward)");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn thao tác: ");

            int chon = int.Parse(Console.ReadLine());

            if (chon == 1)
            {
                //truy cập 1 trang mới -> đẩy trang hiện tại vào stack "Back" + xóa sạch stack "Forward"
                Console.Write("Nhập địa chỉ trang web mới: ");
                string trangMoi = Console.ReadLine();

                Back.Push(trangHienTai);
                trangHienTai = trangMoi;
                Forward.Clear();
            }
            else if (chon == 2)
            {
                //nhấn Back -> đẩy trang hiện tại vào stack "Forward" + lấy trang từ stack "Back" ra để hiển thị
                if (Back.Count == 0)
                {
                    Console.WriteLine("Không có trang nào phía trước để quay lại");
                }
                else
                {
                    Forward.Push(trangHienTai);
                    trangHienTai = Back.Pop();
                }
            }
            else if (chon == 3)
            {
                //nhấn Forward -> đẩy trang hiện tại vào stack "Back" + lấy trang từ stack "Forward" ra để hiển thị
                if (Forward.Count == 0)
                {
                    Console.WriteLine("Không có trang nào để chuyển tiếp");
                }
                else
                {
                    Back.Push(trangHienTai);
                    trangHienTai = Forward.Pop();
                }
            }
            else if (chon == 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Lựa chọn không hợp lệ! Chọn lại!");
            }
        }
        Console.ReadKey();
    }

    static void Bai3()
    {
        Stack<(string TenHam, string ThamSo, string DiaChiTraVe)> callStack = new Stack<(string TenHam, string ThamSo, string DiaChiTraVe)>();
        void GoiHam(string tenHam, string thamSo, string diaChiTraVe)
        {
            callStack.Push((tenHam, thamSo, diaChiTraVe));
            Console.WriteLine($"Gọi hàm: {tenHam}({thamSo}) ; Trả về: {diaChiTraVe}");
        }
        void TraVeTuHam()
        {
            if (callStack.Count > 0)
            {
                var hamXong = callStack.Pop();
                Console.WriteLine($"Kết thúc: {hamXong.TenHam} -> Quay về {hamXong.DiaChiTraVe}");
            }
        }
        GoiHam("Main", "args", "OS");
        GoiHam("TinhTong", "5, 10", "Dòng 12 Main");
        GoiHam("KiemTra", "5", "Dòng 5 TinhTong");

        TraVeTuHam();
        TraVeTuHam();
        TraVeTuHam();
    }
    static void Bai4()
    {
        Queue<string> hangDoiIn = new Queue<string>();

        while (true)
        {
            Console.WriteLine("\nHỆ THỐNG IN ẤN");
            Console.WriteLine("1. Thêm yêu cầu in (Enqueue)");
            Console.WriteLine("2. Xử lý yêu cầu in (Dequeue)");
            Console.WriteLine("3. Hiển thị hàng đợi in");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn thao tác: ");

            int chon = int.Parse(Console.ReadLine());

            if (chon == 1)
            {
                Console.Write("Nhập tên tài liệu cần in: ");
                string taiLieu = Console.ReadLine();

                hangDoiIn.Enqueue(taiLieu);

                Console.WriteLine("Đã thêm yêu cầu in vào hàng đợi!");
            }
            else if (chon == 2)
            {
                if (hangDoiIn.Count == 0)
                {
                    Console.WriteLine("Hàng đợi in đang rỗng");
                }
                else
                {
                    string taiLieu = hangDoiIn.Dequeue();

                    Console.WriteLine("Đang xử lý in tài liệu: " + taiLieu);
                }
            }
            else if (chon == 3)
            {
                if (hangDoiIn.Count == 0)
                {
                    Console.WriteLine("Hàng đợi in đang rỗng");
                }
                else
                {
                    Console.WriteLine("Danh sách tài liệu chờ in:");

                    foreach (string taiLieu in hangDoiIn)
                    {
                        Console.WriteLine("-> " + taiLieu);
                    }
                }
            }
            else if (chon == 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Lựa chọn không hợp lệ");
            }
        }
    }
    static void Bai5()
    {
        Queue<string> hangDoiDuLieu = new Queue<string>();

        while (true)
        {
            Console.WriteLine("\nĐƯỜNG TRUYỀN DỮ LIỆU");
            Console.WriteLine("1. Gửi gói tin (Enqueue)");
            Console.WriteLine("2. Xử lý gói tin (Dequeue)");
            Console.WriteLine("3. Hiển thị hàng đợi");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn thao tác: ");

            int chon = int.Parse(Console.ReadLine());

            if (chon == 1)
            {
                Console.Write("Nhập nội dung gói tin: ");
                string goiTin = Console.ReadLine();

                hangDoiDuLieu.Enqueue(goiTin);

                Console.WriteLine("Đã gửi gói tin vào hàng đợi");
            }
            else if (chon == 2)
            {
                if (hangDoiDuLieu.Count == 0)
                {
                    Console.WriteLine("Không có gói tin để xử lý");
                }
                else
                {
                    string goiTin = hangDoiDuLieu.Dequeue();

                    Console.WriteLine("Đang xử lý gói tin: " + goiTin);
                }
            }
            else if (chon == 3)
            {
                if (hangDoiDuLieu.Count == 0)
                {
                    Console.WriteLine("Hàng đợi dữ liệu đang rỗng");
                }
                else
                {
                    Console.WriteLine("Các gói tin đang chờ:");

                    foreach (string goiTin in hangDoiDuLieu)
                    {
                        Console.WriteLine("-> " + goiTin);
                    }
                }
            }
            else if (chon == 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Lựa chọn không hợp lệ");
            }
        }
    }
    static void Bai6()
    {
        Queue<KhachHang> hangDoi = new Queue<KhachHang>();

        while (true)
        {
            Console.WriteLine("\n--- QUẢN LÝ HÀNG ĐỢI KHÁCH HÀNG ---");
            Console.WriteLine("1. Thêm khách hàng (Enqueue)");
            Console.WriteLine("2. Phục vụ khách hàng (Dequeue)");
            Console.WriteLine("3. Hiển thị hàng đợi");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn thao tác: ");

            int chon = int.Parse(Console.ReadLine());

            if (chon == 1)
            {
                Console.Write("Nhập tên khách hàng: ");
                string ten = Console.ReadLine();

                Console.Write("Nhập thời gian đến: ");
                string thoiGian = Console.ReadLine();

                Console.Write("Nhập loại dịch vụ: ");
                string dichVu = Console.ReadLine();

                KhachHang kh = new KhachHang(ten, thoiGian, dichVu);

                hangDoi.Enqueue(kh);

                Console.WriteLine("Đã thêm khách hàng vào hàng đợi!");
            }
            else if (chon == 2)
            {
                if (hangDoi.Count == 0)
                {
                    Console.WriteLine("Không có khách hàng đang chờ!");
                }
                else
                {
                    KhachHang kh = hangDoi.Dequeue();

                    Console.WriteLine("\nĐang phục vụ khách hàng:");
                    Console.WriteLine("Tên: " + kh.Ten);
                    Console.WriteLine("Thời gian đến: " + kh.ThoiGianDen);
                    Console.WriteLine("Loại dịch vụ: " + kh.LoaiDichVu);
                }
            }
            else if (chon == 3)
            {
                if (hangDoi.Count == 0)
                {
                    Console.WriteLine("Hàng đợi khách hàng đang rỗng!");
                }
                else
                {
                    Console.WriteLine("\nDANH SÁCH KHÁCH HÀNG ĐANG CHỜ:");

                    foreach (KhachHang kh in hangDoi)
                    {
                        Console.WriteLine("-------------------------");
                        Console.WriteLine("Tên: " + kh.Ten);
                        Console.WriteLine("Thời gian đến: " + kh.ThoiGianDen);
                        Console.WriteLine("Loại dịch vụ: " + kh.LoaiDichVu);
                    }

                    Console.WriteLine("-------------------------");
                    Console.WriteLine("Tổng số khách hàng đang chờ: " + hangDoi.Count);
                }
            }
            else if (chon == 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
    }
}
