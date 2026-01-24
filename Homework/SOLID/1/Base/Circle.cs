using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.SOLID._1
{
    public class Circle : IShape
    {
        public int R { get; set; }
        public Circle(int r)
        {
            R = r;
        }
        public void Draw()
        {

        }
    }
}
