using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Create an empty SVG document
SvgDocument doc = new SvgDocument();

// 2. Add a simple circular path that will be used as the text carrier
doc.RootElement.AppendChild(
    new SvgPathElementBuilder()
        .PathData("M 150,150 m -100,0 a 100,100 0 1,0 200,0 a 100,100 0 1,0 -200,0")
        .Stroke("black")
        .Fill("none")
        .Build());

// 3. Add a <textPath> element whose spacing is set to “exact”
doc.RootElement.AppendChild(
    new SvgTextPathElementBuilder()
        .Href("#path0")                     // reference the path (id will be auto‑generated)
        .Spacing(SvgTextPathElement.TEXTPATH_SPACINGTYPE_EXACT) // <-- use the constant
        .TextLength(300, LengthType.Px)     // force the text to be 300 px long
        .StartOffset(0)                     // optional – start at the beginning of the path
        .Text("Exact‑spacing text")
        .Build());

// 4. Save the SVG
doc.Save("ExactSpacing.svg");
