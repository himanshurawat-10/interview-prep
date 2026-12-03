/*
MIT License

Copyright (c) 2022 neetcode-gh

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

Reference: https://github.com/neetcode-gh/leetcode
Commit: 2736633bf3d8a81115b10f299306be91cf822f39
*/
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Numerics;
namespace nc.p0127.a3 {
public class Solution {
    public int LadderLength(string beginWord, string endWord, IList<string> wordList) {
        if (!wordList.Contains(endWord) || beginWord == endWord)
            return 0;
        int m = wordList[0].Length;
        HashSet<string> wordSet = new HashSet<string>(wordList);
        Queue<string> qb = new Queue<string>(), qe = new Queue<string>();
        Dictionary<string, int> fromBegin = new Dictionary<string, int>(),
                                fromEnd = new Dictionary<string, int>();
        qb.Enqueue(beginWord);
        qe.Enqueue(endWord);
        fromBegin[beginWord] = 1;
        fromEnd[endWord] = 1;

        while (qb.Count > 0 && qe.Count > 0) {
            if (qb.Count > qe.Count) {
                var tempQ = qb;
                qb = qe;
                qe = tempQ;
                var tempMap = fromBegin;
                fromBegin = fromEnd;
                fromEnd = tempMap;
            }
            int size = qb.Count;
            for (int k = 0; k < size; k++) {
                string word = qb.Dequeue();
                int steps = fromBegin[word];
                for (int i = 0; i < m; i++) {
                    for (char c = 'a'; c <= 'z'; c++) {
                        if (c == word[i])
                            continue;
                        string nei = word.Substring(0, i) +
                                     c + word.Substring(i + 1);
                        if (!wordSet.Contains(nei))
                            continue;
                        if (fromEnd.ContainsKey(nei))
                            return steps + fromEnd[nei];
                        if (!fromBegin.ContainsKey(nei)) {
                            fromBegin[nei] = steps + 1;
                            qb.Enqueue(nei);
                        }
                    }
                }
            }
        }
        return 0;
    }
}

public class TreeNode { public int val; public TreeNode left,right; public TreeNode(int val=0,TreeNode left=null,TreeNode right=null){this.val=val;this.left=left;this.right=right;} }
public class ListNode { public int val; public ListNode next; public ListNode(int val=0,ListNode next=null){this.val=val;this.next=next;} }
public class Node { public int val; public Node next,random; public IList<Node> neighbors; public Node(){neighbors=new List<Node>();} public Node(int v){val=v;neighbors=new List<Node>();} public Node(int v,List<Node> n){val=v;neighbors=n;} }
public class Interval { public int start,end; public Interval(int s=0,int e=0){start=s;end=e;} }
}