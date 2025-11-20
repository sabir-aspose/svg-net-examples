using System;
using Aspose.Svg;
using Aspose.Svg.IO;   // contains IBlob, IFile, etc.

class Program
{
    static void Main()
    {
        // -------------------------------------------------
        // 1. Obtain a Blob – here we wrap an existing file.
        //    IFile implements IBlob, so we can treat it as a Blob.
        // -------------------------------------------------
        IFile fileBlob = new File(@"C:\Temp\sample.png");   // any file on disk

        Console.WriteLine($"Original size : {fileBlob.Size} bytes");
        Console.WriteLine($"Original type : {fileBlob.Type}");

        // -------------------------------------------------
        // 2. Take a slice: first 1024 bytes, label it as PNG.
        // -------------------------------------------------
        ulong start = 0;
        ulong end   = 1024;                     // up to but not including 1024
        string mime = "image/png";

        IBlob sliceBlob = fileBlob.Slice(start, end, mime);

        // -------------------------------------------------
        // 3. Inspect the slice.
        // -------------------------------------------------
        Console.WriteLine($"Slice size    : {sliceBlob.Size} bytes");
        Console.WriteLine($"Slice type    : {sliceBlob.Type}");
    }
}
