using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6_2_1;

internal class ArrayAsStack<T>
{
    public T[] DataCache { set; get; }
    public int Size { set; get; }
    public int MaxSize { private set; get; }
    public int TopOfStack { set; get; }
    //-----------------------------
    public ArrayAsStack() 
    {
        DataCache = new T[50];
        Size = 0;
        MaxSize = 50;
        TopOfStack = 0;
    }
    //-----------------------------
    public void UnorthodocShowValues() // used for admin/main to show contents of 'stack' and test functionality
    {
        //Console.Write(string.Join(", ", DataCache));
        Console.Write("   Stack is:  ");
        for (int i = 0; i <= Size; i++)
        {
            Console.Write(DataCache[i]);
            if (i < Size)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine();
    }
    //-----------------------------
    public bool Push(T value)
    {
        if (Size >= MaxSize)
        {
            Console.WriteLine("error - stack out of memory - need space for more than 50 elements.");
            return false;
        }
        Size++;
        TopOfStack++;
        DataCache[TopOfStack] = value;
        return true;
    }
    //-----------------------------
    public T Pop()
    {
        if (Size <= 0)
        {
            Console.WriteLine("pop error - stack empty.");
            return default(T); // null;
        }
        Size--;
        var index = TopOfStack; 
        TopOfStack--;
        return DataCache[index];
    }
    //-----------------------------
    public T Peek()
    {
        if (Size <= 0)
        {
            Console.WriteLine("peek error - stack empty.");
            return default(T); // null;
        }
        return DataCache[TopOfStack];
    }
    //-----------------------------
    //public void Clear()
    //{
    //    if (Size <= 0)
    //    {
    //        Console.WriteLine("clear error - stack empty.");
    //        return;
    //    }
    //    for (int i = 0; i < DataCache.Length; i++)
    //    }
    //        DataCache[i] = default(T); // null  ///////////////// it didn't like this...
    //    }     
    //}
}
