using Aspose.Svg;               // core SVG classes
using Aspose.Svg.Paths;         // path‑segment classes

// 1. Create a new <path> element (empty for this demo)
SVGPathElement path = new SVGPathElement();

// 2. Build a relative smooth‑quadratic‑curve segment:  t 30 15
SVGPathSegCurvetoQuadraticSmoothRel seg =
    path.CreateSVGPathSegCurvetoQuadraticSmoothRel(30f, 15f);

// 3. (optional) change the coordinates after creation
seg.X = 30f;   // relative X of the end point
seg.Y = 15f;   // relative Y of the end point

// 4. Put the segment into a segment list
SVGPathSegList segList = new SVGPathSegList(new SVGPathSeg[] { seg });

// 5. Assign the list to the path element (the PathSegList property exists on SVGPathElement)
path.PathSegList = segList;

// 6. (optional) add the path to a document and save – omitted here because only the
//    segment‑creation API is required for the question.
