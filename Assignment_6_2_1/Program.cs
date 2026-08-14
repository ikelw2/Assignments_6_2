// 1.Write a C# program to implement a stack by using array with push and pop operations.
using Assignment_6_2_1;

class Program()
{
    static void Main(string[] args)
    {
        do 
        {
            Console.Clear();

            ArrayAsStack<int> myStack = new ArrayAsStack<int>();
            myStack.UnorthodocShowValues();

            myStack.Push(50);
            myStack.Push(51);
            myStack.Push(343);

            myStack.UnorthodocShowValues();
            Console.WriteLine($"     peeking we get: " + myStack.Peek());

            Console.WriteLine($"     popping we get: " + myStack.Pop());
            Console.WriteLine($"     myStack.Pop(); => " + myStack.Pop());


            myStack.UnorthodocShowValues();

            Console.WriteLine("\nESC to exit.");
        } while (Console.ReadKey(true).Key != ConsoleKey.Escape); 
        

    }
}