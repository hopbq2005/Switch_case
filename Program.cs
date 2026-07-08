public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Nhap so nguyen a:   ");
        int a = Convert.ToInt32(Console.ReadLine());

        switch (a)
        {
            case 0: Console.WriteLine("Gia tri cua a la 0");
                break;
            case 1: Console.WriteLine("Gia tri cua a la 1");
                break; 
            case 2: Console.WriteLine("Gia tri cua a la 2");
                break;
            case 3: Console.WriteLine("Gia tri cua a la 3");
                break;
            case 4: Console.WriteLine("Gia tri cua a la 4");
                break;
            case 5: Console.WriteLine("Gia tri cua a la 5");
                break;
            default:
                    Console.WriteLine("Gia tri cua a khong nam trong khoang 0-5");
                break;
        }
    }
}
