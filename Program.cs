using System.Xml.Linq;

namespace MinMaxSum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("List numbers");
            int[] numbers = new int[10] { 2, 24, 6, 67, 3, 9, 10, 52, 88, 14};
            Console.WriteLine(numbers.Max());
            //min
            Console.WriteLine(numbers.Min());
            //sum
            Console.WriteLine(numbers.Sum());
            //average
            Console.WriteLine(numbers.Average());


            Console.WriteLine("----------------");
            Console.WriteLine("sorteerib nubrid alates väiksemast suuremani");//kasutama Array ja Sort ning foreachi
            Array.Sort(numbers);
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }

            //sorteerib numbrid alates suuremast väiksemani
            Array.Sort(numbers);
            Array.Reverse(numbers);
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("----------------");


            //kasutate binarySearch-i
            //kirjuta lühidalt, mis see tähendab
            Console.WriteLine(Array.BinarySearch(numbers,5));

            //Binary search tähendab, et** otsitakse elementi
            //sorteeritud andmestikust * *, jagades otsinguala iga
            //sammuga pooleks, kuni element leitakse või selgub, et seda pole.

        }
    }
}
