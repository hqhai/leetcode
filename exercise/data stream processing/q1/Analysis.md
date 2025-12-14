# Phân Tích Độ Phức Tạp và Tối Ưu Hóa

## 1. Độ phức tạp O(log k) giải thích chi tiết

Khi làm việc với heap (PriorityQueue):

```
            100
          /    \
        50      90
       /  \    /  \
      30  40  80  85
```

- **Chiều cao = log₂(k)**
- Với k=8: height=3
- Mỗi thao tác enqueue/dequeue cần duy trì heap property
- Worst case: di chuyển từ leaf đến root hoặc ngược lại

## 2. So sánh các phương pháp

| Phương pháp | Add | Space | Khi nào nên dùng |
|-------------|-----|-------|------------------|
| **Min-Heap** | O(log k) | O(k) | Tổng thể (best choice) |
| **Array + Sort** | O(k log k) | O(k) | k rất nhỏ (< 10) |
| **QuickSelect** | O(n) | O(n) | Batch operations |
| **Balanced BST** | O(log k) | O(k) | Cần range queries |

## 3. Khi nào heap không phải là lựa chọn tốt nhất?

### Trường hợp 1: k rất nhỏ (k < 10)
```csharp
// Với k=3, insertion sort có thể nhanh hơn
int[] top3 = new int[3];
// Insert và duy trì mảng đã sort
// O(1) - O(3) = O(1) thực tế
```

### Trường hợp 2: Giá trị có giới hạn nhỏ
```csharp
// Nếu -1000 <= val <= 1000
int[] frequency = new int[2001];
// Counting sort - O(1) update
```

### Trường hợp 3: Batch operations
```csharp
// Nếu cần add nhiều giá trị cùng lúc
// Nên thu thập và sort một lần
List<int> batch = new List<int>();
// Add nhiều items...
batch.Sort();
// O(n log n) thay vì n*O(log k)
```

## 4. Memory optimization

```csharp
// Thay vì lưu full value, có thể dùng:
public struct KthValue {
    public short Value; // -32,768 to 32,767
    public uint Timestamp; // Cho tieu chuan hoa
}
```

## 5. Real-world considerations

### Cache optimization
- Min-heap có locality kém (truy cập ngẫu nhiên)
- Array có locality tốt hơn

### Branch prediction
```csharp
// Tốt hơn:
if (val > minHeap.Peek()) {
    // Branch thường được dự đoán đúng cho uniform data
}

// Kém hơn:
if (minHeap.Count > k) {
    // Harder to predict
}
```

## 6. Kết luận

**Min-heap với O(log k) là optimal cho:**
- k thay đổi linh hoạt
- Stream operations liên tục
- Cần guaranteed performance

**Alternatives khi:**
- k rất nhỏ → Array + insertion sort
- Domain values có giới hạn → Counting sort
- Batch operations → QuickSelect/Merge sort