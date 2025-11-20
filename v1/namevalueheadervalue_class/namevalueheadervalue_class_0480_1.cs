using System;
using Aspose.Svg.Net.Headers;   // Namespace that contains NameValueHeaderValue

class Program
{
    static void Main()
    {
        // Create a header that describes the character set
        var charsetHeader = new NameValueHeaderValue
        {
            // The Name property is read‑only and is set by the constructor of the derived class.
            // For a plain NameValueHeaderValue you can only set the Value.
            Value = "utf-8"
        };

        // The Name property for a generic NameValueHeaderValue is empty,
        // so we display only the value part.
        Console.WriteLine("Header value: " + charsetHeader.Value);

        // If you need the string representation (Name=Value) you can call ToString()
        // (useful when the object is a derived type like ContentTypeHeaderValue).
        Console.WriteLine("String form: " + charsetHeader.ToString());
    }
}
