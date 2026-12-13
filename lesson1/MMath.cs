using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson1
{
    public class MMath:Math
    {
        public void test()
        {
            factorial(5);
            Min(new int[] { 5, 6, 7, 8 });
            Max(new int[] {5, 6, 7, 8});
            Sum(new int[] { 5, 6, 7, 8 });
        }
    }
}
