using System;
using System.IO;
using Aspose.Svg.Net;          // Namespace that contains Content and its derived classes

class Program
{
    static void Main()
    {
        // 1. Create some SVG markup as a string
        string svgMarkup = "<svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" fill=\"red\"/></svg>";

        // 2. Wrap the string in a Content object (StringContent derives from Content)
        Content content = new StringContent(svgMarkup);

        // 3. Serialize the content to a Stream
        using (Stream svgStream = content.ReadAsStream())
        {
            // 4. Optionally read the stream back to a string and display it
            using (var reader = new StreamReader(svgStream))
            {
                string result = reader.ReadToEnd();
                Console.WriteLine("Serialized SVG content:");
                Console.WriteLine(result);
            }

            // 5. Or save the stream directly to a file
            // svgStream.Position = 0;               // rewind if you need to read again
            // using (var file = File.Create("output.svg"))
            //     svgStream.CopyTo(file);
        }
    }
}
