using System;
using Aspose.Svg.Dom;   // QualifiedName lives in this namespace

class Program
{
    static void Main()
    {
        // Create a qualified name – local name + namespace URI.
        // (The constructor signature is not shown in the extracted docs,
        //  but a typical overload accepts the two strings.)
        var qName = new QualifiedName("rect", "http://www.w3.org/2000/svg");

        // Obtain the hash code for this instance.
        int hash = qName.GetHashCode();

        // Display the qualified name (ToString is also overridden) and its hash.
        Console.WriteLine($"QualifiedName : {qName}");
        Console.WriteLine($"Hash code     : {hash}");
    }
}
