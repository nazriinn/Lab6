using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    public static  class NullableHelper
    {
        public  static int Sum (int?a,int?b)
        {
            return (a ?? 0 + b ?? 0);

        }
    }
}
