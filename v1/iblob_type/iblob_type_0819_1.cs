using System;
using Aspose.Svg;
using Aspose.Svg.IO;

class Program
{
    static void Main()
    {
        // 1. Create a file‑based Blob (IFile) – the file must exist on disk.
        //    Aspose.Svg.IO provides a concrete implementation called File (not shown in the docs,
        //    but it implements IFile). Replace the path with an actual file.
        IFile fileBlob = new Aspose.Svg.IO.File(@"C:\Temp\example.svg");

        // 2. Access the MIME type via the IBlob.Type property.
        string mimeType = fileBlob.Type;   // <-- IBlob.Type

        // 3. Show the result.
        Console.WriteLine($"File name : {fileBlob.Name}");
        Console.WriteLine($"Size (bytes): {fileBlob.Size}");
        Console.WriteLine($"MIME type : {(string.IsNullOrEmpty(mimeType) ? "(unknown)" : mimeType)}");
    }
}
