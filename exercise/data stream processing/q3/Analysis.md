# Phân Tích Bài Toán Data Stream Intervals

## Vấn đề cần giải quyết
- Nhận các số nguyên theo luồng (stream)
- Duy trì các khoảng liên tiếp (intervals)
- Trả về danh sách các khoảng không giao nhau (disjoint intervals)

## Các phương pháp tiếp cận

### Method 1: SortedSet + Lazy Merging
**Ưu điểm:**
- Insert O(log n)
- Dễ implement
- Duy trì thứ tự tự động

**Nhược điểm:**
- getIntervals cần O(n) để duyệt và merge
- Memory O(n)

### Method 2: TreeSet of Intervals
**Ý tưởng:** Lưu trữ trực tiếp intervals thay vì individual numbers

**Ưu điểm:**
- getIntervals O(1) - chỉ cần trả về intervals hiện tại
- Memory O(k) với k = số lượng intervals

**Nhược điểm:**
- addNum phức tạp hơn - cần tìm vị trí chèn và merge
- Implement tricky hơn

### Method 3: Hybrid Approach (Best)
**Kết hợp cả hai:**
- Dùng SortedSet cho các số đã seen
- Dùng List cho các intervals (lazy update)
- Chỉ merge khi getIntervals được gọi

## Cấu trúc dữ liệu lựa chọn
```
SortedSet<int> numbers - lưu tất cả các số đã seen
List<int[]> intervals - cache của intervals, chỉ cập nhật khi cần
bool needUpdate - flag để biết khi nào cần merge lại
```

## Thuật toán
1. **addNum(value):**
   - Thêm vào SortedSet
   - Đặt needUpdate = true

2. **getIntervals():**
   - Nếu needUpdate = false, trả về cache
   - Ngược lại:
     - Duyệt SortedSet để tạo intervals
     - Cache kết quả
     - needUpdate = false
     - Trả về intervals

## Độ phức tạp
- addNum: O(log n)
- getIntervals (cache miss): O(n)
- getIntervals (cache hit): O(1)

Với constraintgetIntervals <= 100, approach này hiệu quả!