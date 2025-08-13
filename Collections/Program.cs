using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> s=new Stack<int>();
            s.Push(100);
            s.Push(200);
            s.Push(300);
            s.Push(400);
            s.Push(500);
            s.Push(600);
            Console.WriteLine("Stack elements are:");
            foreach (int i in s)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("POP element of a stack is:" + s.Pop());
            Console.WriteLine("PEEK element of a stack is:" + s.Peek());
            Console.WriteLine("My Stack elements are:");
            foreach (int i in s)
            {
                Console.WriteLine(i);
            }
            int[] arr = new int[6];
            s.CopyTo(arr,1);
            Console.WriteLine("My array elements are:");
            foreach(int i in arr)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("Stack contains 200:" + s.Contains(200));
            s.Clear();
            Console.WriteLine("Stack elements are cleared");
            Console.WriteLine("No.Of Stack elements:"+s.Count());
        }
    }
}
