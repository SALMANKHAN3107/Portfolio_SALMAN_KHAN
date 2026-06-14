using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 10, 20, 30, 40, 50 };

        Console.WriteLine("Average: " + CalculateAverage(numbers));
    }

    static int CalculateAverage(int[] arr)
    {
        int sum = 0;

        // BUG 1: Index out of range
        for (int i = 0; i <= arr.Length; i++)
        {
            sum += arr[i];
        }

        // BUG 2: Integer division issue
        return sum / (arr.Length - 1);
    }
}
