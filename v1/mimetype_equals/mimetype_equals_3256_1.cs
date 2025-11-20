using System;
using Aspose.Svg;          // <-- Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // Create two MimeType objects – one via constructor, one via implicit conversion
        MimeType mt1 = new MimeType("image/svg+xml");
        MimeType mt2 = "image/svg+xml";   // implicit operator string → MimeType

        // Use the strongly‑typed Equals(MimeType) overload
        bool areEqual = mt1.Equals(mt2);

        // The same check can be done with the object overload
        bool areEqualObj = mt1.Equals((object)mt2);

        Console.WriteLine($"mt1: {mt1}");
        Console.WriteLine($"mt2: {mt2}");
        Console.WriteLine($"Equals(MimeType): {areEqual}");
        Console.WriteLine($"Equals(object)   : {areEqualObj}");
    }
}
