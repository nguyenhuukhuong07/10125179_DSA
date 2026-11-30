# Sắp xếp mảng
- Cho một mảng các số nguyên nums, sắp xếp mảng theo thứ tự tăng dần và trả về kết quả
1. Xác định Input/Output
- Input: Một mảng số nguyên nums chưa được sắp xếp (độ dài từ 1 đến 5.10^4 phần tử, giá trị từ -5.10^4 đến 5.10^4)
- Output: Mảng nums đã được sắp xếp theo thứ tự tăng dần
2. Xác định giải thuật
- Giải thuật sử dụng: Bubble Sort
- Lý do: Dễ hiểu, dễ cài đặt bằng cách dùng 2 vòng lặp for lồng nhau
- Ý tưởng: Tìm giá trị lớn nhất, đẩy về cuối, mảng giảm đi 1 phần tử
3. Xác định mã giả
  BubbleSort(a, n)\\
    lặp với i từ 0 đến n - 2\\
      đổi <- sai\\
      lặp với j từ 0 đến n - 2 - i\\
        nếu a[j] > a[j + 1] thì\\
          đổi a[j] <-> a[j + 1]\\
          đổi <- đúng\\
      nếu không đổi thì đúng\\
4. Viết demo cho array ít nhất 5 phần tử
  Mảng 5 phần tử nums = [4, 2, 7, 1, 3]\\
- Lượt 1 (i = 0):
  4 > 2 -> Đổi: [2, 4, 7, 1, 3]\\
  4 < 7 -> Giữ nguyên\\
  7 > 1 -> Đổi: [2, 4, 1, 7, 3]\\
  7 > 3 -> Đổi: [2, 4, 1, 3, 7] -> Chốt 7 ở cuối\\
- Lượt 2 (i = 1):
  2 < 4 -> Giữ nguyên\\
  4 > 1 -> Đổi: [2, 1, 4, 3, 7]\\
  4 > 3 -> Đổi: [2, 1, 3, 4, 7] -> Chốt 4, 7 ở cuối\\
- Lượt 3 (i = 2):
  2 > 1 -> Đổi: [1, 2, 3, 4, 7]\\
  2 < 3 -> Giữ nguyên: [1, 2, 3, 4, 7] -> Chốt 3, 4, 7 ở cuối\\
- Lượt 4 (i = 3):
  1 < 2 -> Giữ nguyên -> Dừng\\
Kết quả cuối cùng: [1, 2, 3, 4, 7]\\
5. Viết mã chạy được
```csharp
  class BubbleSort {
    public int[] BubbleSort(int[] nums)
      {
        int n = nums.Length;
        for (int i = 0; i < n - 1; i++)
        {
          bool doi = false;
          for (int j = 0; j < n - 1 - i; j++)
          {
            if (nums[j] > nums[j + 1])
            {
              int tam = nums[j];
              nums[j] = nums[j + 1];
              nums[j + 1] = tam;
              doi = true;
            }
          }
          if (!doi) break;
        }
      }  
      return nums;
  }

  class Program {
    public static void Main() {
      BubbleSort a = new BubbleSort();
      int[] nums1 = {4, 2, 7, 1, 3};
      Console.WriteLine("Kết quả sau khi sắp xếp: " + string.Join(", ", a.BubbleSort(nums)));
    }
  }  
```
