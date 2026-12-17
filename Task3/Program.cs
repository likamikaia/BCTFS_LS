namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter two numbers:");

            int a, b;

            if (!int.TryParse(Console.ReadLine(), out a) ||
                !int.TryParse(Console.ReadLine(), out b))
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            int result;

            if (a == b)
            {
                result = (a + b) * 3;
            }
            else
            {
                result = a + b;
            }

            Console.WriteLine($"The result is: {result}");
        }
    }
}

//namespace Task3
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("enter two numbers:");
//            int a = int.Parse(Console.ReadLine());
//            int b = int.Parse(Console.ReadLine());

//            int result;

//            if (a == b)
//            {
//                result = (a + b) * 3;
//            }
//            else
//            {
//                result = a + b;
//            }
//            Console.WriteLine($"The result is: {result}");
//        }
//    }
//}
