using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// Create a new SVG document
var doc = new SVGDocument();

// ------------------------------------------------------------------
// Build a <marker> element
// ------------------------------------------------------------------
var marker = new SVGMarkerElementBuilder()
                 .MarkerId("arrow")                     // give it an id
                 .MarkerUnits(MarkerUnits.StrokeWidth) // ← set markerUnits
                 .MarkerWidth(10, LengthType.Px)        // viewport width
                 .MarkerHeight(10, LengthType.Px)       // viewport height
                 .RefX(0)                               // reference point
                 .RefY(5)
                 .OrientToAuto()                        // auto‑rotate
                 .Build(doc);                           // attach to the document

// Add a simple arrow shape inside the marker
var arrowPath = doc.CreateElementNS(SVGNamespace.SVG, "path");
arrowPath.SetAttribute("d", "M0,0 L10,5 L0,10 Z"); // triangle
arrowPath.SetAttribute("fill", "black");
marker.AppendChild(arrowPath);

// ------------------------------------------------------------------
// Use the marker on a line
// ------------------------------------------------------------------
var line = doc.CreateElementNS(SVGNamespace.SVG, "line");
line.SetAttribute("x1", "20");
line.SetAttribute("y1", "20");
line.SetAttribute("x2", "200");
line.SetAttribute("y2", "20");
line.SetAttribute("stroke", "black");
line.SetAttribute("stroke-width", "4");
line.SetAttribute("marker-end", "url(#arrow)");
doc.RootElement.AppendChild(line);

// ------------------------------------------------------------------
// Read back the MarkerUnits value (optional)
SVGAnimatedEnumeration units = marker.MarkerUnits;
Console.WriteLine($"MarkerUnits = {units.BaseVal}"); // 0 = StrokeWidth, 1 = UserSpaceOnUse

// Save the SVG (optional)
doc.Save("marker-example.svg");
