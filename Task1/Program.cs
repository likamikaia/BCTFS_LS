//namespace Task1
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            byte age = 0;
//            while (age == 0)
//            {
//                Console.Write("Enter your age:");
//                if (!byte.TryParse(Console.ReadLine(), out age) || age > 120)
//                {
//                    Console.WriteLine("Invalid age! try again");
//                    age = 0;
//                }
//            }
//            Console.WriteLine($"Your age: {age}");

//            if (age => 18)
//            {
//                Console.WriteLine("Congratulations! You are eligible to vote");
//            }
//            else
//            {
//                Console.WriteLine("Unfortunately, you are not eligible to vote yet.");
//            }

//        }
//    }
//}


// without while loop

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Enter your age:");
            if (!byte.TryParse(Console.ReadLine(), out byte age) || age > 120)
            {
                Console.WriteLine("Invalid age!");
            }

            else if (age >= 18)
            {
                Console.WriteLine("Congratulations! You are eligible to vote");
            }
            else
            {
                Console.WriteLine("Unfortunately, you are not eligible to vote yet.");
            }

        }
    }
}
