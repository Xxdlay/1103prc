using System;
using System.Collections.Generic;

namespace Homework
{
    internal class Program
    {
        public delegate void MessageHandler(string message);
        public delegate int MathOperation(int a, int b);
        public delegate List<int> FilterHandler(List<int> numbers);

        static void Main(string[] args)
        {
            // Task 1
            MessageHandler msgDelegate = ShowConsoleMessage;
            msgDelegate += ShowUpperMessage;
            msgDelegate("Hello delegates!");

            Console.WriteLine("==========");

            // Task 2
            MathOperation addOp = Add;
            MathOperation subOp = Subtract;
            MathOperation mulOp = Multiply;

            Console.WriteLine($"Add: {addOp(10, 4)}");
            Console.WriteLine($"Sub: {subOp(10, 4)}");
            Console.WriteLine($"Mul: {mulOp(10, 4)}");

            Console.WriteLine("==========");

            // Task 3
            Predicate<int> isEvenPred = IsEven;
            Predicate<int> isOddPred = IsOdd;
            Predicate<int> isPrimePred = IsPrime;
            Predicate<int> isFibPred = IsFibonacci;

            int testNum = 13;
            Console.WriteLine($"Num: {testNum}");
            Console.WriteLine($"IsEven: {isEvenPred(testNum)}");
            Console.WriteLine($"IsOdd: {isOddPred(testNum)}");
            Console.WriteLine($"IsPrime: {isPrimePred(testNum)}");
            Console.WriteLine($"IsFibonacci: {isFibPred(testNum)}");

            Console.WriteLine("==========");

            // Task 4
            MathOperation calcInvoke = Add;
            Console.WriteLine($"Invoke Add: {calcInvoke.Invoke(8, 3)}");

            calcInvoke = Subtract;
            Console.WriteLine($"Invoke Sub: {calcInvoke.Invoke(8, 3)}");

            calcInvoke = Multiply;
            Console.WriteLine($"Invoke Mul: {calcInvoke.Invoke(8, 3)}");

            Console.WriteLine("==========");

            // Task 5
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 13 };

            FilterHandler evenFilter = FilterEven;
            FilterHandler oddFilter = FilterOdd;
            FilterHandler primeFilter = FilterPrime;

            List<int> evens = evenFilter(numbers);
            Console.Write("Even numbers: ");
            foreach (int n in evens)
            {
                Console.Write(n + " ");
            }
            Console.WriteLine();

            List<int> odds = oddFilter(numbers);
            Console.Write("Odd numbers: ");
            foreach (int n in odds)
            {
                Console.Write(n + " ");
            }
            Console.WriteLine();

            List<int> primes = primeFilter(numbers);
            Console.Write("Prime numbers: ");
            foreach (int n in primes)
            {
                Console.Write(n + " ");
            }
            Console.WriteLine();

            Console.WriteLine("==========");

            // Task 6
            ObservableDataList dataList = new ObservableDataList();
            FileLogger logger = new FileLogger("log.txt");

            dataList.ItemAdded += logger.OnItemAdded;
            dataList.ItemRemoved += logger.OnItemRemoved;
            dataList.ItemUpdated += logger.OnItemUpdated;

            dataList.Add("First item");
            dataList.Add("Second item");
            dataList.Update(1, "Updated second item");
            dataList.Remove("First item");
        }

        static void ShowConsoleMessage(string message)
        {
            Console.WriteLine(message);
        }

        static void ShowUpperMessage(string message)
        {
            Console.WriteLine(message.ToUpper());
        }

        static int Add(int a, int b)
        {
            return a + b;
        }

        static int Subtract(int a, int b)
        {
            return a - b;
        }

        static int Multiply(int a, int b)
        {
            return a * b;
        }

        static bool IsEven(int num)
        {
            return num % 2 == 0;
        }

        static bool IsOdd(int num)
        {
            return num % 2 != 0;
        }

        static bool IsPrime(int num)
        {
            if (num < 2)
            {
                return false;
            }
            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        static bool IsFibonacci(int num)
        {
            if (num < 0)
            {
                return false;
            }
            if (num == 0 || num == 1)
            {
                return true;
            }

            int a = 0;
            int b = 1;
            while (b < num)
            {
                int next = a + b;
                a = b;
                b = next;
            }

            return b == num;
        }

        static List<int> FilterEven(List<int> list)
        {
            List<int> result = new List<int>();
            foreach (int n in list)
            {
                if (IsEven(n))
                {
                    result.Add(n);
                }
            }
            return result;
        }

        static List<int> FilterOdd(List<int> list)
        {
            List<int> result = new List<int>();
            foreach (int n in list)
            {
                if (IsOdd(n))
                {
                    result.Add(n);
                }
            }
            return result;
        }

        static List<int> FilterPrime(List<int> list)
        {
            List<int> result = new List<int>();
            foreach (int n in list)
            {
                if (IsPrime(n))
                {
                    result.Add(n);
                }
            }
            return result;
        }
    }
}