using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.IO;          // ICreateStreamProvider, FileCreateStreamProvider

// 1. Derive a concrete device – the generic arguments are omitted for brevity
//    (the real types depend on the rendering target, e.g. GdiGraphicsContext).
public class MyDevice : Device<object, object>   // placeholder generic args
{
    // expose a public method so we can set the provider from outside
    public void SetStreamProvider(ICreateStreamProvider provider) => base.StreamProvider = provider;

    // a simple method that demonstrates obtaining a stream from the provider
    public void WriteSampleFile()
    {
        // 2. Ask the provider for a stream (name + extension are arbitrary)
        using (Stream outStream = StreamProvider.GetStream("sample", ".txt"))
        using (StreamWriter writer = new StreamWriter(outStream))
        {
            writer.WriteLine("Hello from Aspose.SVG Device StreamProvider!");
        }

        // 3. Release the stream (optional – the provider may handle it automatically)
        StreamProvider.ReleaseStream(outStream);
    }
}

class Program
{
    static void Main()
    {
        // Create the device
        var device = new MyDevice();

        // 4. Use the built‑in FileCreateStreamProvider to write files to a folder
        var fileProvider = new FileCreateStreamProvider
        {
            Directory = Path.Combine(Environment.CurrentDirectory, "Output"),
            Name = "MySvgRender"
        };
        device.SetStreamProvider(fileProvider);

        // 5. Render (here we just write a sample text file)
        device.WriteSampleFile();

        Console.WriteLine("File created in: " + fileProvider.Directory);
    }
}
