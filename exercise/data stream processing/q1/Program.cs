using System;

public class Program {
    public static void Main(string[] args) {
        // Test Example 1
        Console.WriteLine("Example 1:");
        KthLargest kthLargest1 = new KthLargest(3, new int[] {4, 5, 8, 2});
        Console.WriteLine(kthLargest1.Add(3));   // return 4
        Console.WriteLine(kthLargest1.Add(5));   // return 5
        Console.WriteLine(kthLargest1.Add(10));  // return 5
        Console.WriteLine(kthLargest1.Add(9));   // return 8
        Console.WriteLine(kthLargest1.Add(4));   // return 8

        Console.WriteLine("\nExample 2:");
        // Test Example 2
        KthLargest kthLargest2 = new KthLargest(4, new int[] {7, 7, 7, 7, 8, 3});
        Console.WriteLine(kthLargest2.Add(2));   // return 7
        Console.WriteLine(kthLargest2.Add(10));  // return 7
        Console.WriteLine(kthLargest2.Add(9));   // return 7
        Console.WriteLine(kthLargest2.Add(9));   // return 8
    }
}
