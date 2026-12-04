/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {    
    public ListNode MergeKLists(ListNode[] lists) {
        int lo = 0, hi = lists.Length - 1;

        return MergeKLists(lo, hi, lists);
    }

    private ListNode MergeKLists(int lo, int hi, ListNode[] lists){
        if(lo == hi){
            return lists[lo];
        }
        if(lo > hi) {
            return null;
        }

        int pivot = lo + (hi - lo) / 2;
        return MergeLists(MergeKLists(lo, pivot, lists), MergeKLists(pivot + 1, hi, lists));
    }
    private ListNode MergeLists(ListNode l1, ListNode l2){
        
        ListNode tempNode = new ListNode();
        ListNode rootNode = tempNode;

        while(l1 != null && l2 != null){
            if(l1.val <= l2.val){
                tempNode.next = l1;
                l1 = l1.next;
            } else {
                tempNode.next = l2;
                l2 = l2.next;
            }
            tempNode = tempNode.next;
        }

        if(l1 != null){
            tempNode.next = l1;
        }

        if(l2 != null){
            tempNode.next = l2;
        }

        return rootNode.next;
    }
}
