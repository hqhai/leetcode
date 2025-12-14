# Stream Checker - Suffix Detection

## Problem Description
Design a data structure that accepts a stream of characters and checks if any suffix of the stream matches a word from a given list of words.

## Solution Approach: Reversed Trie

The key insight is to use a **Trie data structure with reversed words**:

1. **Why Reversed Trie?**
   - We need to check suffixes efficiently
   - By storing words in reverse order, suffix checking becomes prefix checking
   - Example: word "kl" stored as "lk" in trie, so suffix "kl" becomes prefix "lk" when traversed backward

2. **Algorithm:**
   - **Initialization**: Insert all words into trie in reverse order
     - "cd" → "dc"
     - "f" → "f"
     - "kl" → "lk"

   - **Query**: For each new character:
     - Add to stream
     - Traverse trie backward from newest character
     - Return true if any word node is reached

3. **Example Walkthrough**:
   ```
   Stream after queries: "a", "ab", "abc", "abcd"

   Query 'd':
   - Stream = "abcd"
   - Check suffixes backwards: 'd' → 'c' → 'b' → 'a'
   - Path: root→'d'→'c' (word node found!)
   - Return true (suffix "cd" matches)
   ```

## Implementation Details

### Data Structure
```csharp
class TrieNode {
    TrieNode[] children = new TrieNode[26];  // For 26 letters
    bool isWord;  // Marks end of a word
}
```

### Key Methods
- **InsertReversed(word)**: Insert word into trie from end to beginning
- **Query(letter)**: Check all possible suffixes by traversing trie backward

## Complexity Analysis

| Operation | Time | Space |
|-----------|------|-------|
| Initialize | O(Σ|word|) | O(Σ|word|) |
| Query | O(L) where L = min(stream length, 200) | O(S) where S = stream length |

## Important Notes

1. **Stream Limiting**: We only need to check last 200 characters (problem constraint)
2. **Early Termination**: Stop traversal if path doesn't exist
3. **Multiple Matches**: Return true on first match found

## Test Results

The implementation correctly identifies suffix matches:
- "abcd" ✓ matches "cd"
- "abcdef" ✓ matches "f"
- "abcdefghijkl" ✓ matches "kl"

Note: There appears to be an error in the problem's expected output - querying 'l' should return true since "kl" is a valid suffix.