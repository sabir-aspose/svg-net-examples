using System;
using Aspose.Svg.IO;          // IFileList and IFile live in this namespace

class Program
{
    static void Main()
    {
        // In a real scenario the IFileList comes from an Aspose.SVG API,
        // e.g. a document’s resource collection. Here we just call a placeholder.
        IFileList files = GetFileList();   // <-- obtain the list from your code

        Console.WriteLine($"Total files: {files.Length}");

        // Access by index
        for (int i = 0; i < files.Length; i++)
        {
            IFile file = files[i];
            Console.WriteLine($"[{i}] Name = {file.Name}, LastModified = {file.LastModified}");
        }

        // Or enumerate with foreach (IEnumerable<IFile> support)
        foreach (IFile file in files)
        {
            // Example: you could read the file’s bytes, save it, etc.
            Console.WriteLine($"File: {file.Name}");
        }
    }

    // -----------------------------------------------------------------
    // Placeholder – replace with the actual way you obtain an IFileList,
    // such as `svgDocument.Resources.Files` or a loader method.
    static IFileList GetFileList()
    {
        throw new NotImplementedException("Replace with real IFileList source.");
    }
}
