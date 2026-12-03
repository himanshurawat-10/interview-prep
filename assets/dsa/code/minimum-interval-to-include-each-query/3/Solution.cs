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
namespace nc.p1851.a3 {
public class SegmentTree {
    public int n;
    public int[] tree;
    public int[] lazy;

    public SegmentTree(int N) {
        this.n = N;
        tree = new int[4 * N];
        lazy = new int[4 * N];
        Array.Fill(tree, int.MaxValue);
        Array.Fill(lazy, int.MaxValue);
    }

    public void Propagate(int treeidx, int lo, int hi) {
        if (lazy[treeidx] != int.MaxValue) {
            tree[treeidx] = Math.Min(tree[treeidx], lazy[treeidx]);
            if (lo != hi) {
                lazy[2 * treeidx + 1] = Math.Min(lazy[2 * treeidx + 1], lazy[treeidx]);
                lazy[2 * treeidx + 2] = Math.Min(lazy[2 * treeidx + 2], lazy[treeidx]);
            }
            lazy[treeidx] = int.MaxValue;
        }
    }

    public void Update(int treeidx, int lo, int hi, int left, int right, int val) {
        Propagate(treeidx, lo, hi);
        if (lo > right || hi < left) return;
        if (lo >= left && hi <= right) {
            lazy[treeidx] = Math.Min(lazy[treeidx], val);
            Propagate(treeidx, lo, hi);
            return;
        }
        int mid = (lo + hi) / 2;
        Update(2 * treeidx + 1, lo, mid, left, right, val);
        Update(2 * treeidx + 2, mid + 1, hi, left, right, val);
        tree[treeidx] = Math.Min(tree[2 * treeidx + 1], tree[2 * treeidx + 2]);
    }

    public int Query(int treeidx, int lo, int hi, int idx) {
        Propagate(treeidx, lo, hi);
        if (lo == hi) return tree[treeidx];
        int mid = (lo + hi) / 2;
        if (idx <= mid) return Query(2 * treeidx + 1, lo, mid, idx);
        else return Query(2 * treeidx + 2, mid + 1, hi, idx);
    }

    public void Update(int left, int right, int val) {
        Update(0, 0, n - 1, left, right, val);
    }

    public int Query(int idx) {
        return Query(0, 0, n - 1, idx);
    }
}

public class Solution {
    public int[] MinInterval(int[][] intervals, int[] queries) {
        List<int> points = new List<int>();
        foreach (var interval in intervals) {
            points.Add(interval[0]);
            points.Add(interval[1]);
        }
        foreach (var q in queries) {
            points.Add(q);
        }
        points.Sort();
        points = new List<int>(new HashSet<int>(points));
        Dictionary<int, int> compress = new Dictionary<int, int>();
        for (int i = 0; i < points.Count; i++) {
            compress[points[i]] = i;
        }
        SegmentTree segTree = new SegmentTree(points.Count);
        foreach (var interval in intervals) {
            int start = compress[interval[0]];
            int end = compress[interval[1]];
            int length = interval[1] - interval[0] + 1;
            segTree.Update(start, end, length);
        }
        int[] ans = new int[queries.Length];
        for (int i = 0; i < queries.Length; i++) {
            int idx = compress[queries[i]];
            int res = segTree.Query(idx);
            ans[i] = (res == int.MaxValue) ? -1 : res;
        }
        return ans;
    }
}

public class TreeNode { public int val; public TreeNode left,right; public TreeNode(int val=0,TreeNode left=null,TreeNode right=null){this.val=val;this.left=left;this.right=right;} }
public class ListNode { public int val; public ListNode next; public ListNode(int val=0,ListNode next=null){this.val=val;this.next=next;} }
public class Node { public int val; public Node next,random; public IList<Node> neighbors; public Node(){neighbors=new List<Node>();} public Node(int v){val=v;neighbors=new List<Node>();} public Node(int v,List<Node> n){val=v;neighbors=n;} }
public class Interval { public int start,end; public Interval(int s=0,int e=0){start=s;end=e;} }
}