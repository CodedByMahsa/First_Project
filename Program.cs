using System;

namespace Snake
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            int Num1 = int.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            int Num2 = int.Parse(Console.ReadLine());
            int Number = 1;
            int KeepNumber = 0;
            for (int i = 0; i < Num1; )
            {
                i++;
                for (int j = 0; j < Num2; j++)
                {
                    Console.Write(" {0} ",Number);
                    Number++;
                }
                i++;
                if (i > Num1)
                    break;
                Console.WriteLine();
                KeepNumber += Num2 * 2;
                int NextNumber = KeepNumber;
                Number = KeepNumber + 1;
                for (int k = 0; k < Num2; k++)
                {
                    Console.Write(" {0} ",NextNumber);
                    NextNumber--;
                }
                Console.WriteLine();

                
            }

        }
    }
}
