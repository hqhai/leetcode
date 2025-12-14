using System;

public class Program {
    public static void Main(string[] args) {
        Console.WriteLine("Detailed Test Analysis:");
        Console.WriteLine("=======================");

        // Test case from problem
        StreamChecker sc = new StreamChecker(new string[] {"cd", "f", "kl"});

        Console.WriteLine("Words in dictionary: cd, f, kl");
        Console.WriteLine();

        // Track stream after each query
        string stream = "";
        char[] queries = new char[] {'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l'};

        foreach (char query in queries) {
            stream += query;
            bool result = sc.Query(query);

            Console.WriteLine($"Query('{query}'): stream = \"{stream}\", result = {result}");

            // Check all suffixes manually
            Console.WriteLine("  Checking suffixes:");
            bool found = false;
            for (int i = 0; i < stream.Length; i++) {
                string suffix = stream.Substring(i);
                if (suffix == "cd" || suffix == "f" || suffix == "kl") {
                    Console.WriteLine($"    Found: \"{suffix}\" ✓");
                    found = true;
                } else {
                    Console.WriteLine($"    Not found: \"{suffix}\"");
                }
            }
            Console.WriteLine($"  Manual check result: {found}");
            Console.WriteLine();
        }

        // Test simple case
        Console.WriteLine("Simple Test - xyz:");
        StreamChecker sc2 = new StreamChecker(new string[] {"xyz"});
        Console.WriteLine($"Query('x'): {sc2.Query('x')}"); // false
        Console.WriteLine($"Query('y'): {sc2.Query('y')}"); // false
        Console.WriteLine($"Query('z'): {sc2.Query('z')}"); // true - suffix "xyz"
    }
}