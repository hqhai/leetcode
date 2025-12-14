using System;
using System.Collections.Generic;
using System.Linq;

// OPTIMIZED VERSION - Direct Interval Management
// Phù hợp khi:
// - Nhiều operations merge
// - Số lượng intervals nhỏ so với số lượng elements
public class SummaryRangesOptimized {
    private List<int[]> intervals;
    private Dictionary<int, int> valueToInterval; // value -> index in intervals

    public SummaryRangesOptimized() {
        intervals = new List<int[]>();
        valueToInterval = new Dictionary<int, int>();
    }

    public void AddNum(int value) {
        // Nếu value đã tồn tại
        if (valueToInterval.ContainsKey(value)) {
            return;
        }

        // Tìm interval có thể merge
        int leftIndex = -1, rightIndex = -1;

        if (valueToInterval.ContainsKey(value - 1)) {
            leftIndex = valueToInterval[value - 1];
        }

        if (valueToInterval.ContainsKey(value + 1)) {
            rightIndex = valueToInterval[value + 1];
        }

        // Cases:
        if (leftIndex != -1 && rightIndex != -1) {
            // Merge cả hai intervals
            int[] leftInterval = intervals[leftIndex];
            int[] rightInterval = intervals[rightIndex];

            // Cập nhật left interval để cover cả hai
            leftInterval[1] = rightInterval[1];

            // Xóa right interval
            intervals.RemoveAt(rightIndex);

            // Update dictionary
            for (int i = leftInterval[0]; i <= leftInterval[1]; i++) {
                valueToInterval[i] = leftIndex;
            }
        }
        else if (leftIndex != -1) {
            // Mở rộng interval bên trái
            intervals[leftIndex][1] = value;
            valueToInterval[value] = leftIndex;
        }
        else if (rightIndex != -1) {
            // Mở rộng interval bên phải
            intervals[rightIndex][0] = value;
            valueToInterval[value] = rightIndex;
        }
        else {
            // Tạo interval mới
            int newIntervalIndex = intervals.Count;
            intervals.Add(new int[] { value, value });
            valueToInterval[value] = newIntervalIndex;
        }
    }

    public int[][] GetIntervals() {
        // Sắp xếp intervals theo start
        intervals.Sort((a, b) => a[0].CompareTo(b[0]));

        // Rebuild dictionary sau khi sort
        valueToInterval.Clear();
        for (int i = 0; i < intervals.Count; i++) {
            for (int v = intervals[i][0]; v <= intervals[i][1]; v++) {
                valueToInterval[v] = i;
            }
        }

        return intervals.ToArray();
    }
}

// TreeSet-based version - Alternative approach
public class SummaryRangesTreeSet {
    private SortedSet<int> numbers;

    public SummaryRangesTreeSet() {
        numbers = new SortedSet<int>();
    }

    public void AddNum(int value) {
        numbers.Add(value);
    }

    public int[][] GetIntervals() {
        if (numbers.Count == 0) {
            return new int[0][];
        }

        var result = new List<int[]>();
        int start = numbers.First();
        int end = start;
        int prev = start;

        foreach (int num in numbers.Skip(1)) {
            if (num == prev + 1) {
                end = num;
            } else {
                result.Add(new int[] { start, end });
                start = end = num;
            }
            prev = num;
        }

        result.Add(new int[] { start, end });
        return result.ToArray();
    }
}