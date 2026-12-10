// Next Largest element input: n = 4, arr[] = [1,2,3] output: 3 4 4 -1
using System;

class Program
{
    static int[] NextLargest(int[] arr)
    {
        int n = arr.Length;
        int[] result = new int[n];

        for (int i = 0; i < n; i++)
        {
            result[i] = -1;

            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] > arr[i])
                {
                    result[i] = arr[j];
                    break;
                }
            }
        }

        return result;
    }

    static void Main()
    {
        int[] arr = { 1, 2, 3, 4 };

        int[] ans = NextLargest(arr);

        Console.WriteLine("Output:");

        foreach (int num in ans)
        {
            Console.Write(num + " ");
        }
    }
}