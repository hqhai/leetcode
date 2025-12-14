# Data Stream as Disjoint Intervals

## Problem Description
Maintain a summary of integers in a data stream as a list of disjoint intervals.

## Solution Approach

### Main Solution: Lazy Caching with SortedSet

**Key Idea:**
- Store all numbers in a SortedSet for O(log n) insertion
- Cache interval results and only recalculate when needed
- Since getIntervals() is called infrequently (≤100), this is efficient

**Algorithm:**
1. **addNum(value):**
   - Insert into SortedSet (O(log n))
   - Mark cache as dirty

2. **getIntervals():**
   - If cache is clean, return it
   - Otherwise, scan SortedSet to build intervals
   - Cache result and return

### Alternative Approaches

#### 1. Direct Interval Management
- Maintain list of intervals directly
- On insertion, find and merge adjacent intervals
- Better when many merges happen
- Trade-off: Complex insertion, O(1) get

#### 2. TreeSet-based (Simple)
- Just use SortedSet without caching
- Simple but O(n) for every getIntervals()

## Complexity Analysis

| Operation | Main Solution | Direct Management | TreeSet Only |
|-----------|---------------|-------------------|--------------|
| addNum | O(log n) | O(1) avg, O(k) worst | O(log n) |
| getIntervals (cached) | O(1) | O(k log k) for sort | O(n) |
| getIntervals (uncached) | O(n) | O(k log k) | O(n) |
| Space | O(n) | O(k) | O(n) |

Where:
- n = total numbers seen
- k = number of intervals (usually k << n)

## Follow-up Analysis

**Question:** What if there are lots of merges and few intervals?

**Answer:** Use Direct Interval Management:
- Maintain intervals directly instead of individual numbers
- O(1) average for addNum (just find/merge)
- O(k log k) for getIntervals (need to sort)
- Memory efficient: O(k) instead of O(n)

## Implementation Details

### Caching Strategy
```csharp
bool needUpdate = true;  // Flag to track cache validity
List<int[]> cached;     // Cached interval results

public int[][] GetIntervals() {
    if (!needUpdate) return cached;  // Fast path

    // Slow path - recalculate
    cached = RecalculateFromNumbers();
    needUpdate = false;
    return cached;
}
```

### Interval Merging Logic
When adding `x`:
- Check if `x-1` exists → merge with left interval
- Check if `x+1` exists → merge with right interval
- Handle special cases (bridging two intervals)

## Test Results
✅ All test cases pass:
- Basic functionality
- Duplicate handling
- Edge cases (empty, single element)
- Non-consecutive numbers