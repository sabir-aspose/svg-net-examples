using System;
using Aspose.Svg.Builder;   // OneOf<T1,T2> lives in this namespace

namespace OneOfDemo
{
    class Program
    {
        // A method that may return either an int (a numeric id) or a string (an error message)
        static OneOf<int, string> GetResult(bool succeed)
        {
            if (succeed)
                return 42;                 // implicit conversion to OneOf<int,string>
            else
                return "Operation failed"; // implicit conversion to OneOf<int,string>
        }

        static void Main()
        {
            // 1️⃣ Success case
            var ok = GetResult(true);
            string okMessage = ok.Match(
                id   => $"Success – id = {id}",
                err  => $"Error – {err}"
            );
            Console.WriteLine(okMessage);   // Output: Success – id = 42

            // 2️⃣ Failure case
            var fail = GetResult(false);
            string failMessage = fail.Match(
                id   => $"Success – id = {id}",
                err  => $"Error – {err}"
            );
            Console.WriteLine(failMessage); // Output: Error – Operation failed
        }
    }
}
