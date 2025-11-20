using System;
using Aspose.Svg.Dom;          // <-- DOM namespace

class Program
{
    static void Main()
    {
        // 1. Create a generic DOM object (the base class for all nodes)
        DOMObject domObj = new DOMObject();

        // 2. Ask the object for its platform‑specific type name
        //    (the method is documented as DOMObject.GetPlatformType)
        string platformType = domObj.GetPlatformType();

        // 3. Output the information
        Console.WriteLine($"DOMObject platform type: {platformType}");
    }
}
