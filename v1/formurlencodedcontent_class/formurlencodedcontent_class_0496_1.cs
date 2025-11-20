using System;
using System.Collections.Generic;
using Aspose.Svg.Net;          // <-- namespace that contains FormUrlEncodedContent

class Program
{
    static void Main()
    {
        // 1️⃣ Build the name‑value collection that you want to encode.
        var values = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("username", "alice"),
            new KeyValuePair<string, string>("password", "p@ssw0rd"),
            new KeyValuePair<string, string>("grant_type", "password")
        };

        // 2️⃣ Create the FormUrlEncodedContent instance.
        var formContent = new FormUrlEncodedContent(values);

        // 3️⃣ Retrieve the encoded string (e.g., to send in an HTTP request body).
        string encoded = formContent.ReadAsString();

        // 4️⃣ Show the result.
        Console.WriteLine("Encoded payload:");
        Console.WriteLine(encoded);
        // Example output:
        // username=alice&password=p%40ssw0rd&grant_type=password
    }
}
