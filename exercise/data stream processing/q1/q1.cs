using System;
using System.Collections.Generic;
using System.Linq;

public class KthLargest {
    private PriorityQueue<int, int> minHeap;
    private int k;

    public KthLargest(int k, int[] nums) {
        this.k = k;
        minHeap = new PriorityQueue<int, int>();

        // Add initial numbers to the heap
        foreach (int num in nums) {
            Add(num);
        }
    }

    public int Add(int val) {
        // Add the new value to the heap
        minHeap.Enqueue(val, val);

        // If heap size exceeds k, remove the smallest element
        if (minHeap.Count > k) {
            minHeap.Dequeue();
        }

        // The root of the min-heap is the kth largest element
        return minHeap.Peek();
    }
}

/**
 * Your KthLargest object will be instantiated and called as such:
 * KthLargest obj = new KthLargest(k, nums);
 * int param_1 = obj.Add(val);
 */