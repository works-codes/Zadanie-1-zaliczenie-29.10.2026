using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadania
{
    public class PasswordValidator
    {
        public bool ValidateMyApp(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return false;
            bool hasDigit = password.Any(char.IsDigit);
            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            return hasDigit && hasUpper && hasLower;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
