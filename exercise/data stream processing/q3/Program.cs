using System;

public class Program {
    public static void Main(string[] args) {
        Console.WriteLine("Testing SummaryRanges with Example:");
        Console.WriteLine("==================================");

        SummaryRanges summaryRanges = new SummaryRanges();

        // Test theo example
        int[] addValues = new int[] { 1, 3, 7, 2, 6 };
        string[][] expectedOutputs = new string[][] {
            new string[] {"[[1, 1]]"},
            new string[] {"[[1, 1], [3, 3]]"},
            new string[] {"[[1, 1], [3, 3], [7, 7]]"},
            new string[] {"[[1, 3], [7, 7]]"},
            new string[] {"[[1, 3], [6, 7]]"}
        };

        for (int i = 0; i < addValues.Length; i++) {
            Console.WriteLine($"\naddNum({addValues[i]}):");
            summaryRanges.AddNum(addValues[i]);

            var intervals = summaryRanges.GetIntervals();
            string result = "[";
            for (int j = 0; j < intervals.Length; j++) {
                if (j > 0) result += ", ";
                result += $"[{intervals[j][0]}, {intervals[j][1]}]";
            }
            result += "]";

            Console.WriteLine($"getIntervals() = {result}");
            Console.WriteLine($"Expected = {expectedOutputs[i][0]}");
            Console.WriteLine($"Match = {(result == expectedOutputs[i][0] ? "✓" : "✗")}");
        }

        // Test thêm các trường hợp
        Console.WriteLine("\n\nAdditional Tests:");
        Console.WriteLine("==================");

        // Test 1: Numbers already exist
        Console.WriteLine("\nTest 1 - Duplicate numbers:");
        summaryRanges.AddNum(1); // Already exists
        summaryRanges.AddNum(2); // Already in interval
        var dupTest = summaryRanges.GetIntervals();
        Console.WriteLine("After adding 1 and 2 again: " + FormatIntervals(dupTest));

        // Test 2: Empty stream
        Console.WriteLine("\nTest 2 - Empty stream:");
        SummaryRanges empty = new SummaryRanges();
        var emptyTest = empty.GetIntervals();
        Console.WriteLine("Empty intervals: " + FormatIntervals(emptyTest));

        // Test 3: Single number
        Console.WriteLine("\nTest 3 - Single number:");
        SummaryRanges single = new SummaryRanges();
        single.AddNum(5);
        var singleTest = single.GetIntervals();
        Console.WriteLine("Single number: " + FormatIntervals(singleTest));

        // Test 4: Non-consecutive numbers
        Console.WriteLine("\nTest 4 - Non-consecutive:");
        SummaryRanges nonConsec = new SummaryRanges();
        nonConsec.AddNum(10);
        nonConsec.AddNum(20);
        nonConsec.AddNum(30);
        var nonConsecTest = nonConsec.GetIntervals();
        Console.WriteLine("Non-consecutive: " + FormatIntervals(nonConsecTest));
    }

    static string FormatIntervals(int[][] intervals) {
        if (intervals.Length == 0) return "[]";
        string result = "[";
        for (int i = 0; i < intervals.Length; i++) {
            if (i > 0) result += ", ";
            result += $"[{intervals[i][0]}, {intervals[i][1]}]";
        }
        return result + "]";
    }
}
