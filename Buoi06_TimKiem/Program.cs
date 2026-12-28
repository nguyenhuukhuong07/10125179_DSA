
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("BUỔI 06: TÌM KIẾM");

        Console.WriteLine("\nBÀI 1: QUẢN LÝ DANH BẠ");
        Bai1();

        Console.WriteLine("\nBÀI 2: QUẢN LÝ SINH VIÊN BẰNG CÂY BST");
        Bai2();

        Console.ReadKey();
    }

    static void Bai1()
    {
        List<NguoiDung> DanhSach = new List<NguoiDung>();

        while (true)
        {
            Console.WriteLine("\nQUẢN LÝ DANH BẠ");
            Console.WriteLine("1. Nhập danh sách người dùng");
            Console.WriteLine("2. Tìm kiếm tuần tự");
            Console.WriteLine("3. Sắp xếp danh sách theo tên");
            Console.WriteLine("4. Tìm kiếm nhị phân");
            Console.WriteLine("5. Thêm người dùng");
            Console.WriteLine("6. Xóa người dùng");
            Console.WriteLine("7. Hiển thị danh sách");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng: ");

            int chon = int.Parse(Console.ReadLine());

            if (chon == 1)
            {
                Console.Write("Nhập số lượng người dùng: ");
                int n = int.Parse(Console.ReadLine());

                for (int i = 0; i < n; i++)
                {
                    NguoiDung nguoi = new NguoiDung();

                    Console.Write("Nhập tên: ");
                    nguoi.Ten = Console.ReadLine();

                    Console.Write("Nhập số điện thoại: ");
                    nguoi.SoDienThoai = Console.ReadLine();

                    DanhSach.Add(nguoi);
                }
            }
            else if (chon == 2)
            {
                Console.Write("Nhập tên hoặc số điện thoại cần tìm: ");
                string tim = Console.ReadLine();

                bool timThay = false;

                for (int i = 0; i < DanhSach.Count; i++)
                {
                    if (DanhSach[i].Ten.Equals(tim, StringComparison.OrdinalIgnoreCase)
                        || DanhSach[i].SoDienThoai == tim)
                    {
                        Console.WriteLine("Tên: " + DanhSach[i].Ten);
                        Console.WriteLine("Số điện thoại: " + DanhSach[i].SoDienThoai);
                        timThay = true;
                    }
                }

                if (timThay == false)
                    Console.WriteLine("Không tìm thấy người dùng!");
            }
            else if (chon == 3)
            {
                for (int i = 0; i < DanhSach.Count - 1; i++)
                {
                    for (int j = i + 1; j < DanhSach.Count; j++)
                    {
                        if (string.Compare(DanhSach[i].Ten, DanhSach[j].Ten, true) > 0)
                        {
                            NguoiDung tam = DanhSach[i];
                            DanhSach[i] = DanhSach[j];
                            DanhSach[j] = tam;
                        }
                    }
                }

                Console.WriteLine("Đã sắp xếp danh sách theo tên!");
            }
            else if (chon == 4)
            {
                Console.Write("Nhập tên người dùng cần tìm: ");
                string tim = Console.ReadLine();

                int dau = 0;
                int cuoi = DanhSach.Count - 1;
                bool timThay = false;

                while (dau <= cuoi)
                {
                    int giua = (dau + cuoi) / 2;

                    int soSanh = string.Compare(DanhSach[giua].Ten, tim, true);

                    if (soSanh == 0)
                    {
                        Console.WriteLine("Tên: " + DanhSach[giua].Ten);
                        Console.WriteLine("Số điện thoại: " + DanhSach[giua].SoDienThoai);
                        timThay = true;
                        break;
                    }
                    else if (soSanh < 0)
                    {
                        dau = giua + 1;
                    }
                    else
                    {
                        cuoi = giua - 1;
                    }
                }

                if (timThay == false)
                    Console.WriteLine("Không tìm thấy người dùng!");
            }
            else if (chon == 5)
            {
                NguoiDung nguoi = new NguoiDung();

                Console.Write("Nhập tên người dùng: ");
                nguoi.Ten = Console.ReadLine();

                Console.Write("Nhập số điện thoại: ");
                nguoi.SoDienThoai = Console.ReadLine();

                DanhSach.Add(nguoi);

                Console.WriteLine("Thêm người dùng thành công!");
            }
            else if (chon == 6)
            {
                Console.Write("Nhập số điện thoại người dùng cần xóa: ");
                string xoa = Console.ReadLine();

                bool timThay = false;

                for (int i = 0; i < DanhSach.Count; i++)
                {
                    if (DanhSach[i].SoDienThoai == xoa)
                    {
                        DanhSach.RemoveAt(i);
                        timThay = true;
                        Console.WriteLine("Đã xóa người dùng!");
                        break;
                    }
                }

                if (timThay == false)
                    Console.WriteLine("Không tìm thấy người dùng!");
            }
            else if (chon == 7)
            {
                Console.WriteLine("\nDANH SÁCH NGƯỜI DÙNG");

                for (int i = 0; i < DanhSach.Count; i++)
                {
                    Console.WriteLine("Tên: " + DanhSach[i].Ten);
                    Console.WriteLine("Số điện thoại: " + DanhSach[i].SoDienThoai);
                    Console.WriteLine("--------------------");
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

    class NguoiDung
    {
        public string Ten;
        public string SoDienThoai;
    }

    static void Bai2()
    {
        Nut goc = null;

        while (true)
        {
            Console.WriteLine("\nQUẢN LÝ SINH VIÊN BẰNG CÂY BST");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Tìm kiếm sinh viên");
            Console.WriteLine("3. Xóa sinh viên");
            Console.WriteLine("4. Hiển thị danh sách sinh viên");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng: ");

            int chon = int.Parse(Console.ReadLine());

            if (chon == 1)
            {
                SinhVien sv = new SinhVien();

                Console.Write("Nhập mã sinh viên: ");
                sv.MaSV = int.Parse(Console.ReadLine());

                Console.Write("Nhập tên sinh viên: ");
                sv.TenSV = Console.ReadLine();

                Console.Write("Nhập điểm trung bình: ");
                sv.DiemTB = double.Parse(Console.ReadLine());

                goc = ThemSinhVien(goc, sv);
            }
            else if (chon == 2)
            {
                Console.Write("Nhập mã sinh viên cần tìm: ");
                int ma = int.Parse(Console.ReadLine());

                Nut ketQua = TimSinhVien(goc, ma);

                if (ketQua != null)
                {
                    Console.WriteLine("Mã sinh viên: " + ketQua.SV.MaSV);
                    Console.WriteLine("Tên sinh viên: " + ketQua.SV.TenSV);
                    Console.WriteLine("Điểm trung bình: " + ketQua.SV.DiemTB);
                }
                else
                {
                    Console.WriteLine("Không tìm thấy sinh viên!");
                }
            }
            else if (chon == 3)
            {
                Console.Write("Nhập mã sinh viên cần xóa: ");
                int ma = int.Parse(Console.ReadLine());

                goc = XoaSinhVien(goc, ma);
            }
            else if (chon == 4)
            {
                Console.WriteLine("\nDANH SÁCH SINH VIÊN THEO MÃ TĂNG DẦN:");
                DuyetCay(goc);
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

    class SinhVien
    {
        public int MaSV;
        public string TenSV;
        public double DiemTB;
    }

    class Nut
    {
        public SinhVien SV;
        public Nut Trai;
        public Nut Phai;
    }

    static Nut ThemSinhVien(Nut goc, SinhVien sv)
    {
        if (goc == null)
        {
            Nut nutMoi = new Nut();
            nutMoi.SV = sv;
            nutMoi.Trai = null;
            nutMoi.Phai = null;

            return nutMoi;
        }

        if (sv.MaSV < goc.SV.MaSV)
        {
            goc.Trai = ThemSinhVien(goc.Trai, sv);
        }
        else if (sv.MaSV > goc.SV.MaSV)
        {
            goc.Phai = ThemSinhVien(goc.Phai, sv);
        }
        else
        {
            Console.WriteLine("Mã sinh viên đã tồn tại!");
        }

        return goc;
    }

    static Nut TimSinhVien(Nut goc, int ma)
    {
        if (goc == null || goc.SV.MaSV == ma)
            return goc;

        if (ma < goc.SV.MaSV)
            return TimSinhVien(goc.Trai, ma);
        else
            return TimSinhVien(goc.Phai, ma);
    }

    static Nut XoaSinhVien(Nut goc, int ma)
    {
        if (goc == null)
        {
            Console.WriteLine("Không tìm thấy sinh viên!");
            return null;
        }

        if (ma < goc.SV.MaSV)
        {
            goc.Trai = XoaSinhVien(goc.Trai, ma);
        }
        else if (ma > goc.SV.MaSV)
        {
            goc.Phai = XoaSinhVien(goc.Phai, ma);
        }
        else
        {
            if (goc.Trai == null)
            {
                Console.WriteLine("Đã xóa sinh viên!");
                return goc.Phai;
            }
            else if (goc.Phai == null)
            {
                Console.WriteLine("Đã xóa sinh viên!");
                return goc.Trai;
            }

            Nut nutThayThe = goc.Phai;

            while (nutThayThe.Trai != null)
            {
                nutThayThe = nutThayThe.Trai;
            }

            goc.SV = nutThayThe.SV;
            goc.Phai = XoaNutThayThe(goc.Phai, nutThayThe.SV.MaSV);

            Console.WriteLine("Đã xóa sinh viên!");
        }

        return goc;
    }

    static Nut XoaNutThayThe(Nut goc, int ma)
    {
        if (goc == null)
            return null;

        if (ma < goc.SV.MaSV)
            goc.Trai = XoaNutThayThe(goc.Trai, ma);
        else if (ma > goc.SV.MaSV)
            goc.Phai = XoaNutThayThe(goc.Phai, ma);
        else
        {
            if (goc.Trai == null)
                return goc.Phai;

            if (goc.Phai == null)
                return goc.Trai;
        }

        return goc;
    }

    static void DuyetCay(Nut goc)
    {
        if (goc != null)
        {
            DuyetCay(goc.Trai);

            Console.WriteLine("Mã sinh viên: " + goc.SV.MaSV);
            Console.WriteLine("Tên sinh viên: " + goc.SV.TenSV);
            Console.WriteLine("Điểm trung bình: " + goc.SV.DiemTB);
            Console.WriteLine("--------------------");

            DuyetCay(goc.Phai);
        }
    }
}
