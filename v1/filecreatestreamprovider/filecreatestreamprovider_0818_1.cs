using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.IO;   // FileCreateStreamProvider lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create the provider – files will be written to "C:\Temp\MyImage.png"
        using (var streamProvider = new FileCreateStreamProvider(
                                         directory: @"C:\Temp",
                                         name:      "MyImage"))
        {
            // 2️⃣ Ask the provider for a writable stream.
            //    The second argument is the extension that will be appended to the file name.
            using (Stream outStream = streamProvider.GetStream(
                                            name:      "MyImage",
                                            extension: ".png"))
            {
                // 3️⃣ Write something – in a real scenario the stream would be passed
                //    to an Aspose.SVG rendering device (e.g., SvgDocument.RenderToBitmap).
                //    Here we just write a simple text to prove the stream works.
                using (var writer = new StreamWriter(outStream))
                {
                    writer.WriteLine("This file was created by FileCreateStreamProvider.");
                }

                // 4️⃣ Release the stream when done (optional – the using‑block already closes it)
                streamProvider.ReleaseStream(outStream);
            }

            // 5️⃣ The provider is disposed automatically by the outer using‑block,
            //    which also releases any remaining resources.
        }

        Console.WriteLine("File created at C:\\Temp\\MyImage.png");
    }
}
