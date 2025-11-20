using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Paths;               // Path‑segment classes

// 1. Load (or create) an SVG document
var doc = new SVGDocument();                     // empty document
var root = doc.RootElement;                      // <svg> element

// 2. Create a <path> element that will hold the segments
var path = new SVGPathElement(doc);
root.AppendChild(path);

// 3. Create a relative horizontal‑lineto segment (h 30)
SVGPathSegLinetoHorizontalRel hSeg = 
    path.CreateSVGPathSegLinetoHorizontalRel(30f);   // 30 px to the right

// 4. (optional) change the relative X value after creation
hSeg.X = 50f;   // now the command is “h 50”

// 5. Add the segment to the path’s segment list
path.PathSegList.AppendItem(hSeg);   // PathSegList is the collection of segments

// 6. Save the SVG so you can see the result
doc.Save("HorizontalRelExample.svg");

// 7. Clean‑up
hSeg.Dispose();
doc.Dispose();
