using System;
using System.Drawing;               // for Color
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    // Simple ICreateStreamProvider that writes to a file
    class FileStreamProvider : ICreateStreamProvider
    {
        private readonly string _path;
        public FileStreamProvider(string path) => _path = path;
        public Stream CreateStream() => new FileStream(_path, FileMode.Create, FileAccess.Write);
    }

    static void Main()
    {
        // 1️⃣ Create and configure the save options
        var saveOptions = new ImageSaveOptions();          // default format = PNG
        saveOptions.Format = ImageFormat.Jpeg;            // change to JPEG
        saveOptions.BackgroundColor = Color.White;        // white background
        // saveOptions.Compression = TiffCompression.LZW; // (only for TIFF)

        // 2️⃣ Convert the SVG to an image file
        string svgFile   = "sample.svg";
        string outFile   = "sample.jpg";
        var provider = new FileStreamProvider(outFile);

        Converter.ConvertSVG(svgFile, saveOptions, provider);
        Console.WriteLine($"'{svgFile}' rendered to '{outFile}'.");
    }
}
