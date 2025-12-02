using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assement_04
{
    internal class CheckNumCondition<T>
    {
        public static bool Checkood(int a)
        {
            return a % 2 == 1;
        }
        public static bool Checkeven(int a)
        {
            return a % 2 == 0;
        }
    }
}
