namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region begin Task 1
            ////კალკულატორი ნამრავლის

            //Console.Write("Enter a number: ");

            //if (int.TryParse(Console.ReadLine(), out int number))
            //{
            //    for(int i = 1; i<=10; i++)
            //    {
            //        Console.WriteLine($"{number} x {i} = {number * i}");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input!");
            //}

            #endregion


            #region Task 2
            // წაკითხულ რიცხვამდე დააჯამებს ყველა ლუწ რიცხვს და ჯამს გამოიტანს კონსოლში

            //problema: 1.უარყოფითი რიცხვებისთვის ციკლის გაწერა; 2. როცა შემყავს "111111" ლუწ რიცხვთა ჯამს აბრუნებს უარყოფითს (რაც მათემატიკურად შეუძლებელია;

            // საბოლოო სწორი ვარიანტი:
            //Console.Write("Enter a number: ");
            //long sum = 0;

            //if (long.TryParse(Console.ReadLine(), out long number))
            //{
            //    long start = number >= 0 ? 2 : -2;
            //    long step = number >= 0 ? 2 : -2;

            //    for (long i = start; number >= 0 ? i <= number : i >= number; i += step)
            //    {
            //        sum += i;
            //    }

            //    Console.WriteLine($"Sum of even numbers: {sum}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input!");
            //}

            //Console.Write("Enter a number");
            //int sum = 0;
            //if (int.TryParse(Console.ReadLine(), out int number))
            //{
            //    for (int i = 0; i <= number; i++)
            //    {
            //        if (i % 2 == 0)
            //        {
            //            Console.WriteLine(i);
            //            sum += i;
            //        }
            //    }
            //    Console.WriteLine($"Sum of even numbers: {sum}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input!");
            //}

            //Console.Write("Enter a number: ");
            //int sum = 0;

            //if (int.TryParse(Console.ReadLine(), out int number))
            //{
            //    for (int i = 2; i <= number; i += 2) //ufro swrafad datvlis radgan 0idan unda daiwtos isedac atvla yoveli momdevno 2 ki luwia;
            //    {
            //        sum += i;
            //    }

            //    Console.WriteLine($"Sum of even numbers: {sum}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input!");
            //}

            #endregion

            #region Task 3
            //binary search
            //Random random = new Random();
            //int randomNumber = random.Next(1, 101);

            //int min = 1;
            //int max = 100;

            //while (min <= max)
            //{
            //    int middle = min + (max - min) / 2;

            //    Console.WriteLine($"Try a number between {min} and {max}");
            //    Console.WriteLine($"Binary search suggestion: {middle}");

            //    Console.Write("Enter your guess: ");

            //    if (!int.TryParse(Console.ReadLine(), out int guess))
            //    {
            //        Console.WriteLine("Invalid input!");
            //        continue;
            //    }

            //    if (guess == randomNumber)
            //    {
            //        Console.WriteLine("Congratulations! You guessed it!");
            //        break;
            //    }
            //    else if (guess < randomNumber)
            //    {
            //        Console.WriteLine("The number is higher!");
            //        min = guess + 1;
            //    }
            //    else
            //    {
            //        Console.WriteLine("The number is lower!");
            //        max = guess - 1;
            //    }
            //}

            // zustad davalebis pirobit tu gavitvaliswinebt amocanas

            int randomNumber = Random.Shared.Next(1, 101);

            int guess = 0;

            while (guess != randomNumber)
            {
                Console.Write("Guess the number: ");

                if (!int.TryParse(Console.ReadLine(), out guess))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                if (guess == randomNumber)
                {
                    Console.WriteLine("Congratulations! You guessed the number!");
                }
                else
                {
                    Console.WriteLine("Wrong guess! Try again.");
                }
            }

            #endregion
        }
    }
}
