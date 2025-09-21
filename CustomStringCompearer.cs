using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_2
{
    internal class CustomStringCompearer : IEqualityComparer<string>
    {
        public bool Equals(string? str1, string? str2)
        {

            if (str1 == null && str2 == null)
                return true;
            if (str1 == null || str2 == null || str1.Length != str2.Length)
                return false;
            str1 = new string(str1.OrderBy(c => c).ToArray());   
            str2 = new string(str2.OrderBy(c => c).ToArray());   
            return str1 == str2;
        }
        public int GetHashCode(string obj)
        {
            if (string.IsNullOrEmpty(obj))
                return -1;
            obj = new string(obj.OrderBy(c => c).ToArray());
            return obj.GetHashCode();
        }
    }
    
}

