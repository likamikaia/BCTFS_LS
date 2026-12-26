using System.Runtime.Serialization.Formatters;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region homework 2
            // ერთ განზომილებიანი ორი მასივი
            int[] array1 = new int[5];
            int[] array2 = new int[3];
            int[] array3 = new int[8];
            int[] array4 = new int[3] {1,5,0};

            //შევავსოთ მასივი ელემენტებით
            MyArrayList(array1);
            MyArrayList(array2);
            MyArrayRandomList(array3);

            Console.WriteLine($"Array1: {string.Join(", ", array1)}");
            Console.WriteLine($"Array2: {string.Join(", ", array2)}");
            Console.WriteLine($"Array3: {string.Join(", ", array3)}");
            //Console.WriteLine($"Array3: {array3}"); // this time output is:"Array3: System.Int32[]"

            ////ორივე ერეის ელემენტების გაერთიანება ერთ მასივში 
            int[] resultArray = new int[array1.Length + array2.Length];

            for (int i = 0; i < resultArray.Length; i++)
            {
                if (i < array1.Length)
                {
                    resultArray[i] = array1[i];
                }
                else
                {
                    resultArray[i] = array2[i - array1.Length];
                }
            }

            Console.WriteLine($"Result Array: {string.Join(", ", resultArray)}");

            int[] resultArray2 = new int[array3.Length + array4.Length];

            for (int i = 0; i < resultArray2.Length; i++)
            {
                if (i < array3.Length)
                {
                    resultArray2[i] = array3[i];
                }
                else
                {
                    resultArray2[i] = array4[i - array3.Length];
                }
            }

            Console.WriteLine($"Result Array 2: {string.Join(", ", resultArray2)}");

            //Task 2-------------------------------------------------------------------------------------------------------------------------

            int[] arrayList = new int[8] {4, 0, 1, 3, 2, 2, 5, -1};

            Console.Write($"Enter TargetSum ");

            if (int.TryParse(Console.ReadLine(), out int targetSum))
            {
                int[,] targetSumArray = new int[6, 2];
                int count = 0;

                for (int i = 0; i < arrayList.Length; i++)
                {
                    for (int j = i + 1; j < arrayList.Length; j++)
                    {
                        if (targetSum == arrayList[i] + arrayList[j])
                        {
                            targetSumArray[count, 0] = arrayList[i];
                            targetSumArray[count, 1] = arrayList[j];
                            count++;
                        }
                    }
                }
                Console.WriteLine("Target Sum Array:");
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine($"[{targetSumArray[i, 0]}, {targetSumArray[i, 1]}]");
                    if (i < count - 1)
                    {
                        Console.WriteLine("Next pair:");
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter an integer.");
            }
            #endregion

        }

        static int[] MyArrayList(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write($"Enter integer for Array[{i}]: ");
                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    array[i] = value;
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter an integer.");
                    i--; // Decrement i to repeat this iteration
                }
            }
            return array;
        }

        static int[] MyArrayRandomList(int[] randomArray)
        {
            for (int i = 0; i < randomArray.Length; i++)
            {
                randomArray[i] = Random.Shared.Next(1, 100);
            }
            return randomArray;
        } 

    }
}




//#region begin Task 1
//////კალკულატორი ნამრავლის

////Console.Write("Enter a number: ");

////if (int.TryParse(Console.ReadLine(), out int number))
////{
////    for(int i = 1; i<=10; i++)
////    {
////        Console.WriteLine($"{number} x {i} = {number * i}");
////    }
////}
////else
////{
////    Console.WriteLine("Invalid input!");
////}

//#endregion //task1


//#region Task 2
//// წაკითხულ რიცხვამდე დააჯამებს ყველა ლუწ რიცხვს და ჯამს გამოიტანს კონსოლში

////problema: 1.უარყოფითი რიცხვებისთვის ციკლის გაწერა; 2.როცა შემყავს "111111" ლუწ რიცხვთა ჯამს აბრუნებს უარყოფითს(რაც მათემატიკურად შეუძლებელია;
////    საბოლოო სწორი ვარიანტი:

////Console.Write("Enter a number: ");
////long sum = 0;

////if (long.TryParse(Console.ReadLine(), out long number))
////{
////    long start = number >= 0 ? 2 : -2;
////    long step = number >= 0 ? 2 : -2;

////    for (long i = start; number >= 0 ? i <= number : i >= number; i += step)
////    {
////        sum += i;
////    }

////    Console.WriteLine($"Sum of even numbers: {sum}");
////}
////else
////{
////    Console.WriteLine("Invalid input!");
////}

//#endregion // task2

//#region Task 3
////binary search
///*int randomNumber = Random.Shared.Next(1, 100);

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

//    if (guess < min || guess > max)
//    {
//        Console.WriteLine("Enter a number within the current range!");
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

// //--zustad davalebis pirobit tu gavitvaliswinebt amocanas

//int randomNumber = Random.Shared.Next(1, 100);

//int guess = 0;

//while (guess != randomNumber)
//{
//    Console.Write("Guess the number: ");

//    if (!int.TryParse(Console.ReadLine(), out guess))
//    {
//        Console.WriteLine("Invalid input!");
//        continue;
//    }

//    if (guess == randomNumber)
//    {
//        Console.WriteLine("Congratulations! You guessed the number!");
//    }
//    else
//    {
//        Console.WriteLine("Wrong guess! Try again.");
//    }
//}
//*/
//#endregion  //task3
//----------------------------------------------------------------------------------------------------------------------------------------------
