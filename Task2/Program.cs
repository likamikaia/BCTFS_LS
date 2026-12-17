namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 25;
            int b = 63;
            int c = 10;

            int max = a;
            if (b > max)
            {
                max = b;
            }
            if (c > max)
            {
                max = c;
            }
            Console.WriteLine($"The maximum value is: {max}");
        }
    }
}
