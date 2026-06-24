namespace SortArray;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Demonstration on how to implement sorting with array in c-harp");
        // Sort<T>(T[]) Method
        int[] arr1 = {2,4,1,3,5};

        // Using Sort method to sort
        // Array.Sort(arr1);
        // for (int i = 0; i < arr1.Length; i++)
        // {
        //     Console.WriteLine(arr1[i]);
        // }

        int n = arr1.Length;

        // Outer loop: how many passes
        for (int i = 0; i < n - 1; i++)
        {
            Console.WriteLine($"Number of Passes = [{i}]");
            // Inner loop: compare neighbors and swap if needed
            for (int j = 0; j < n - 1 - i; j++)
            {
                if(arr1[j] > arr1[j + 1])
                {
                    // swap arr[j] and arr[i + 1]
                    int temp = arr1[j];
                    arr1[j] = arr1[j + 1];
                    arr1[j + 1] = temp;
                }
            }
        }

        for (int i = 0; i < arr1.Length; i++)
        {
            Console.WriteLine(arr1[i]);
        }

    }
}
