using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoADVC_Session3
{
    internal class StringComparer : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return y?.CompareTo(x) ?? -1;
        }

     
    }
}
