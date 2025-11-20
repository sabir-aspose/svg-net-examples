using System;
using Aspose.Svg;          // Core Aspose.SVG namespace
using Aspose.Svg.IO;       // Contains IFile and IFileList

class Program
{
    static void Main()
    {
        // Assume we have an IFileList instance – e.g. returned by a
        // method that reads a directory or a multipart upload.
        IFileList fileList = GetFileListFromSomewhere();

        // Iterate over every file in the list
        foreach (IFile file in fileList)
        {
            // 1. File name
            Console.WriteLine($"File name: {file.Name}");

            // 2. Last‑modified timestamp (ms since Unix epoch)
            long msSinceEpoch = file.LastModified;
            DateTime utc = DateTimeOffset.FromUnixTimeMilliseconds(msSinceEpoch).UtcDateTime;
            Console.WriteLine($"Last modified (UTC): {utc:u}");

            // 3. Read the raw bytes – Blob functionality (available because IFile : IBlob)
            byte[] data = file.GetBytes();   // GetBytes() is defined on IBlob
            Console.WriteLine($"Size: {data.Length} bytes");
            Console.WriteLine(new string('-', 40));
        }
    }

    // Placeholder – in a real program this would be supplied by Aspose.SVG,
    // e.g. Document.LoadFiles(...), Network.GetFiles(...), etc.
    static IFileList GetFileListFromSomewhere()
    {
        throw new NotImplementedException("Replace with actual IFileList source.");
    }
}
