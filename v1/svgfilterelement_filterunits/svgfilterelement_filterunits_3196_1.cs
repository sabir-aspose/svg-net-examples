using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Load (or create) an SVG document
var doc = new SVGDocument();
var root = doc.RootElement;

// 2. Create a simple rectangle to which the filter will be applied
var rect = (SVGRectElement)doc.CreateElement("rect");
rect.SetAttribute("x", "20");
rect.SetAttribute("y", "20");
rect.SetAttribute("width", "160");
rect.SetAttribute("height", "120");
rect.SetAttribute("fill", "orange");
root.AppendChild(rect);

// 3. Build a <filter> element
var filterBuilder = new SVGFilterElementBuilder()
    // Set the coordinate system for x, y, width, height
    .FilterUnits(CoordinateUnits.ObjectBoundingBox)   // same as filterUnits="objectBoundingBox"
    // (optional) set primitive units – here we keep the default
    .PrimitiveUnits(CoordinateUnits.UserSpaceOnUse)
    .Width(200).Height(200);   // filter region size

SVGFilterElement filter = filterBuilder.Build(doc);
filter.SetAttribute("id", "myFilter");

// 4. Add a primitive – a simple Gaussian blur
var blur = (SVGFEGaussianBlurElement)doc.CreateElement("feGaussianBlur");
blur.SetAttribute("in", "SourceGraphic");
blur.SetAttribute("stdDeviation", "5");
filter.AppendChild(blur);

// 5. Append the filter to <defs>
var defs = (SVGDefsElement)doc.CreateElement("defs");
defs.AppendChild(filter);
root.AppendChild(defs);

// 6. Apply the filter to the rectangle
rect.SetAttribute("filter", "url(#myFilter)");

// 7. Read back the FilterUnits value (demonstrates the property)
SVGAnimatedEnumeration units = filter.FilterUnits;
Console.WriteLine($"filterUnits = {units.BaseVal}");   // prints UserSpaceOnUse / ObjectBoundingBox

// 8. Save the SVG
doc.Save("filterUnits_example.svg");
