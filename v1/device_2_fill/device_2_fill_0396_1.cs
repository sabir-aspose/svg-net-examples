using System.Drawing;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;          // for FillRule

// 1. Create a concrete rendering device (e.g., an SVG bitmap device).
//    The exact device type depends on the output you need – here we use
//    a generic placeholder; replace with SvgDevice, PdfDevice, etc.
IDevice device = /* new SvgDevice(... ) */;

// 2. Begin a new drawing page (optional, depending on the device).
device.BeginPage();

// 3. Build a path – a simple triangle in this case.
device.MoveTo(new PointF(50, 10));
device.LineTo(new PointF(10, 90));
device.LineTo(new PointF(90, 90));
device.ClosePath();               // closes the current sub‑path

// 4. Fill the path.  Use EvenOdd or Nonzero as required.
device.Fill(FillRule.EvenOdd);

// 5. Finish the page and release resources.
device.EndPage();
device.Dispose();   // if the device implements IDisposable
