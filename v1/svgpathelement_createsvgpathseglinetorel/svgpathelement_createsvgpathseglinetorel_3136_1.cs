using Aspose.Svg;               // core SVG classes
using Aspose.Svg.Paths;         // SVGPathSeg* classes

// 1. Create a new SVG document (empty)
var doc = new SVGDocument();

// 2. Create a <path> element that will hold the segments
var path = new SVGPathElement(doc);

// 3. Build a relative line‑to segment: move 80 units right, 30 units down
SVGPathSegLinetoRel relLine = path.CreateSVGPathSegLinetoRel(80f, 30f);

// 4. Optionally set the coordinates again (demonstrates the mutable properties)
relLine.X = 80f;   // relative X offset
relLine.Y = 30f;   // relative Y offset

// 5. Create a segment list that contains the new segment
var segList = new SVGPathSegList(new SVGPathSeg[] { relLine });

// 6. Assign the list to the path's “d” attribute
path.PathSegList = segList;   // PathSegList property is part of SVGPathElement

// 7. Add the path to the document root so it will be saved/rendered
doc.RootElement.AppendChild(path);

// 8. Save the SVG (optional – shows that the segment is persisted)
doc.Save("relativeLine.svg");
