namespace Custom_Sorting;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Implementing Custom Sorting Method");
        int[] arrAsc = {5,3,2,8,1,9};
        int[] arrDesc = {5,3,2,8,1,9};

        Array.Sort(arrAsc, new AscCompare());
        Array.Sort(arrDesc, new DescCompare());

        Console.Write("Sorted Array in Ascending Order: ");
        for (int i = 0; i < arrAsc.Length; i++)
        {
            Console.Write($"[{arrAsc[i]}]");
        }

        Console.Write("\nSorted Array in Descending Order: ");
        for (int i = 0; i < arrDesc.Length; i++)
        {
            Console.Write($"[{arrDesc[i]}]");
        }

        Console.WriteLine();
    }

    class AscCompare : IComparer<int>
    {
        public int Compare(int x, int y)
        {
            // Ascending Order
            return x.CompareTo(y);

        }

    }
    class DescCompare : IComparer<int>
    {
        public int Compare(int x, int y)
        {
            // Ascending Order
            return y.CompareTo(x);
        }
    }
}
