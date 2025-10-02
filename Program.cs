using System;
using System.Collections.Generic;

namespace Assignment6._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Problem 1: Custom Single Linked List for Houses
            Console.WriteLine("=== Problem 1: Linked List of Houses ===");
            HouseLinkedList houses = new HouseLinkedList();
            houses.AddHouse(101, "123 Main St", "Ranch");
            houses.AddHouse(102, "456 Oak Ave", "Colonial");
            houses.AddHouse(103, "789 Pine Rd", "Townhouse");

            Console.Write("Enter house number to search: ");
            int searchNum = int.Parse(Console.ReadLine() ?? "0");
            HouseNode found = houses.SearchHouse(searchNum);
            if (found != null)
                Console.WriteLine($"Found: {found.Number}, {found.Address}, {found.Type}");
            else
                Console.WriteLine("House not found.");
            Console.WriteLine();

            // Problem 2: Explore LinkedList<T>
            Console.WriteLine("=== Problem 2: Built-in LinkedList<T> ===");
            LinkedList<string> list = new LinkedList<string>();
            list.AddLast("Alpha");
            list.AddLast("Beta");
            list.AddLast("Gamma");
            Console.WriteLine("LinkedList contents:");
            foreach (var item in list)
                Console.WriteLine(item);
            Console.WriteLine();

            // Problem 3: Move Zeroes
            Console.WriteLine("=== Problem 3: Move Zeroes in Array ===");
            Console.Write("Enter array elements (space-separated): ");
            var parts = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int[] nums = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
                nums[i] = int.Parse(parts[i]);

            MoveZeroes(nums);

            Console.WriteLine("Output array:");
            Console.WriteLine(string.Join(" ", nums));

            Console.WriteLine("\nAll problems solved. Press any key to exit.");
            Console.ReadKey();
        }

        // ---------- Problem 1: Custom Singly Linked List ----------
        public class HouseNode
        {
            public int Number;
            public string Address;
            public string Type;
            public HouseNode Next;

            public HouseNode(int number, string address, string type)
            {
                Number = number;
                Address = address;
                Type = type;
                Next = null;
            }
        }

        public class HouseLinkedList
        {
            private HouseNode head;

            public void AddHouse(int number, string address, string type)
            {
                HouseNode newNode = new HouseNode(number, address, type);
                if (head == null)
                {
                    head = newNode;
                }
                else
                {
                    HouseNode current = head;
                    while (current.Next != null)
                        current.Next = current.Next;
                    current.Next = newNode;
                }
            }

            public HouseNode SearchHouse(int number)
            {
                HouseNode current = head;
                while (current != null)
                {
                    if (current.Number == number)
                        return current;
                    current = current.Next;
                }
                return null;
            }
        }

        // ---------- Problem 3: Move Zeroes ----------
        static void MoveZeroes(int[] nums)
        {
            int index = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] != 0)
                {
                    nums[index] = nums[i];
                    if (i != index)
                        nums[i] = 0;
                    index++;
                }
            }
        }
    }
}
