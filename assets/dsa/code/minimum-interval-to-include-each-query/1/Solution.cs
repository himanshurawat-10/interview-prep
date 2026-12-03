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
namespace nc.p1851.a1 {
public class Solution {
    public int[] MinInterval(int[][] intervals, int[] queries) {
        var events = new List<int[]>();
        // Create events for intervals
        for (int i = 0; i < intervals.Length; i++) {
            events.Add(new int[] { intervals[i][0], 0, intervals[i][1] - intervals[i][0] + 1, i });
            events.Add(new int[] { intervals[i][1], 2, intervals[i][1] - intervals[i][0] + 1, i });
        }

        // Create events for queries
        for (int i = 0; i < queries.Length; i++) {
            events.Add(new int[] { queries[i], 1, i });
        }
        // Sort by time and type (end before query)
        events.Sort((a, b) => a[0] == b[0] ? a[1].CompareTo(b[1]) : a[0].CompareTo(b[0]));

        int[] ans = new int[queries.Length];
        Array.Fill(ans, -1);
        // Min heap storing [size, index]
        var pq = new PriorityQueue<(int size, int idx), int>();
        var inactive = new bool[intervals.Length];

        foreach (var e in events) {
            if (e[1] == 0) { // Interval start
                pq.Enqueue((e[2], e[3]), e[2]);
            } else if (e[1] == 2) { // Interval end
                inactive[e[3]] = true;
            } else {
                int queryIdx = e[2];
                while (pq.Count > 0 && inactive[pq.Peek().idx]) {
                    pq.Dequeue();
                }
                if (pq.Count > 0) {
                    ans[queryIdx] = pq.Peek().size;
                }
            }
        }

        return ans;
    }
}

public class TreeNode { public int val; public TreeNode left,right; public TreeNode(int val=0,TreeNode left=null,TreeNode right=null){this.val=val;this.left=left;this.right=right;} }
public class ListNode { public int val; public ListNode next; public ListNode(int val=0,ListNode next=null){this.val=val;this.next=next;} }
public class Node { public int val; public Node next,random; public IList<Node> neighbors; public Node(){neighbors=new List<Node>();} public Node(int v){val=v;neighbors=new List<Node>();} public Node(int v,List<Node> n){val=v;neighbors=n;} }
public class Interval { public int start,end; public Interval(int s=0,int e=0){start=s;end=e;} }
}