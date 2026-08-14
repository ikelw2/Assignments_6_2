class Program()
{
    static void Main(string[] args)
    {
        Solution mySolution = new();
        //int[] array = [1, 2, 3, 4];
        int[] array = [-1, 1, 0, -3, 3];
        //int[] array = [1, 2, 3, 4];
        //int[] array = [-1, 1, 0,-3,3];
        mySolution.ShowArray(array);

        int[] r = mySolution.ProductExceptSelf(array);

        mySolution.ShowArray(r);

    }


}

public class Solution
{
    public int[] ProductExceptSelf(int[] nums)
    {
        // add to prefix and suffix
        int[] prefixProducts = new int[nums.Length];
        int[] suffixProducts = new int[nums.Length];
        int[] combinedProducts = new int[nums.Length];

        // calculate running product of all elements from the beginning up to each index
        prefixProducts[0] = 1; // identity value at lowest index
        for (int i = 1; i < nums.Length; i++)
        {
            prefixProducts[i] = prefixProducts[i - 1] * nums[i - 1];
        }

        // calculate running product of all elements from the end back to each index
        suffixProducts[nums.Length - 1] = 1; // identity value at highest index
        for (int i = nums.Length - 2; i >= 0; i--)
        {
            suffixProducts[i] = suffixProducts[i + 1] * nums[i + 1];
        }

        // multiply the prefix and suffix products for each index
        for (int i = 0; i < nums.Length; i++)
        {
            combinedProducts[i] = prefixProducts[i] * suffixProducts[i];
        }

        return combinedProducts;
    }

    // --------------------------------------
    public int[] zProductExceptSelf(int[] nums) 
    {
        // 1. store relevant multiplicands in a stack ((x*x)-x) elements deep, which I think is x^2 complexity : (
        Stack<int> s = new();
        int maxReps = nums.Length * nums.Length;

        for (int i = 0; i < maxReps; i++) // for initial array of x elements, repeat this ((x*x)-x) times
        {
            if (i % (nums.Length + 1) != 0)
                s.Push(nums[(i % nums.Length)]);
        }
                                                                                Console.Write("    the stack is: ");
                                                                                foreach (int num in s)
                                                                                    Console.Write(num + " ");
                                                                                Console.WriteLine();
        // 2. conduct multiplications and storing in result array
        int[] result = new int[nums.Length];
        int y = nums.Length; 
        int mod = nums.Length - 1;
        
        for (int x = s.Count; x > 0; x--) // for initial array of x elements, repeat this ((x*x)-x) times
        {
            if (x % mod == 0)
            {
                y--;
                int temp = s.Pop();
                result[y] = temp;
                                                                                Console.Write($".  {temp}");
            }
            else
            {
                int temp = s.Pop();
                result[y] *= temp;
                                                                                Console.Write($"*{temp}");
            }
        }
                                                                                Console.ReadLine();
        return result;
    }
    // --------------------------------------








    /// /////////////////////////////////////////////////////////////////////////////////////////////////////////

    //public int[] ProductExceptSelf(int[] nums)
    //{
    //    // 1, 2, 3, 4
    //    // 2*3*4= 24, 1*3*4= 12, 1*2*4 = 8, 1*2*3 = 6  =>      24, 12, 8, 6

    //    //   a,     b,     c
    //    //  b*c,   a*c,   a*b 
    //    // 1*b*c, a*1*c, a*b*1
    //    // okay if I were to simply multiple each element with all others THEN divide by i that would be simple...  (two steps)

    //    // without going through all the elements, I will need to somehow LOOP to each element (sans one at each turn)... 
    //    // I could go through each loop WITHOUT using another LOOP, by using simple additions to shift along the array contiguously...
    //    // and skipping whenever the i was equal to that index...

    //    // start with 1st integer (need to go through array ONCE, although could be once and then after again once)
    //    // start at special character, let's call it i


    //    Stack<int> s = new();
    //    int maxReps = nums.Length * nums.Length; // for 123 = 9; // this is the limit, we will do LESS
    //    for (int i = 0; i < maxReps; i++) // repeat for 6 times if nums.Length == 2:  0, 1, 2, 3, 4, 5  ==with=mod==>  0, 1, 2, 0, 1, 2
    //    {
    //        // for 0(a), 1(b), 2(c) want to push 1, 2, 0, 2, 0, 1
    //        // _,1,2; 0,_,2; 0,1,_;
    //        //% 0,1,2  3,4,5, 6,7,8  => _, 1, 2, 3, _, 5, 6, 7, _ < 9
    //        //   0,1, 2,  3, 4,5
    //        if (i % (nums.Length + 1) != 0) // magic number for 123 equals 0, 4, 8, which are the parts I want to skip when pushing digits
    //            s.Push(nums[(i % nums.Length)]);
    //    }
    //    //Console.WriteLine(string.Join(", ", s));
    //    //Console.ReadLine();

    //    int[] result = new int[nums.Length];

    //    foreach (int num in s)
    //    {
    //        Console.Write(num + " ");
    //    }
    //    Console.WriteLine(); // 1234 => s is 321, 431, 431, 432

    //    int y = nums.Length; // start at nums.Length upon entering for loop 
    //    int mod = nums.Length - 1; // for 123 is 2 (2 elements) ==>  
    //    //Console.WriteLine("maxReps = " + maxReps);
    //    for (int x = s.Count; x > 0; x--) // if maxreps = 12... 01,23,45    0, 2, 4      234,134,124,123 ==> 6, 8, 12, 24
    //    {
    //        Console.WriteLine("y = " + y);
    //        if (x % mod == 0)
    //        {   
    //            y--;
    //            int temp = s.Pop();
    //            result[y] = temp;
    //            Console.Write($"#{x}# arr[{y}] = {temp}. ");
    //            Console.ReadLine();
    //        }
    //        else
    //        {
    //            int temp = s.Pop();
    //            result[y] *= temp;
    //            Console.Write($"#{x}# *= {temp} => {result[y]}. ");
    //        }
    //    }
    //    Console.WriteLine();

    //    return result;
    //}



    //-----------------------------------------------------------
    public void ShowArray(int[] nums) // used for admin/main to show contents of 'stack' and test functionality
    {
        //Console.Write(string.Join(", ", DataCache));
        Console.Write("   array is:  [");
        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write(nums[i]);
            if (i < (nums.Length - 1))
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine("] ");
    }

}