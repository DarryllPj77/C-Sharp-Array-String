namespace SortArrayProblem2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Sort Array Problem 2");
        int[] arr = {3,2,1};
        int n = arr.Length;
        int temp = 0;

        Console.Write("The values to be Sort: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"[{arr[i]}]");
        }

        // compare index 0 and 1 or the element 1 and 2
        if(arr[0] > arr[1])
        {
            temp = arr[0];
            arr[0] = arr[1];
            arr[1] = temp;
        }

        // compare index 1 and 2 or the element 2 and 3
        if(arr[1] > arr[2])
        {
            temp = arr[1];
            arr[1] = arr[2];
            arr[2] = temp;
        }

        // compare index 0 and 1 again or the element 1 and 2
        if(arr[0] > arr[1])
        {
            temp = arr[0];
            arr[0] = arr[1];
            arr[1] = temp;
        }
        Console.Write("\nSorted Array: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"[{arr[i]}]");
        }
    }
}
