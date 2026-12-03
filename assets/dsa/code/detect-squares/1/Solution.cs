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
namespace nc.p2013.a1 {
public class CountSquares {
    private Dictionary<int, Dictionary<int, int>> ptsCount;

    public CountSquares() {
        ptsCount = new Dictionary<int, Dictionary<int, int>>();
    }

    public void Add(int[] point) {
        int x = point[0], y = point[1];
        if (!ptsCount.ContainsKey(x)) {
            ptsCount[x] = new Dictionary<int, int>();
        }
        if (!ptsCount[x].ContainsKey(y)) ptsCount[x][y] = 0;
        ptsCount[x][y]++;
    }

    public int Count(int[] point) {
        int res = 0;
        int x1 = point[0], y1 = point[1];

        if (!ptsCount.ContainsKey(x1)) return res;

        foreach (var kv in ptsCount[x1]) {
            int y2 = kv.Key, cnt = kv.Value;
            int side = y2 - y1;
            if (side == 0) continue;

            int x3 = x1 + side, x4 = x1 - side;

            res += cnt *
                   (ptsCount.ContainsKey(x3) &&
                    ptsCount[x3].ContainsKey(y1) ? ptsCount[x3][y1] : 0) *
                   (ptsCount.ContainsKey(x3) &&
                    ptsCount[x3].ContainsKey(y2) ? ptsCount[x3][y2] : 0);

            res += cnt *
                   (ptsCount.ContainsKey(x4) &&
                    ptsCount[x4].ContainsKey(y1) ? ptsCount[x4][y1] : 0) *
                   (ptsCount.ContainsKey(x4) &&
                    ptsCount[x4].ContainsKey(y2) ? ptsCount[x4][y2] : 0);
        }

        return res;
    }
}

public class TreeNode { public int val; public TreeNode left,right; public TreeNode(int val=0,TreeNode left=null,TreeNode right=null){this.val=val;this.left=left;this.right=right;} }
public class ListNode { public int val; public ListNode next; public ListNode(int val=0,ListNode next=null){this.val=val;this.next=next;} }
public class Node { public int val; public Node next,random; public IList<Node> neighbors; public Node(){neighbors=new List<Node>();} public Node(int v){val=v;neighbors=new List<Node>();} public Node(int v,List<Node> n){val=v;neighbors=n;} }
public class Interval { public int start,end; public Interval(int s=0,int e=0){start=s;end=e;} }
}