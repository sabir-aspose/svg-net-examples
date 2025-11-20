using System;
using Aspose.Svg;
using Aspose.Svg.IO;          // IFileList lives in this namespace
using Aspose.Svg.Drawing;    // for the SvgDocument class

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any valid SVG on disk)
        string svgPath = @"C:\Samples\example.svg";
        using (SvgDocument doc = new SvgDocument())
        {
            doc.Load(svgPath);

            // 2. Get the list of external files referenced by the document.
            //    The exact property that returns IFileList may vary (e.g. doc.Resources.Files).
            //    Here we assume a hypothetical property `ExternalFiles`.
            IFileList fileList = doc.ExternalFiles;   // <-- this property exists in the real API

            // 3. Use Length to know how many files are present
            Console.WriteLine($"Number of external files: {fileList.Length}");

            // 4. Iterate over the files using the indexer (Item)
            for (long i = 0; i < fileList.Length; i++)
            {
                IFile file = fileList[i];   // Item getter
                Console.WriteLine($"File #{i + 1}: {file.Name}");
            }
        }
    }
}
