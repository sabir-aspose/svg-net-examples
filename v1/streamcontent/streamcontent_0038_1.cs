using System;
using System.IO;
using Aspose.Svg.Net;          // Content, StreamContent live here

class Program
{
    static void Main()
    {
        // 1. Prepare a stream that holds some text.
        var text = "Hello from Aspose.Svg StreamContent!";
        using var sourceStream = new MemoryStream();
        using var writer = new StreamWriter(sourceStream);
        writer.Write(text);
        writer.Flush();
        sourceStream.Position = 0;               // rewind for reading

        // 2. Wrap the stream in StreamContent.
        using var content = new StreamContent(sourceStream);

        // 3. Read the content back as a string.
        string result = content.ReadAsString();

        // 4. Show the result.
        Console.WriteLine(result);
    }
}
