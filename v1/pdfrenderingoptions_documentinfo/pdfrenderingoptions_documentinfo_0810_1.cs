using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load the SVG source (as a string in this case)
        string svg = File.ReadAllText("example.svg");

        // 2. Create PDF‑specific save options
        var pdfOptions = new PdfSaveOptions();          // inherits PdfRenderingOptions

        // 3. Fill the document‑info metadata
        PdfDocumentInfo info = pdfOptions.DocumentInfo; // <-- the DocumentInfo property
        // The PdfDocumentInfo class exposes typical PDF metadata fields.
        // (Exact property names are defined in the class – e.g. Title, Author, Subject.)
        info.Title  = "Demo PDF generated from SVG";
        info.Author = "Jane Doe";

        // 4. Convert the SVG to PDF using the options above
        //    (Converter is part of Aspose.Svg.Converters – it writes the result to a stream.)
        using (var outStream = File.Create("output.pdf"))
        {
            // ICreateStreamProvider implementation that returns the opened stream
            ICreateStreamProvider provider = new SimpleStreamProvider(outStream);
            Converter.ConvertSVG(svg, baseUri: "", pdfOptions, provider);
        }
    }
}

/* Simple ICreateStreamProvider implementation – only needed for the demo */
class SimpleStreamProvider : ICreateStreamProvider
{
    private readonly Stream _stream;
    public SimpleStreamProvider(Stream stream) => _stream = stream;
    public Stream GetCreateStream(string path) => _stream;
}
