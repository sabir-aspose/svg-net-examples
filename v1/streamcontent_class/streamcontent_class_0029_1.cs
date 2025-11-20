using System;
using System.IO;
using Aspose.Svg.Net;          // StreamContent lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Open any file (for example an SVG file) as a stream
        using (FileStream fs = File.OpenRead("sample.svg"))
        {
            // 2. Wrap the stream with StreamContent
            using (StreamContent content = new StreamContent(fs))
            {
                // 3. Read the whole stream as a string
                string svgText = content.ReadAsString();

                // 4. Show the first few characters on the console
                Console.WriteLine("SVG content (first 100 chars):");
                Console.WriteLine(svgText.Substring(0,
                    Math.Min(100, svgText.Length)));
            }   // StreamContent.Dispose() releases the underlying stream
        }
    }
}
