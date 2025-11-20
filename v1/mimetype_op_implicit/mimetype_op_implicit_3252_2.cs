using System;
using Aspose.Svg;               // <-- required namespace

class Program
{
    static void Main()
    {
        // 1️⃣ Implicit conversion from string to MimeType
        MimeType mimeFromString = "image/svg+xml";

        // 2️⃣ You can also obtain a MimeType from a file extension
        MimeType mimeFromExtension = MimeType.FromFileExtension("example.svg");

        // 3️⃣ Use the MimeType – e.g. print its textual representation
        Console.WriteLine($"From string : {mimeFromString}");
        Console.WriteLine($"From extension : {mimeFromExtension}");

        // 4️⃣ Equality / inequality work thanks to the overloaded operators
        bool areEqual = mimeFromString == mimeFromExtension;
        Console.WriteLine($"Are the two MIME types equal? {areEqual}");
    }
}
