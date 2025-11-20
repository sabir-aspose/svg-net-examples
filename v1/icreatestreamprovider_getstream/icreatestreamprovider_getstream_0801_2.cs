using System;
using System.IO;
using Aspose.Svg.IO;          // ICreateStreamProvider and FileCreateStreamProvider
using Aspose.Svg.Converters; // ImageSaveOptions (used by the converter)

class Program
{
    static void Main()
    {
        // 1️⃣  Create a provider that will write files into C:\Temp
        var provider = new FileCreateStreamProvider(@"C:\Temp", "MySvgResult");

        // 2️⃣  Ask the provider for a stream named "MySvgResult" with a .png extension
        Stream outStream = provider.GetStream("MySvgResult", "png");

        // 3️⃣  Write something to the stream – here we just write a PNG signature
        //    (real rendering would be performed by Aspose.SVG, e.g. Converter.ConvertSVG)
        byte[] pngSignature = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        outStream.Write(pngSignature, 0, pngSignature.Length);
        outStream.Flush();

        // 4️⃣  Release the stream so the provider can close the underlying FileStream
        provider.ReleaseStream(outStream);

        Console.WriteLine("File created at C:\\Temp\\MySvgResult.png");
    }
}
