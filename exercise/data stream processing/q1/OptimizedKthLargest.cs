using System;
using System.Collections.Generic;
using System.Linq;

// PHƯƠNG ÁN 1: Sử dụng Fixed-size array + insertion sort cho k nhỏ
public class KthLargestOptimized1 {
    private int[] topK;
    private int size;
    private int k;

    public KthLargestOptimized1(int k, int[] nums) {
        this.k = k;
        topK = new int[k];
        size = 0;

        foreach (int num in nums) {
            Add(num);
        }
    }

    public int Add(int val) {
        if (size < k) {
            // Chưa đủ k phần tử, thêm và sort
            topK[size] = val;
            size++;

            // Insertion sort cho mảng nhỏ
            for (int i = size - 1; i > 0 && topK[i] < topK[i - 1]; i--) {
                int temp = topK[i];
                topK[i] = topK[i - 1];
                topK[i - 1] = temp;
            }
        } else if (val > topK[0]) {
            // val lớn hơn phần tử nhỏ nhất trong topK
            topK[0] = val;

            // Tìm vị trí đúng cho val (tối ưu cho k nhỏ)
            int i = 0;
            while (i + 1 < k && topK[i] > topK[i + 1]) {
                int temp = topK[i];
                topK[i] = topK[i + 1];
                topK[i + 1] = temp;
                i++;
            }
        }

        return topK[0]; // Luôn là phần tử nhỏ nhất trong topK = lớn thứ k
    }
}

// PHƯƠNG ÁN 2: Sử dụng QuickSelect cho batch operations
public class KthLargestOptimized2 {
    private List<int> allNumbers;
    private int k;
    private bool needsRecompute;

    public KthLargestOptimized2(int k, int[] nums) {
        this.k = k;
        allNumbers = new List<int>(nums);
        needsRecompute = true;
    }

    public int Add(int val) {
        allNumbers.Add(val);
        needsRecompute = true;

        // Nếu có nhiều operations liên tiếp, có thể buffer lại
        return QuickSelect();
    }

    private int QuickSelect() {
        if (!needsRecompute && allNumbers.Count > 0) {
            // Cache result nếu không có thay đổi
        }

        needsRecompute = false;

        // QuickSelect algorithm - O(n) average, O(n²) worst
        int left = 0;
        int right = allNumbers.Count - 1;
        int target = allNumbers.Count - k; // index of kth largest

        while (left <= right) {
            int pivotIndex = Partition(allNumbers, left, right);

            if (pivotIndex == target) {
                return allNumbers[pivotIndex];
            } else if (pivotIndex < target) {
                left = pivotIndex + 1;
            } else {
                right = pivotIndex - 1;
            }
        }

        return allNumbers[target];
    }

    private int Partition(List<int> nums, int left, int right) {
        int pivot = nums[right];
        int i = left;

        for (int j = left; j < right; j++) {
            if (nums[j] <= pivot) {
                int temp = nums[i];
                nums[i] = nums[j];
                nums[j] = temp;
                i++;
            }
        }

        int temp2 = nums[i];
        nums[i] = nums[right];
        nums[right] = temp2;

        return i;
    }
}

// PHƯƠG ÁN 3: Concurrent version cho multi-threading
public class KthLargestConcurrent {
    private readonly PriorityQueue<int, int> minHeap;
    private readonly int k;
    private readonly object lockObject = new object();

    public KthLargestConcurrent(int k, int[] nums) {
        this.k = k;
        minHeap = new PriorityQueue<int, int>();

        foreach (int num in nums) {
            Add(num);
        }
    }

    public int Add(int val) {
        lock (lockObject) {
            minHeap.Enqueue(val, val);

            if (minHeap.Count > k) {
                minHeap.Dequeue();
            }

            return minHeap.Peek();
        }
    }
}

// PHƯƠG ÁN 4: Generic version với custom comparer
public class KthLargest<T> where T : IComparable<T> {
    private readonly PriorityQueue<T, T> minHeap;
    private readonly int k;

    public KthLargest(int k, IEnumerable<T> items) {
        this.k = k;
        minHeap = new PriorityQueue<T, T>();

        foreach (T item in items) {
            Add(item);
        }
    }

    public T Add(T item) {
        minHeap.Enqueue(item, item);

        if (minHeap.Count > k) {
            minHeap.Dequeue();
        }

        return minHeap.Peek();
    }
}