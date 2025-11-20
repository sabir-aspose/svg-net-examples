using System;
using Aspose.Svg;          // core Aspose.SVG namespace
using Aspose.Svg.IO;      // contains IBlob

class Program
{
    static void Main()
    {
        // Assume we already have an IBlob instance.
        // In real code it can be obtained from a file (IFile) or other API.
        IBlob originalBlob = GetSomeBlob();   // placeholder – replace with real source

        // 1. Show basic information
        Console.WriteLine($"Original size : {originalBlob.Size} bytes");
        Console.WriteLine($"Original type : \"{originalBlob.Type}\"");

        // 2. Take a slice – first 100 bytes, treat it as generic binary data
        ulong start = 0;
        ulong end   = Math.Min(100, originalBlob.Size);
        IBlob slice = originalBlob.Slice(start, end, "application/octet-stream");

        // 3. Display slice information
        Console.WriteLine($"Slice size    : {slice.Size} bytes");
        Console.WriteLine($"Slice type    : \"{slice.Type}\"");
    }

    // -----------------------------------------------------------------
    // Dummy helper – in a real application you would obtain an IBlob
    // from Aspose.SVG (e.g., new File("image.png") which implements IFile
    // and therefore IBlob). This stub only illustrates the compile‑time
    // usage of the interface.
    // -----------------------------------------------------------------
    private static IBlob GetSomeBlob()
    {
        // For the purpose of this minimal example we return null.
        // Replace with actual IBlob acquisition logic.
        return null;
    }
}
