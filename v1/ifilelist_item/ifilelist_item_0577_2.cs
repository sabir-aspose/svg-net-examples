using System;
using Aspose.Svg;          // Core Aspose.SVG namespace
using Aspose.Svg.IO;       // IFile and IFileList live here

class Program
{
    static void Main()
    {
        // Assume we already have an IFileList instance.
        // In a real scenario it can be obtained from a document’s resources,
        // e.g. SvgDocument.Resources.Files (not shown here).
        IFileList fileList = GetFileListFromSomewhere();

        // 1. Print the number of files in the list
        Console.WriteLine($"Number of files: {fileList.Length}");

        // 2. Access a file by index using the Item indexer
        if (fileList.Length > 0)
        {
            IFile firstFile = fileList[0];          // <-- Item indexer
            Console.WriteLine($"First file name: {firstFile.Name}");
            Console.WriteLine($"Last modified : {firstFile.LastModified}");
        }

        // 3. Iterate over all files (the collection also implements IEnumerable<IFile>)
        foreach (IFile file in fileList)
        {
            Console.WriteLine($"File: {file.Name}");
        }
    }

    // Placeholder – replace with actual code that returns an IFileList.
    private static IFileList GetFileListFromSomewhere()
    {
        throw new NotImplementedException("Obtain an IFileList from your SVG document or other source.");
    }
}
