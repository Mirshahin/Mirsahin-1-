
//class Program
{

    //static void Main(string[] args)
    //{
    //    int[] arr = { 1, 2, 3, 4, 5 };
    //    Console.Write("Evvel: ");
    //    PrintArray(arr);
    //    IncreaseAll(ref arr, 10);
    //    Console.Write("Sonra: ");
    //    PrintArray(arr);

    //    static void IncreaseAll(ref int[] arr, int value)
    //    {
    //        for (int i = 0; i < arr.Length; i++)
    //        {
    //            arr[i] += value;
    //        }
    //    }
    //    static void PrintArray(int[] arr)
    //    {
    //        Console.WriteLine(string.Join(", ", arr));
    //    }









    //    {


    //        {
    //            double balance = 1000;
    //            Console.WriteLine($"Evvel: {balance}");
    //            Withdraw(ref balance, 500);
    //            Console.WriteLine($"Sonra: {balance}");
    //            Withdraw(ref balance, 600);
    //            Console.WriteLine($"Sonra: {balance}");
    //        }
    //        static void Withdraw(ref double balance, double amount)
    //        {
    //            if (balance >= amount)
    //            {
    //                balance -= amount;
    //                Console.WriteLine($"Withdrawn: {amount}");
    //            }
    //            else
    //            {
    //                Console.WriteLine("Not enough balance");
    //            }
    //        }
    //    }










    //    {

    //        {
    //            int[] arr = { 5, 7, 9, 10, 13, 16, 17 };
    //            GetMinMax(arr, out int min, out int max);
    //            Console.WriteLine($"Minimum: {min}, Maximum: {max}");
    //        }
    //        static void GetMinMax(int[] arr, out int min, out int max)
    //        {
    //            if (arr == null || arr.Length == 0)
    //            { throw new ArgumentException("Array cannot be null or empty"); }
    //            min = arr[0];
    //            max = arr[0];
    //            for (int i = 1; i < arr.Length; i++)
    //            {
    //                if (arr[i] < min)
    //                {
    //                    min = arr[i];
    //                }
    //                else if (arr[i] > max)
    //                {
    //                    max = arr[i];
    //                }
    //            }
    //        }
    //    }







    //static bool ProcessNumber(ref int number, out bool isEven)
    //{
    //    number = number * 2;
    //    isEven = (number % 2 == 0);
    //    return true;
    //}
    //static void Main()
    //{
    //    int qiymet = 5;
    //    bool checkEven;

    //    Console.WriteLine($"Əməliyyatdan əvvəl rəqəm: {qiymet}");
    //    bool isSuccess = ProcessNumber(ref qiymet, out checkEven);
    //    Console.WriteLine($"Ə\emeliyyatdan sonra reqem: {qiymet}");
    //    Console.WriteLine($"Reqem cutdurmu?: {checkEven}");
    //    Console.WriteLine($"Metod ugurla calisdi?: {isSuccess}");
    //}
    //}










    //class Product
    //{
    //    public string Name { get; set; }
    //    public double Price { get; set; }
    //    public virtual void ShowInfo()
    //    {
    //        Console.WriteLine($"Məhsulun adı: {Name}, Qiyməti: {Price} AZN");
    //    }
    //}
    //class Book : Product
    //{
    //    public string Author { get; set; }
    //    public override void ShowInfo()
    //    {
    //        Console.WriteLine($"Kitabin adi: {Name}, Muellifi: {Author}, Qiymeti: {Price} AZN");
    //    }
    //}

    //class muessise
    //{
    //    static void Main(string[] args)
    //    {
    //        Book myBook = new Book();
    //        myBook.Name = "Xosrov ve Shirin";
    //        myBook.Price = 12.90;
    //        myBook.Author = "Nizami Gencevi";
    //        myBook.ShowInfo();
    //        Console.ReadLine();
        }
    }
}

