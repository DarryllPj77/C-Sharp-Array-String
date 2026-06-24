namespace SortArrayProblem3;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Sort Array Problem 2");
        int[] arr = {5,4,3,2,1};

        int n = arr.Length;
        int temp = 0;

        // display values
        Console.Write("Values to be Sort: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"[{arr[i]}]");
        }

        // for-loop to loop the number of passes
        for (int i = 0; i < n - 1; i++)
        {
            // for-loop to loop the comparison per passes
            for (int j = 0; j < n - 1 - i; j++)
            {
                // if to compare each index by side
                if(arr[j] > arr[j + 1])
                {
                    temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
                Console.Write($"\nIteration[{i}]:");
                foreach (var item in arr)
                {
                    Console.Write($"[{item}]");
                }
            }
        }

        // output
        Console.Write("\nSorted Values: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"[{arr[i]}]");
        }
    }
}
