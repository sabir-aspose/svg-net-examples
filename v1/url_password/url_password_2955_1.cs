using System;
using Aspose.Svg;          // Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // Create a URL that already contains a user name.
        // Note: the password is omitted initially.
        var url = new Url("https://john@example.com/path/file.svg");

        // Set the password part of the URL.
        url.Password = "Secret123";

        // You can also read it back.
        Console.WriteLine("Password  : " + url.Password);
        Console.WriteLine("Full URL  : " + url.Href);
        // Output:
        // Password  : Secret123
        // Full URL  : https://john:Secret123@example.com/path/file.svg
    }
}
