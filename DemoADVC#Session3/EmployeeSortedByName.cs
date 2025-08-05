using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoADVC_Session3
{
    internal class EmployeeSortedByName : IComparer<Employee>
    {
        public int Compare(Employee? x, Employee? y)
        {
            return x?.Name.CompareTo(y?.Name) ?? -1;
        }
    }
}
