using System;
using Aspose.Svg.Dom;          // <-- DOMObject lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Create a plain DOMObject (normally you would work with a Document, Element, etc.)
        DOMObject obj = new DOMObject();

        // 2. Ask the object for its ECMAScript type.
        Type scriptType = obj.GetPlatformType();

        // 3. Show the result.
        Console.WriteLine($"DOMObject maps to ECMAScript type: {scriptType.FullName}");
    }
}
