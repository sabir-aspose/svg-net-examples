using System;
using Aspose.Svg;          // Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // 1️⃣ Create a URL instance – the URL does not contain a user name yet.
        Url url = new Url("https://example.com/path/file.svg");

        // 2️⃣ Set the user name part.
        url.Username = "john.doe";

        // 3️⃣ The Url object automatically updates the full string (Href).
        Console.WriteLine("Full URL : " + url.Href);
        // Output: https://john.doe@example.com/path/file.svg

        // 4️⃣ Read the user name back.
        string user = url.Username;
        Console.WriteLine("User name: " + user);
        // Output: john.doe

        // 5️⃣ You can also change other parts – e.g., the hostname.
        url.Hostname = "myserver.org";
        Console.WriteLine("Modified URL: " + url.Href);
        // Output: https://john.doe@myserver.org/path/file.svg
    }
}
