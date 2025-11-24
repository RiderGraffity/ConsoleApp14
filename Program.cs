using System.Numerics;

namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write(" Hi write expression how 3*2*1*4 :");
                string input = Console.ReadLine();
                int counter = 0;
                foreach (var item in input)
                {
                    if (item == '+' || item == '-' || item == '/' || item == '=') {
                        Console.WriteLine("REEEEEEEEEEEEEEED EXAMPLE");
                        return;
                    }

                    if (item != '*')
                    {
                        counter++;
                    }

                }
                int[] arr = new int[counter];

                int result = 1;
                int index = 0;
                for (int i = 0; i < input.Length; i++)
                {
                    if (input[i] != '*')
                    {
                        arr[index++] = int.Parse(input[i].ToString());

                    }
                   

                }


                for(int i = 0;i <arr.Length; i++)
                {
                    result*=arr[i];
                }

                Console.WriteLine($"Result: {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error");
            }
        }
    }
}
