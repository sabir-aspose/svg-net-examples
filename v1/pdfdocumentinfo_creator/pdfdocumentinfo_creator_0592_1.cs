using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Converters;

class Program
{
    // Simple ICreateStreamProvider that writes to a file.
    class FileStreamProvider : ICreateStreamProvider
    {
        private readonly string _outputPath;
        public FileStreamProvider(string outputPath) => _outputPath = outputPath;
        public Stream CreateStream(string _) => new FileStream(_outputPath, FileMode.Create, FileAccess.Write);
    }

    static void Main()
    {
        // 1. SVG source (could be read from a file or built as a string)
        string svgContent = "<svg width='200' height='100'><text x='10' y='50'>Hello PDF</text></svg>";
        string baseUri = "";                       // not needed for this simple example

        // 2. Prepare PDF save options and set the Creator metadata
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.DocumentInfo.Creator = "MyConversionTool 1.0";

        // 3. Convert SVG → PDF, writing the result to "output.pdf"
        var provider = new FileStreamProvider("output.pdf");
        Converter.ConvertSVG(svgContent, baseUri, pdfOptions, provider);

        Console.WriteLine("PDF created with Creator = " + pdfOptions.DocumentInfo.Creator);
    }
}
