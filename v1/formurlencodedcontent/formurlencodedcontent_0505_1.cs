using System;
using System.Collections.Generic;
using Aspose.Svg.Net;          // contains FormUrlEncodedContent

class Program
{
    static void Main()
    {
        // 1. Prepare name‑value pairs
        var values = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("username", "alice"),
            new KeyValuePair<string, string>("password", "p@ssw0rd"),
            new KeyValuePair<string, string>("grant_type", "password")
        };

        // 2. Create the FormUrlEncodedContent instance
        var content = new FormUrlEncodedContent(values);

        // 3. Get the encoded payload as a string
        string payload = content.ReadAsString();

        // 4. Show the result
        Console.WriteLine("Encoded body:");
        Console.WriteLine(payload);
    }
}
