//namespace ADV_C__02
//{
//    class Program
//    {
//        static void Main()
//        {
//            string[] first = Console.ReadLine().Split();
//            int n = int.Parse(first[0]);
//            int q = int.Parse(first[1]);

//            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//            for (int i = 0; i < q; i++)
//            {
//                int x = int.Parse(Console.ReadLine());
//                int count = 0;
//                foreach (int num in arr)
//                {
//                    if (num > x) count++;
//                }
//                Console.WriteLine(count);
//            }
//        }
//    }
//}

///////////////////////////2//////////////////////////////////////////////////////////

//using System;

//class Program
//{
//    static void Main()
//    {
//        int n = int.Parse(Console.ReadLine());
//        int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//        bool isPalindrome = true;
//        for (int i = 0; i < n / 2; i++)
//        {
//            if (arr[i] != arr[n - i - 1])
//            {
//                isPalindrome = false;
//                break;
//            }
//        }

//        Console.WriteLine(isPalindrome ? "YES" : "NO");
//    }
//}

/////////////////////////////////////////////3///////////////////////////////////
//using System;

//class Program
//{
//    static void ReverseQueue(Queue<int> q)
//    {
//        Stack<int> st = new Stack<int>();
//        while (q.Count > 0)
//            st.Push(q.Dequeue());

//        while (st.Count > 0)
//            q.Enqueue(st.Pop());
//    }

//    static void Main()
//    {
//        Queue<int> q = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
//        ReverseQueue(q);
//        Console.WriteLine(string.Join(" ", q));
//    }
//}

//////////////////////////////////////////////4////////////////////////////////

//using System;

//class Program
//{
//    static bool IsBalanced(string str)
//    {
//        Stack<char> stack = new Stack<char>();
//        foreach (char ch in str)
//        {
//            if (ch == '(' || ch == '[' || ch == '{')
//                stack.Push(ch);
//            else
//            {
//                if (stack.Count == 0) return false;

//                char top = stack.Pop();
//                if ((ch == ')' && top != '(') ||
//                    (ch == ']' && top != '[') ||
//                    (ch == '}' && top != '{'))
//                    return false;
//            }
//        }
//        return stack.Count == 0;
//    }

//    static void Main()
//    {
//        string input = Console.ReadLine();
//        Console.WriteLine(IsBalanced(input) ? "Balanced" : "Not Balanced");
//    }
//}

////////////////////////////////////////5///////////////////////////////////////////

//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] arr = { 1, 2, 2, 3, 4, 4, 5 };
//        int[] result = arr.Distinct().ToArray();
//        Console.WriteLine(string.Join(" ", result));
//    }
//}

////////////////////////////////////////////////6//////////////////////////////////////
//using System;
//using System.Collections;
//class Program
//{
//    static void Main()
//    {
//        ArrayList list = new ArrayList() { 1, 2, 3, 4, 5, 6 };
//        list.RemoveAll(x => (int)x % 2 != 0);
//        foreach (var item in list)
//            Console.Write(item + " ");
//    }
//}

//static class Extensions
//{
//    public static void RemoveAll(this ArrayList list, Predicate<object> match)
//    {
//        for (int i = list.Count - 1; i >= 0; i--)
//            if (match(list[i]))
//                list.RemoveAt(i);
//    }
//}

/////////////////////////////////////////7////////////////////////////////////////////

//using System;
//using System.Collections;

//class Program
//{
//    static void Main()
//    {
//        Queue q = new Queue();
//        q.Enqueue(1);
//        q.Enqueue("Apple");
//        q.Enqueue(5.28);

//        foreach (var item in q)
//            Console.WriteLine(item);
//    }
//}

///////////////////////////////////////8////////////////////////////////

//using System;


//class Program
//{
//    static void Main()
//    {
//        Stack<int> st = new Stack<int>();
//        st.Push(10);
//        st.Push(20);
//        st.Push(30);
//        st.Push(40);
//        st.Push(50);

//        Console.Write("Enter target: ");
//        int target = int.Parse(Console.ReadLine());

//        int count = 0;
//        bool found = false;

//        foreach (var item in st)
//        {
//            count++;
//            if (item == target)
//            {
//                Console.WriteLine($"Target was found successfully and the count = {count}");
//                found = true;
//                break;
//            }
//        }
//        if (!found) Console.WriteLine("Target was not found");
//    }
//}

/////////////////////////////////////////9//////////////////////////////////////

//using System;


//class Program
//{
//    static void Main()
//    {
//        int[] arr1 = { 1, 2, 3, 4, 4 };
//        int[] arr2 = { 10, 4, 4 };

//        Dictionary<int, int> map = new Dictionary<int, int>();
//        foreach (int num in arr1)
//        {
//            if (!map.ContainsKey(num)) map[num] = 0;
//            map[num]++;
//        }

//        List<int> result = new List<int>();
//        foreach (int num in arr2)
//        {
//            if (map.ContainsKey(num) && map[num] > 0)
//            {
//                result.Add(num);
//                map[num]--;
//            }
//        }

//        Console.WriteLine("[" + string.Join(", ", result) + "]");
//    }
//}

//////////////////////////////////////10///////////////////////////////////////

//using System;


//class Program
//{
//    static void Main()
//    {
//        int[] arr = { 1, 2, 3, 7, 5 };
//        int target = 12;

//        int start = 0, sum = 0;
//        for (int end = 0; end < arr.Length; end++)
//        {
//            sum += arr[end];
//            while (sum > target && start <= end)
//                sum -= arr[start++];

//            if (sum == target)
//            {
//                List<int> subList = new List<int>();
//                for (int i = start; i <= end; i++)
//                    subList.Add(arr[i]);
//                Console.WriteLine("[" + string.Join(", ", subList) + "]");
//                return;
//            }
//        }
//        Console.WriteLine("No sublist found");
//    }
//}

//////////////////////////////////11/////////////////////////////////////

//using System;


//class Program
//{
//    static Queue<int> ReverseFirstK(Queue<int> q, int k)
//    {
//        Stack<int> st = new Stack<int>();
//        for (int i = 0; i < k; i++)
//            st.Push(q.Dequeue());

//        Queue<int> newQueue = new Queue<int>();
//        while (st.Count > 0)
//            newQueue.Enqueue(st.Pop());

//        while (q.Count > 0)
//            newQueue.Enqueue(q.Dequeue());

//        return newQueue;
//    }

//    static void Main()
//    {
//        Queue<int> q = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
//        int k = 3;
//        var result = ReverseFirstK(q, k);
//        Console.WriteLine("[" + string.Join(", ", result) + "]");
//    }
//}

