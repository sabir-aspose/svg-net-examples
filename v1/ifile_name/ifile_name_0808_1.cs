using System;
using Aspose.Svg;          // Core Aspose.SVG namespace
using Aspose.Svg.IO;       // Contains IFile and IFileList

class Program
{
    static void Main()
    {
        // Suppose we have a list of files that Aspose.SVG gave us
        // (in a real scenario the list can come from a web upload, a zip archive, etc.)
        IFileList fileList = GetSomeFileList();   // placeholder – returns IFileList

        foreach (IFile file in fileList)
        {
            // The Name property gives us just the file name, e.g. "logo.svg"
            string fileName = file.Name;

            Console.WriteLine($"Processing file: {fileName}");

            // You could now load the SVG document using the file’s stream, etc.
            // var document = new SvgDocument(file.OpenRead());
        }
    }

    // -----------------------------------------------------------------
    // Dummy helper that pretends to return an IFileList.
    // In a real application you would obtain the list from your own source
    // (e.g., Aspose.Svg.IO.FileList.FromDirectory, a multipart upload, etc.).
    // -----------------------------------------------------------------
    private static IFileList GetSomeFileList()
    {
        // The concrete implementation is not shown in the documentation,
        // but any class that implements IFileList can be returned here.
        // For the purpose of this example we just throw – replace with real code.
        throw new NotImplementedException("Replace with actual IFileList creation.");
    }
}
