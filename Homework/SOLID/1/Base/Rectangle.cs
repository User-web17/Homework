using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.SOLID._1
{
    public class Rectangle : IShape
    {
        public int A { get; set; }
        public int B { get; set; }

        public Rectangle(int a, int b)
        {
            A = a;
            B = b;
        }
        public void Draw()
        {
            for (int i = 0; i < A; i++)
            {
                for (int j = 0; j < B; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
