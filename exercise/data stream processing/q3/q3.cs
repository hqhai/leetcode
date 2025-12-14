using System;
using System.Collections.Generic;
using System.Linq;

public class SummaryRanges {
    private SortedSet<int> numbers;
    private List<int[]> cachedIntervals;
    private bool needUpdate;

    public SummaryRanges() {
        numbers = new SortedSet<int>();
        cachedIntervals = new List<int[]>();
        needUpdate = false;
    }

    public void AddNum(int value) {
        // Thêm số vào SortedSet nếu chưa có
        if (numbers.Add(value)) {
            needUpdate = true;
        }
    }

    public int[][] GetIntervals() {
        // Nếu không cần update, trả về cache
        if (!needUpdate) {
            return cachedIntervals.ToArray();
        }

        // Xóa cache cũ
        cachedIntervals.Clear();

        // Nếu không có số nào
        if (numbers.Count == 0) {
            needUpdate = false;
            return new int[0][];
        }

        // Tạo intervals từ numbers
        int start = numbers.First();
        int end = start;
        int prev = start;

        foreach (int num in numbers.Skip(1)) {
            if (num == prev + 1) {
                // Tiếp tục interval hiện tại
                end = num;
            } else {
                // Kết thúc interval hiện tại và bắt đầu interval mới
                cachedIntervals.Add(new int[] { start, end });
                start = end = num;
            }
            prev = num;
        }

        // Thêm interval cuối cùng
        cachedIntervals.Add(new int[] { start, end });

        needUpdate = false;
        return cachedIntervals.ToArray();
    }
}
