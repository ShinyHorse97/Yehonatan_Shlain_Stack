using System;
//using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unit4.CollectionsLib;

namespace Yehonatan_Shlain_Stack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> s = new Stack<int>();
            s.Push(1);
            s.Push(2);
            s.Push(3);
            s.Push(4);
            s.Push(5);
            Console.WriteLine(string.Join(",", s));
            Stack<int> reversed = Targil1(s);
            Console.WriteLine(string.Join(",", reversed));

            Stack<int> reversedTwice = Targil2(s);
            Console.WriteLine(string.Join(",", reversedTwice));
        }
        public static Stack<int> Targil1(Stack<int> s)
        {
            Stack<int> temp = new Stack<int>();
            while (!s.IsEmpty())
            {
                temp.Push(s.Pop());
            }
            return temp;
        }

        public static Stack<int> Targil2(Stack<int> s)
        {
            Stack<int> temp = new Stack<int>();
            Stack<int> reversed = new Stack<int>();
            while (!s.IsEmpty())
            {
                temp.Push(s.Pop());
            }
            while (!temp.IsEmpty())
            {
                int value = temp.Pop();
                reversed.Push(value);
                s.Push(value);
            }
            return reversed;
        }
    }
}
