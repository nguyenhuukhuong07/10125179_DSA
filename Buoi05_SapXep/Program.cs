
using System;
class SinhVien
{
    public string MaSV;
    public string HoTen;
    public double Diem1;
    public double Diem2;
    public double Diem3;
    public double DiemTB;

    public SinhVien(string ma, string ten, double d1, double d2, double d3)
    {
        MaSV = ma;
        HoTen = ten;
        Diem1 = d1;
        Diem2 = d2;
        Diem3 = d3;

        DiemTB = (d1 + d2 + d3) / 3;
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Buổi 05: Sắp xếp");

        Console.WriteLine("\nBÀI 1: Sắp xếp điểm trung bình sinh viên");
        Bai1();

        Console.WriteLine("\nBÀI 2: Sắp xếp theo họ tên sinh viên");
        Bai2();

        Console.ReadKey();
    }

    static SinhVien[] NhapDanhSach(int n)
    {
        SinhVien[] ds = new SinhVien[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("\nNhập sinh viên thứ " + (i + 1));

            Console.Write("Mã sinh viên: ");
            string ma = Console.ReadLine();

            Console.Write("Họ tên: ");
            string ten = Console.ReadLine();

            Console.Write("Điểm môn 1: ");
            double d1 = double.Parse(Console.ReadLine());

            Console.Write("Điểm môn 2: ");
            double d2 = double.Parse(Console.ReadLine());

            Console.Write("Điểm môn 3: ");
            double d3 = double.Parse(Console.ReadLine());

            ds[i] = new SinhVien(ma, ten, d1, d2, d3);
        }

        return ds;
    }

    static void HienThi(SinhVien[] ds)
    {
        Console.WriteLine("\n{0,-12}{1,-25}{2,-10}",
            "Mã SV", "Họ tên", "Điểm TB");

        for (int i = 0; i < ds.Length; i++)
        {
            Console.WriteLine("{0,-12}{1,-25}{2,-10:F2}",
                ds[i].MaSV,
                ds[i].HoTen,
                ds[i].DiemTB);
        }
    }

    static void Bai1()
    {
        Console.Write("Nhập số lượng sinh viên: ");
        int n = int.Parse(Console.ReadLine());

        SinhVien[] ds = NhapDanhSach(n);
        for (int i = 0; i < ds.Length - 1; i++)
        {
            int max = i;

            for (int j = i + 1; j < ds.Length; j++)
            {
                if (ds[j].DiemTB > ds[max].DiemTB)
                {
                    max = j;
                }
            }

            if (max != i)
            {
                SinhVien tam = ds[i];
                ds[i] = ds[max];
                ds[max] = tam;
            }
        }

        Console.WriteLine("\nDanh sách sinh viên sau khi sắp xếp điểm TB giảm dần:");
        HienThi(ds);
    }

    static void Bai2()
    {
        Console.Write("Nhập số lượng sinh viên: ");
        int n = int.Parse(Console.ReadLine());

        SinhVien[] ds = NhapDanhSach(n);

        //Selection sort theo họ tên
        for (int i = 0; i < ds.Length - 1; i++)
        {
            int min = i;

            for (int j = i + 1; j < ds.Length; j++)
            {
                if (ds[j].HoTen.CompareTo(ds[min].HoTen) < 0)
                {
                    min = j;
                }
            }

            if (min != i)
            {
                SinhVien tam = ds[i];
                ds[i] = ds[min];
                ds[min] = tam;
            }
        }

        Console.WriteLine("\nDanh sách sinh viên sau khi sắp xếp theo họ tên:");
        HienThi(ds);
    }
}
