using System;
using System.Numerics;

namespace GenericCollections
{
    public class Getmaximum
    {
        public static T GetMax<T>(T num1, T num2, T num3) where T : IComparable<T>
        {
            T max = num1;
            if (num2.CompareTo(max) >0)
            {
                max = num2;
            }
            if(num3.CompareTo(max) > 0)
            {
                max = num3;
            }
            return max;
        }         
    }
    //==================================
    public class Getminium
    {
        public static T GetMin<T>(T num1, T num2, T num3) where T : IComparable<T>
        {
            T min = num1;
            if (num2.CompareTo(min) < 0)
            {
                min = num2;
            }
            if (num3.CompareTo(min) < 0)
            {
                min = num3;
            }
            return min;
        }
    }
    //==================================
    public class Sumelement
    {
        public static T Sum<T>(T[] array) where T : INumber <T>
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array));
            }
            T sum = T.Zero;
            foreach (T item in array)
            {
                sum += item;
            }
            return sum;
        }
    }
    //=================================

    public class Stack<T>
    {
        private List<T> elements = new List<T>();
        public int Count =>elements.Count;

        public void Push (T el)
        {
            elements.Add(el);
        }
        public T Pop()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Stack empty");
            }
            T el = elements[Count - 1];
            elements.RemoveAt(Count - 1);
            return el;
        }
        public T Peek()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Stack empty");
            }
            return elements[Count - 1];
        }       
    }
    //================================
    public class Queue<T>
    {
        private List<T> elements = new List<T>();
        public int Count => elements.Count;

        public void Enqueue(T el)
        {
            elements.Add(el);
        }
        public T Dequeue()
        {

            if (Count == 0)
            {
                throw new InvalidOperationException("Queue empty");
            }
            T elm = elements[0];
            elements.RemoveAt(0);
            return elm;
        }
        public T Peek()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Queue empty");
            }
            return elements[0];
        }
    }
    //=========================
    public class FilterCriteria<T>
    {
        public static List<T> FilterByTwoCriteria<T>(IEnumerable<T> collection,
            Func<T, bool> predicate1, Func<T, bool> predicate2)
        {
            if (collection == null) throw new ArgumentNullException(nameof(collection));
            if (predicate1 == null) throw new ArgumentNullException(nameof(predicate1));
            if (predicate2 == null) throw new ArgumentNullException(nameof(predicate2));

            List<T> result = new List<T>();
            foreach (var item in collection)
            {
                if (predicate1(item) && predicate2(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }
        public static bool IsGreater8(int x)
        {
            return x > 10;
        }
        public static bool IsEven(int x)
        {
            return x % 2 == 0;
        }

        public static bool Length4(string s)
        {
            return s.Length > 6;
        }
        public static bool ContaintsLetterN(string s)
        {
            return s.Contains("n");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("------ Завдання 1 -------");
            int maxint =Getmaximum.GetMax(15, 20, 36);
            double maxdouble = Getmaximum.GetMax(20.3, 25.3, 45.8);
            string maxstring = Getmaximum.GetMax("C#", "C++", "Java");

            Console.WriteLine($" Max maxint: {maxint}");
            Console.WriteLine($" Max maxdouble: {maxdouble}");
            Console.WriteLine($" Max maxstring: {maxstring}");

            Console.WriteLine("\n------ Завдання 2 -------");
            int minint = Getminium.GetMin(15, 20, 36);
            double mindouble = Getminium.GetMin(20.3, 25.3, 45.8);
            string minstring = Getminium.GetMin("C#", "C++", "Java");

            Console.WriteLine($" Min minint: {minint}");
            Console.WriteLine($" Min mindouble: {mindouble}");
            Console.WriteLine($" Min minstring: {minstring}");

            Console.WriteLine("\n------ Завдання 3 -------");
            int[] intArray = { 9,8,5,4,3};
            double[] doubleArray = { 9.3, 8.5, 5.0, 4.4, 3.9 };
            decimal[] decimalsArray = { 9.3m, 5.5m, 5.1m, 2.4m, 3.3m };

            int res1 = Sumelement.Sum(intArray);
            double res2 = Sumelement.Sum(doubleArray);
            decimal res3 = Sumelement.Sum(decimalsArray);
            Console.WriteLine($" Sum intArray: {res1}");
            Console.WriteLine($" Sum doubleArray: {res2}");
            Console.WriteLine($" Sum decimalsArray: {res3}");

            Console.WriteLine("\n------ Завдання 4 -------");
            Stack<int> stack = new Stack<int>();
            stack.Push(15);
            stack.Push(22);
            stack.Push(33);

            Console.WriteLine($"Peek: {stack.Peek()}");
            Console.WriteLine($"Pop: {stack.Pop()}");
            Console.WriteLine($"Count: {stack.Count}");

            Stack<string> stack2 = new Stack<string>();
            stack2.Push("banan");
            stack2.Push("apple");
            stack2.Push("tomat");

            Console.WriteLine($"\nPeek: {stack2.Peek()}");
            Console.WriteLine($"Pop: {stack2.Pop()}");
            Console.WriteLine($"Count: {stack2.Count}");

            Console.WriteLine("\n------ Завдання 5 -------");
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(15);
            queue.Enqueue(22);
            queue.Enqueue(33);

            Console.WriteLine($"\nPeek: {queue.Peek()}");
            Console.WriteLine($"Dequeue: {queue.Dequeue()}");
            Console.WriteLine($"Count: {queue.Count}");

            Console.WriteLine("\n------ Завдання 6 -------");
            Console.WriteLine("------ Фильтрация для чисел ------");
            List<int> numbers = new List<int> { 2, 4, 6, 8, 5, 10, 58, 36, 41 };
            List<int> filterresult = FilterCriteria<int>.FilterByTwoCriteria(
                numbers,
                FilterCriteria<int>.IsEven, 
                FilterCriteria<int>.IsGreater8);
            Console.WriteLine("Результат (четные > 8)");
            foreach(int num in  filterresult)
            {
                Console.WriteLine(num + " ");
            }
            Console.WriteLine();

            Console.WriteLine("------ Фильтрация для чисел ------");
            List<string> words = new List<string>{"Success", "Freedom", "Journey",
                                                  "Knowledge", "Advent","Imagine" };
            List<string> filterwords = FilterCriteria<string>.FilterByTwoCriteria(
                words, FilterCriteria<string>.Length4,
                FilterCriteria<string>.ContaintsLetterN);
            Console.WriteLine("Результат строк(на \"n\" и длина 4)");
            foreach(string wrd in  filterwords)
            {
                Console.WriteLine(wrd + " ");
            }
            Console.WriteLine();
        }
    }
}
