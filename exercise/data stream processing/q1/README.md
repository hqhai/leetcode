# Kth Largest Element in a Stream

## Problem Description
Given an integer `k` and a stream of integers, implement a class `KthLargest` that maintains the kth largest element in the stream. When new elements are added, the class should return the current kth largest element.

## Solution Approach
We use a **Min-Heap (PriorityQueue)** data structure to efficiently maintain the kth largest element:

1. **Why Min-Heap?**
   - The min-heap keeps the smallest element at the root
   - By maintaining only k elements in the heap, the root is always the kth largest element
   - All elements in the heap are larger than or equal to the root

2. **Algorithm:**
   - Initialize a min-heap with capacity k
   - Add each number from the initial array:
     - Insert into heap
     - If heap size > k, remove the smallest element (dequeue)
   - For each new value added:
     - Insert into heap
     - If heap size > k, remove the smallest element
     - Return the root of the heap (the kth largest)

3. **Time Complexity:**
   - Initialization: O(n log k) where n is the size of initial array
   - Add operation: O(log k)
   - Space: O(k)

## Implementation Details
- C#'s `PriorityQueue<T, T>` is used as the min-heap
- The heap maintains exactly k elements (the k largest seen so far)
- When adding a new element, if the heap exceeds size k, we remove the smallest element

## Test Results
The implementation passes both provided examples:
- Example 1: [null, 4, 5, 5, 8, 8] ✓
- Example 2: [null, 7, 7, 7, 8] ✓