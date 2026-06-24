namespace Introduction_to_Array;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Introduction to Array");
        // Use cases of an array

        // Defining array with size, but not assigns value

        int[] arr1 = new int[5]; // define array size
        arr1[0] = 32;
        arr1[2] = 15;
        arr1[1] = 24;
        arr1[4] = 11;
        arr1[3] = 9;

        // Defining array with size and assigning the values at the same time
        
        int[] arr2 = new int[5]
        {
            1,2,3,4,5 // the values are already signed and fix
        };

        // The value of the array is directly initialized without taking its size
        int[] arr3 = {11,12,13,14,15};


        Console.Write("Result Array for arr3: ");
        for (int i = 0; i < arr3.Length; i++)
        {
            Console.Write($"[{arr3[i]}]");
        }


        Console.Write("\nResult Array for arr1: ");
        for (int i = 0; i < arr1.Length; i++)
        {
            Console.Write($"[{arr1[i]}]");
        }

        Console.Write("\nResult Array for arr2: ");
        for (int i = 0; i < arr2.Length; i++)
        {
            Console.Write($"[{arr2[i]}]");
        }

        Console.Write("\nResult Array for arr1 using while loop: ");
        int j = 0;
        while (j < arr1.Length)
        {
             Console.Write($"[{arr1[j]}]");
            j++;
        }
    }
}
