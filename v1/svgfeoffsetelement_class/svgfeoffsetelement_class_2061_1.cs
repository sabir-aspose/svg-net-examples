using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

// Load an SVG document
var doc = new SVGDocument("input.svg");

// Create a <filter> element
var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
filter.Id = "myFilter";

// Create the <feOffset> element (requires the real API)
var offset = (SVGFEOffsetElement)doc.CreateElementNS(SVGNamespace.SVG, "feOffset");
offset.Dx = new SVGAnimatedLength(10); // horizontal offset
offset.Dy = new SVGAnimatedLength(20); // vertical offset

// Assemble the filter
filter.AppendChild(offset);
doc.RootElement.AppendChild(filter);

// Apply the filter to a shape
var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
rect.X = new SVGAnimatedLength(0);
rect.Y = new SVGAnimatedLength(0);
rect.Width = new SVGAnimatedLength(100);
rect.Height = new SVGAnimatedLength(100);
rect.SetAttribute("filter", "url(#myFilter)");
doc.RootElement.AppendChild(rect);

// Save the modified SVG
doc.Save("output.svg");
