using System;
using Aspose.Svg.Net;          // Namespace that contains HttpMethod

class Program
{
    static void Main()
    {
        // 1️⃣ Convert a string to HttpMethod using the explicit operator
        string methodName = "POST";
        HttpMethod method = (HttpMethod)methodName;   // op_Explicit in action

        // 2️⃣ Compare with the built‑in static property
        bool isPost = method == HttpMethod.Post;

        // 3️⃣ Show the result
        Console.WriteLine($"String \"{methodName}\" → HttpMethod: {method}");
        Console.WriteLine($"Is it HttpMethod.Post? {isPost}");
    }
}
