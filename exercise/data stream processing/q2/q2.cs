using System;
using System.Collections.Generic;
using System.Linq;

public class StreamChecker {
    private TrieNode root;
    private List<char> stream;

    public StreamChecker(string[] words) {
        root = new TrieNode();
        stream = new List<char>();

        // Build trie with words reversed
        foreach (string word in words) {
            TrieNode node = root;
            for (int i = word.Length - 1; i >= 0; i--) {
                int idx = word[i] - 'a';
                if (node.children[idx] == null) {
                    node.children[idx] = new TrieNode();
                }
                node = node.children[idx];
            }
            node.isWord = true;
        }
    }

    public bool Query(char letter) {
        stream.Add(letter);

        // Check all possible suffixes
        TrieNode node = root;

        // Traverse from the end (newest character) backwards
        for (int i = stream.Count - 1; i >= 0 && i >= stream.Count - 200; i--) {
            char c = stream[i];
            int idx = c - 'a';

            if (node.children[idx] == null) {
                return false; // No match
            }

            node = node.children[idx];

            if (node.isWord) {
                return true; // Found a word
            }
        }

        return false;
    }
}

public class TrieNode {
    public TrieNode[] children;
    public bool isWord;

    public TrieNode() {
        children = new TrieNode[26];
        isWord = false;
    }
}