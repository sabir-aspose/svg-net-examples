using System;
using Aspose.Svg.IO;          // Namespace that contains the Blob implementation
using Aspose.Svg;             // General Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // --------------------------------------------------------------
        // 1. Obtain a concrete IBlob instance.
        //    Here we create a Blob from a file on disk.
        //    (Blob implements IBlob – the exact constructor may vary.)
        // --------------------------------------------------------------
        string filePath = "sample.png";          // any binary file
        IBlob blob = new Blob(filePath);         // Blob implements IBlob

        // --------------------------------------------------------------
        // 2. Read the size of the byte sequence.
        // --------------------------------------------------------------
        ulong sizeInBytes = blob.Size;           // <-- IBlob.Size

        // --------------------------------------------------------------
        // 3. Use the size (e.g., display it).
        // --------------------------------------------------------------
        Console.WriteLine($"The blob contains {sizeInBytes} bytes.");
    }
}
