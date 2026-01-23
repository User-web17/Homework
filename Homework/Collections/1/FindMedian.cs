using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;

namespace Homework.Collections._1
{
    public class FindMedian<T> where T : IComparable<T>
    {
        public bool CheckType(IEnumerable<T> source)
        {
            if (source == null)
            {
                throw new Exception("The collection is null!");
            }

            if (typeof(T) == typeof(int))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void GetIntMedian(IEnumerable<T> source)
        {
            if (source == null)
            {
                throw new Exception("The collection is null!");
            }

            List<T> list = source.OrderBy(x => x).ToList();
            int n = list.Count;

            if (CheckType(source))
            {
                if (n % 2 != 0)
                {
                    int index = n / 2;
                    Console.WriteLine($"Median is: {Convert.ToInt32(list[index])}");
                }
                else
                {
                    int index1 = (n / 2) - 1;
                    int index2 = n / 2;
                    double number = (Convert.ToInt32(list[index1]) + Convert.ToInt32(list[index2])) / 2.0;
                    Console.WriteLine($"Median is: {number}");
                }
            }
        }

        public int CompareStrings(IEnumerable<T> source)
        {
            if (source == null)
            {
                throw new Exception("The collection is null!");
            }

            var list = source.ToList();
            int n = list.Count;

            int index1 = (n / 2) - 1;
            int index2 = n / 2;

            if (list[index1].CompareTo(list[index2]) > 0)
            {
                return index1;
            }
            else if (list[index1].CompareTo(list[index2]) < 0)
            {
                return index2;
            }
            else
            {
                return -1;
            }
        }

        public void GetStringMedian(IEnumerable<T> source)
        {
            var list = source.ToList();
            int n = list.Count;

            int indexofgreaterstring = CompareStrings(source);

            if (CheckType(source) is false)
            {
                if (n % 2 == 0) 
                {
                    int index = list.Count / 2;
                    Console.WriteLine($"Median is: {list[index]}");
                }
                else if(n % 2 != 0)
                {
                    Console.WriteLine($"Median is: {list[indexofgreaterstring]}");
                }
            }
        }
    }
}
