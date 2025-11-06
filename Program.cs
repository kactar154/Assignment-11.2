
using System.Xml.Linq;
using Assignment_11._2;

//Question 1
int MaxProfit(int[] prices)
{
    int n = prices.Length;
    int minprice = int.MaxValue;
    int bestprice = 0;
    for (int i = 0; i < n; i++)
    {
        if (prices[i] < minprice)
            minprice = prices[i];
        else if (prices[i] - minprice > bestprice)
            bestprice = prices[i] - minprice;
    }
    return bestprice;
}
int[] array = [7, 1, 5, 3, 6, 4];
Console.WriteLine("Maximum Profit: " + MaxProfit(array));

// Question 2
ListNode ReverseList(ListNode head)
    {
        ListNode prev = null;
        ListNode current = head;
        ListNode nextNode = null;

        while (current != null)
        {
            nextNode = current.next; // Save the next node
            current.next = prev; // Reverse the link
            prev = current; // Move pointers one position ahead
            current = nextNode;
        }

        // 'prev' now points to the new head of the reversed list
        return prev;
    }
ListNode head = new ListNode(1);
head.next = new ListNode(2);
head.next.next = new ListNode(3);
head.next.next.next = new ListNode(4)
{
    next = new ListNode(5) // way to simplify code???
};
printList(head);
head = ReverseList(head);
printList(head);

static void printList(ListNode node)
{
    while (node != null)
    {
        Console.Write("" + node.data);
        if (node.next != null)
            Console.Write(" -> ");
        node = node.next;
    }
    Console.WriteLine();
}