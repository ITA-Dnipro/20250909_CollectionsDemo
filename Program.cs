namespace _20250909_CollectionsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            LinkedList<int> list1 = new LinkedList<int>();

            list1.AddFirst(123);
            list1.AddFirst(-13);
            list1.AddLast(333);

            LinkedListNode<int> node1 = new LinkedListNode<int>(765);

            list1.AddLast(node1);

            foreach (int i in list1)
            { 
                Console.WriteLine(i);
            }

            LinkedList<int> list2 = new LinkedList<int>();

            list1.Remove(node1);

            list2.AddLast(node1);


            Queue<double> q1 = new Queue<double>();



        }
    }
}
