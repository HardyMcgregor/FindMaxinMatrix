using System;

class Program
{
    static void Main(string[] args)
    {
        // ===== Bước 1: Ma trận có sẵn =====
        double[,] matrix1 =
        {
            { 1.5, 2.3, 3.7 },
            { 9.2, 4.6, 5.1 },
            { 7.8, 8.0, 6.9 }
        };

        Console.WriteLine("Ma trận có sẵn:");
        PrintMatrix(matrix1);
        FindMaxInMatrix(matrix1);

        // ===== Bước 2: Nhập ma trận từ bàn phím =====
        Console.Write("\nNhập số hàng: ");
        int rows = Convert.ToInt32(Console.ReadLine());
        Console.Write("Nhập số cột: ");
        int cols = Convert.ToInt32(Console.ReadLine());

        double[,] matrix2 = new double[rows, cols];

        // Nhập giá trị cho ma trận
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"Nhập phần tử [{i},{j}]: ");
                matrix2[i, j] = Convert.ToDouble(Console.ReadLine());
            }
        }

        Console.WriteLine("\nMa trận vừa nhập:");
        PrintMatrix(matrix2);
        FindMaxInMatrix(matrix2);
    }

    // Hàm tìm phần tử lớn nhất trong ma trận
    static void FindMaxInMatrix(double[,] matrix)
    {
        double max = matrix[0, 0];
        int maxRow = 0;
        int maxCol = 0;

        for (int i = 0; i < matrix.GetLength(0); i++) // số hàng
        {
            for (int j = 0; j < matrix.GetLength(1); j++) // số cột
            {
                if (matrix[i, j] > max)
                {
                    max = matrix[i, j];
                    maxRow = i;
                    maxCol = j;
                }
            }
        }

        Console.WriteLine($"\nGiá trị lớn nhất: {max} tại tọa độ [{maxRow}, {maxCol}]");
    }

    // Hàm in ma trận
    static void PrintMatrix(double[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}
