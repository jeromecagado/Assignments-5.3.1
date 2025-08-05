namespace Assignments_5._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
       
            int[] input = [1, 0, 0, 0, 1];
            int val = 2;

            Console.WriteLine($"{val} plants {(IsPlanted(input, val) ? "can be planted" : "cannot be planted")}");

        }

        static bool IsPlanted(int[] flowerbed, int n)
        {
            int l = 0;
            int r = 1;

            while (l < flowerbed.Length)
            {
                if ((r - l) == 1)
                {
                    if ((flowerbed[l] == 1) || (flowerbed[r] == 1))
                    {
                        l = r;
                    }
                    else
                    {
                        n--;
                        flowerbed[r] = 1;
                        l = r;
                    }
                }
                r++;
            }
            return n == 0;
        }
    }
}
