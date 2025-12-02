namespace Task3;

class Program
{
    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (var n in numbers.Where(condition))
            Console.WriteLine(n);
    }

    static void Main(string[] args)
    {
        int[] nums = { 5, 10, 15, 20, 25 };

        Console.WriteLine("Even numbers:");
        ProcessNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("\nNumbers greater than 10:");
        ProcessNumbers(nums, n => n > 10);
    }
}