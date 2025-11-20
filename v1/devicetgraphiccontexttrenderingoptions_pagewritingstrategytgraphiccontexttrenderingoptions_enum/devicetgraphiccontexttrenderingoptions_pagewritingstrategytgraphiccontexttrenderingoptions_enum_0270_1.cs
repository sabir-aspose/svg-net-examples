using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;

// ------------------------------------------------------------------
// 1. Load an SVG document (any SVG you want to render)
// ------------------------------------------------------------------
var svg = new SvgDocument("input.svg");

// ------------------------------------------------------------------
// 2. Create a concrete rendering device.
//    Aspose.SVG provides several devices (PdfDevice, PngDevice, …).
//    Replace `PdfDevice` with the device you need.
// ------------------------------------------------------------------
using var output = new MemoryStream();               // stream used when SingleStream is chosen
var device = new PdfDevice(svg)                      // PdfDevice : Device<SvgGraphicContext, SvgRenderingOptions>
{
    OutputStream = output                            // assign the stream (only used for SingleStream)
};

// ------------------------------------------------------------------
// 3. Choose the page‑writing strategy
// ------------------------------------------------------------------
device.Configuration.PageWritingStrategy =
    Device<SvgGraphicContext, SvgRenderingOptions>
        .PageWritingStrategy<SvgGraphicContext, SvgRenderingOptions>
        .MultipleStreams;   // or .SingleStream

// ------------------------------------------------------------------
// 4. Render the SVG
// ------------------------------------------------------------------
device.Render();   // creates the pages according to the selected strategy

// ------------------------------------------------------------------
// 5. (Optional) Save the result when SingleStream was used
// ------------------------------------------------------------------
if (device.Configuration.PageWritingStrategy ==
    Device<SvgGraphicContext, SvgRenderingOptions>
        .PageWritingStrategy<SvgGraphicContext, SvgRenderingOptions>
        .SingleStream)
{
    File.WriteAllBytes("output.pdf", output.ToArray());
    Console.WriteLine("PDF written to output.pdf");
}
else
{
    Console.WriteLine("Pages were written to separate streams (handled by the device).");
}
