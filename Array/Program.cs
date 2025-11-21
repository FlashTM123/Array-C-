// See https://aka.ms/new-console-template for more information

/*
 Nhap mang so thuc co n phan tu. Tinh max, min
Nhap mang so thuc co n phan tu. Sap xep mang theo thu tu tang dan
Nhap mang so nguyen co n phan tu. Hien thi cac phan tu co gia tri la so nguyen to
 */

// BAI 1: Tinh max, min

//int n;
//Console.Write("Nhap so phan tu cua mang: ");
//n = int.Parse(Console.ReadLine());

//double[] arr = new double[n];
//for (int i = 0; i < n; i++)
//{
//    Console.Write($"Nhap phan tu thu {i + 1}: ");
//    arr[i] = double.Parse(Console.ReadLine());
//}
//double max = arr[0];
//double min = arr[0];
//for (int i = 1; i < n; i++)
//{
//    if (arr[i] > max)
//    {
//        max = arr[i];
//    }
//    if (arr[i] < min)
//    {
//        min = arr[i];
//    }
//}
//Console.WriteLine($"Gia tri max trong mang la: {max}");
//Console.WriteLine($"Gia tri min trong mang la: {min}");

//BAI 2: Sap xep mang theo thu tu tang dan
int n;
Console.Write("Nhap so phan tu cua mang: ");
n = int.Parse(Console.ReadLine());
double[] arr = new double[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"Nhap phan tu thu {i + 1}: ");
    arr[i] = double.Parse(Console.ReadLine());
}
// Sap xep mang
for (int i = 0; i < n - 1; i++)
{
    for (int j = i + 1; j < n; j++)
    {
        if (arr[i] > arr[j])
        {
            double temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }
    }
}
Console.WriteLine("Mang sau khi sap xep theo thu tu tang dan la: ");
for (int i = 0; i < n; i++)
{
    Console.Write(arr[i] + " ");
}
Console.WriteLine();

// BAI 3: Hien thi cac phan tu co gia tri la so nguyen to


//int n;
//Console.Write("Nhap so phan tu cua mang: ");
//n = int.Parse(Console.ReadLine());

//int[] arr = new int[n];
//for (int i = 0; i < n; i++)
//{
//    Console.Write($"Nhap phan tu thu {i + 1}: ");
//    arr[i] = int.Parse(Console.ReadLine());
//}
//Console.WriteLine("Cac phan tu la so nguyen to trong mang la: ");
//for (int i = 0; i < n; i++)
//{
//    if (IsPrime(arr[i]))
//    {
//        Console.Write(arr[i] + " ");
//    }
//}


//bool IsPrime(int v)
//{
//    if (v < 2) return false;
//    for (int i = 2; i <= Math.Sqrt(v); i++)
//    {
//        if (v % i == 0)
//        {
//            return false;
//        }
//    }
//    return true;
//}


