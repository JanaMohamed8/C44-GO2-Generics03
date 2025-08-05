using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace DemoADVC_Session3
{
    internal class StringEqualityComprarer : IEqualityComparer<string>
    {


        public new bool Equals(object? x, object? y)
        {
           string? X = x as string;
            string? Y = y as string;
            return X?.ToLower().Equals(Y?.ToLower()) ?? false;
        }

        public bool Equals(string? X, string? Y)
        {
            return X?.ToLower().Equals(Y?.ToLower()) ?? false;
        }

        public int GetHashCode(object obj)
        {
           string? Value = obj as string;
            return Value?.ToLower().GetHashCode() ?? throw new ArgumentException("Object Is null can not compare");
        }

        public int GetHashCode([DisallowNull] string Value)
        {
            return Value.ToLower().GetHashCode();
        }
    }
}
