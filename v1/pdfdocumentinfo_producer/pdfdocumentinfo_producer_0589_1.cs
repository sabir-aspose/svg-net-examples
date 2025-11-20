using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // 1. SVG source (could be read from a file – here we use a simple string)
        string svgContent = @"<svg width='200' height='100' xmlns='http://www.w3.org/2000/svg'>
                                 <rect width='200' height='100' fill='lightblue'/>
                                 <text x='100' y='55' font-size='20' text-anchor='middle' fill='darkblue'>
                                   Hello PDF
                                 </text>
                               </svg>";

        // 2. Prepare PDF‑specific rendering options
        var pdfOptions = new PdfRenderingOptions();

        // 3. Set the Producer metadata – this is the API element we are demonstrating
        pdfOptions.DocumentInfo.Producer = "MyApp SVG‑to‑PDF Converter 1.0";

        // (optional) you can also set other metadata, e.g. Title, Author, etc.
        pdfOptions.DocumentInfo.Title = "Sample SVG converted to PDF";

        // 4. Convert the SVG string to a PDF file
        //    The ICreateStreamProvider overload is not needed for a simple file output,
        //    so we use the overload that writes directly to a path.
        Converter.ConvertSVG(
            content: svgContent,
            baseUri: "",               // no external resources, empty base URI
            options: pdfOptions,
            provider: new FileCreateStreamProvider("output.pdf")
        );

        Console.WriteLine("PDF created – check the 'Producer' field in its properties.");
    }
}

// Simple ICreateStreamProvider implementation that creates a FileStream.
class FileCreateStreamProvider : ICreateStreamProvider
{
    private readonly string _path;
    public FileCreateStreamProvider(string path) => _path = path;
    public System.IO.Stream CreateStream() => new System.IO.FileStream(_path,
        System.IO.FileMode.Create, System.IO.FileAccess.Write);
}
