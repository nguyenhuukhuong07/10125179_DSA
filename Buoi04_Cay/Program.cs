using System;
class Node
{
    public int Data;
    public Node Left;
    public Node Right;

    public Node(int data)
    {
        Data = data;
        Left = null;
        Right = null;
    }
}

class Program
{
    static Node goc = TaoCay();

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("BUỔI 06: CÂY");

        Console.WriteLine("\nBÀI 1: Đếm số nút trên cây nhị phân");
        Bai1();

        Console.WriteLine("\nBÀI 2: Tính tổng giá trị các nút");
        Bai2();

        Console.WriteLine("\nBÀI 3: Hiển thị giá trị các nút");
        Bai3();

        Console.WriteLine("\nBÀI 4: Hiển thị các nút có giá trị chẵn");
        Bai4();

        Console.WriteLine("\nBÀI 5: Đếm số nút có giá trị chẵn");
        Bai5();

        Console.WriteLine("\nBÀI 6: Đếm số con của một nút");
        Bai6();

        Console.WriteLine("\nBÀI 7: Hiển thị cây con trái");
        Bai7();

        Console.WriteLine("\nBÀI 8: Duyệt cây nhị phân theo các thứ tự");
        Bai8();

        Console.ReadKey();
    }

    static Node TaoCay()
    {
        Node goc = new Node(10);

        goc.Left = new Node(5);
        goc.Right = new Node(15);

        goc.Left.Left = new Node(2);
        goc.Left.Right = new Node(7);

        goc.Right.Left = new Node(12);
        goc.Right.Right = new Node(20);

        return goc;
    }

    static int DemSoNut(Node p)
    {
        if (p == null)
            return 0;

        return 1 + DemSoNut(p.Left) + DemSoNut(p.Right);
    }

    static void Bai1()
    {
        int ketQua = DemSoNut(goc);

        Console.WriteLine("Số nút trên cây: " + ketQua);
    }

    static int TinhTong(Node p)
    {
        if (p == null)
            return 0;

        return p.Data + TinhTong(p.Left) + TinhTong(p.Right);
    }

    static void Bai2()
    {
        int tong = TinhTong(goc);

        Console.WriteLine("Tổng giá trị các nút: " + tong);
    }

    static void HienThi(Node p)
    {
        if (p == null)
            return;

        Console.Write(p.Data + " ");

        HienThi(p.Left);
        HienThi(p.Right);
    }

    static void Bai3()
    {
        Console.Write("Giá trị các nút trên cây: ");

        HienThi(goc);

        Console.WriteLine();
    }

    static void HienThiNutChan(Node p)
    {
        if (p == null)
            return;

        if (p.Data % 2 == 0)
            Console.Write(p.Data + " ");

        HienThiNutChan(p.Left);
        HienThiNutChan(p.Right);
    }

    static void Bai4()
    {
        Console.Write("Các nút có giá trị chẵn: ");

        HienThiNutChan(goc);

        Console.WriteLine();
    }

    static int DemNutChan(Node p)
    {
        if (p == null)
            return 0;

        int dem = 0;

        if (p.Data % 2 == 0)
            dem = 1;

        return dem + DemNutChan(p.Left) + DemNutChan(p.Right);
    }

    static void Bai5()
    {
        int ketQua = DemNutChan(goc);

        Console.WriteLine("Số nút có giá trị chẵn: " + ketQua);
    }

    static Node TimNut(Node p, int x)
    {
        if (p == null)
            return null;

        if (p.Data == x)
            return p;

        Node ketQua = TimNut(p.Left, x);

        if (ketQua != null)
            return ketQua;

        return TimNut(p.Right, x);
    }

    static void Bai6()
    {
        Console.Write("Nhập giá trị nút cần kiểm tra: ");
        int x = int.Parse(Console.ReadLine());

        Node p = TimNut(goc, x);

        if (p == null)
        {
            Console.WriteLine("Không tìm thấy nút có giá trị " + x);
        }
        else
        {
            int dem = 0;

            if (p.Left != null)
                dem++;

            if (p.Right != null)
                dem++;

            Console.WriteLine("Số con của nút " + x + " là: " + dem);
        }
    }

    static void Bai7()
    {
        if (goc.Left == null)
        {
            Console.WriteLine("Cây không có cây con trái!");
        }
        else
        {
            Console.Write("Các nút trên cây con trái: ");

            HienThi(goc.Left);

            Console.WriteLine();
        }
    }

    //Duyệt trước (N - L - R)
    static void DuyetTruoc(Node p)
    {
        if (p == null)
            return;

        Console.Write(p.Data + " ");

        DuyetTruoc(p.Left);
        DuyetTruoc(p.Right);
    }

    // Duyệt giữa (L - N - R)
    static void DuyetGiua(Node p)
    {
        if (p == null)
            return;

        DuyetGiua(p.Left);

        Console.Write(p.Data + " ");

        DuyetGiua(p.Right);
    }

    // Duyệt sau (L - R - N)
    static void DuyetSau(Node p)
    {
        if (p == null)
            return;

        DuyetSau(p.Left);
        DuyetSau(p.Right);

        Console.Write(p.Data + " ");
    }

    static void Bai8()
    {
        Console.Write("Duyệt trước (NLR): ");
        DuyetTruoc(goc);

        Console.WriteLine();

        Console.Write("Duyệt giữa (LNR): ");
        DuyetGiua(goc);

        Console.WriteLine();

        Console.Write("Duyệt sau (LRN): ");
        DuyetSau(goc);

        Console.WriteLine();
    }
}
