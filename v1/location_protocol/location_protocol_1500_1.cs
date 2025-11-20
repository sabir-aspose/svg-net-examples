using System;
using Aspose.Svg.Window;   // Location lives in this namespace

class Program
{
    static void Main()
    {
        // 1️⃣ Create a window (head‑less) and point it to an initial URL.
        //    The constructor overloads are not shown in the docs, but any
        //    way of obtaining a Location instance works the same.
        var window = new Window();                     // creates a new window
        window.Location.Href = "https://example.com/svg/sample.svg";

        // 2️⃣ Read the current protocol (scheme) – should be "https".
        Console.WriteLine($"Original protocol: {window.Location.Protocol}");

        // 3️⃣ Change the protocol to "http". The window automatically navigates
        //    to the same URL with the new scheme.
        window.Location.Protocol = "http";

        // 4️⃣ Verify the change.
        Console.WriteLine($"New protocol after navigation: {window.Location.Protocol}");
    }
}
