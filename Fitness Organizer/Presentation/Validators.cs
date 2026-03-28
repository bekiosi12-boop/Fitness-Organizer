using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Presentation
{
    /// <summary>
    /// Provides static methods for validating common data types such as strings and integers.
    /// </summary>
    public static class Validators
    {
        public static bool IsStringNoValid(string str) => string.IsNullOrWhiteSpace(str);
        public static bool IsIntNoValid(int number) => number <= 0;
    }
}
