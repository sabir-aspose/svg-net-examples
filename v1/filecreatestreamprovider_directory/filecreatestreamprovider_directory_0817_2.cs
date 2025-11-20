using System;
using System.IO;
using Aspose.Svg;               // core namespace
using Aspose.Svg.IO;           // FileCreateStreamProvider lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create the provider and point it to a folder called "output"
        var provider = new FileCreateStreamProvider();
        provider.Directory = Path.Combine(Directory.GetCurrentDirectory(), "output");
        provider.Name      = "sample";               // base file name (without extension)

        // Ensure the folder exists
        Directory.CreateDirectory(provider.Directory);

        // 2️⃣ Ask the provider for a writable stream – we want a PNG file
        using (Stream outStream = provider.GetStream(provider.Name, ".png"))
        {
            // Here you would normally render an SVG to the stream.
            // For the demo we just write a few bytes so a file is created.
            byte[] dummyData = new byte[] { 0x89, 0x50, 0x4E, 0x47 }; // PNG signature
            outStream.Write(dummyData, 0, dummyData.Length);
        }

        // 3️⃣ Release any resources held by the provider
        provider.Dispose();

        Console.WriteLine($"File created at: {Path.Combine(provider.Directory, provider.Name + ".png")}");
    }
}
