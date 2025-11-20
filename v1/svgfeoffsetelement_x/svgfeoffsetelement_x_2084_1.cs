using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

// Load an existing SVG document (or create a new one)
SvgDocument doc = new SvgDocument();
doc.Load("input.svg");

// Create a <filter> element if it does not already exist
SvgFilterElement filter = (SvgFilterElement)doc.CreateElement("filter");
filter.SetAttribute("id", "myFilter");
doc.RootElement.AppendChild(filter);

// Create the <feOffset> element
SvgFEOffsetElement offset = (SvgFEOffsetElement)doc.CreateElement("feOffset");

// **When the X property is available** you would set the horizontal offset like this:
// offset.X = new SVGLength { Value = 10, UnitType = SVGLengthType.SVG_LENGTHTYPE_NUMBER };

// For illustration, using the generic SetAttribute method (always present):
offset.SetAttribute("dx", "10");   // horizontal offset
offset.SetAttribute("dy", "5");    // vertical offset (optional)

// Append the primitive to the filter
filter.AppendChild(offset);

// Save the modified SVG
doc.Save("output.svg");
