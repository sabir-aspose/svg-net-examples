using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Rendering;

class LoggingDevice : Device<object, object>   // generic placeholders for graphic context & options
{
    public LoggingDevice() : base() { }

    // Called when rendering of a node is finished
    public override void EndElement(Element element)
    {
        // Custom logic – here we just write to the console
        Console.WriteLine($"EndElement called for node: <{element.TagName}>");

        // Let the base implementation perform its normal cleanup
        base.EndElement(element);
    }
}

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SvgDocument("sample.svg");   // path to your SVG file
        Element root = svgDoc.RootElement;           // the document’s root <svg> element

        // 2. Create the custom device
        var device = new LoggingDevice();

        // 3. Simulate the rendering flow (normally the renderer does this)
        // device.BeginElement(root);   // not required for this minimal demo
        device.EndElement(root);        // signals that the <svg> node is finished
    }
}
