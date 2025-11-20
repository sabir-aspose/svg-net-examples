using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;          // PdfSaveOptions lives here
using Aspose.Svg.Rendering.Pdf;   // PdfRenderingOptions (base class)

class Program
{
    static void Main()
    {
        // 1️⃣ SVG source (could be read from a file, a string, etc.)
        string svgContent = @"<svg width='200' height='100'>
                                 <text x='10' y='50' font-size='24'>Hello, PDF!</text>
                              </svg>";

        // 2️⃣ Create PDF‑specific save options
        var pdfOptions = new PdfSaveOptions();

        // 3️⃣ Enable tagged‑PDF output
        pdfOptions.IsTaggedPdf = true;   // <-- creates the tag structure

        // 4️⃣ Provide a stream where the PDF will be written.
        //    Here we use a simple file‑based provider (implementation not shown).
        ICreateStreamProvider fileProvider = new FileStreamProvider("output.pdf");

        // 5️⃣ Perform the conversion
        Converter.ConvertSVG(
            content: svgContent,
            baseUri: "",               // no external resources in this example
            options: pdfOptions,
            provider: fileProvider);

        Console.WriteLine("PDF created with tagged structure.");
    }
}

/* -------------------------------------------------------------
   Simple ICreateStreamProvider implementation that writes to a file.
   Only the members required by the interface are shown.
   ------------------------------------------------------------- */
class FileStreamProvider : ICreateStreamProvider
{
    private readonly string _path;
    public FileStreamProvider(string path) => _path = path;

    public System.IO.Stream CreateStream()
    {
        // Overwrite any existing file
        return new System.IO.FileStream(_path,
                                        System.IO.FileMode.Create,
                                        System.IO.FileAccess.Write);
    }
}
