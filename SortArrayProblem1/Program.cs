using System.Net;

namespace SortArrayProblem1;

class Program
{
    static void Main(string[] args)
    {
        // Problem 1 (Very Easy)

        // Array: {4, 2}
        // Your task:
        // Compare the two numbers.
        // Decide if they need to swap.
        // Write the final sorted array.
        Console.WriteLine("Sort Array Problem 1");
        int[] arr1 = {4,2};

        int n = arr1.Length;
        int temp = 0;

        Console.Write("Values to be Sort: ");
        for (int i = 0; i < arr1.Length; i++)
        {
            Console.Write($"[{arr1[i]}]");
        }

        Console.WriteLine();
        if(arr1[0] > arr1[1])
        {
            temp = arr1[0];
            arr1[0] = arr1[1];
            arr1[1] = temp;
            for (int i = 0; i < arr1.Length; i++)
            {
                Console.WriteLine(arr1[i]);
            }
            Console.WriteLine("Now it's already correct");
        }
        else
        {
            Console.WriteLine("Its already correct");
            for (int i = 0; i < arr1.Length; i++)
            {
                Console.WriteLine(arr1[i]);
            }
        }

    }
}
