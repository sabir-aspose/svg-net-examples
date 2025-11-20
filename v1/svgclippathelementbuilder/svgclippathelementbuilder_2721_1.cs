using Aspose.Svg;
using Aspose.Svg.Builder;

class ClipPathDemo
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document.
        var doc = new SVGDocument();

        // 2️⃣ Define a simple rectangle that will be reused.
        //    (The rectangle is placed in <defs> and gets an id.)
        doc.Root.AddDefs(defs => 
            defs.AddRectangle(rect => rect
                .Id("clipRect")          // give it an id
                .X(10).Y(10)             // position
                .Width(80).Height(80)    // size
                .Fill("none")));        // no fill – only used for clipping

        // 3️⃣ Build a <clipPath> that references the rectangle via <use>.
        doc.Root.AddDefs(defs => 
            defs.AddClipPath(clip => clip
                .Id("myClip")                     // id of the clipPath
                .AddUse(use => use
                    .Href("#clipRect"))));        // <use href="#clipRect"/>

        // 4️⃣ Draw a circle and apply the clip‑path.
        doc.Root.AddCircle(circle => circle
            .Cx(50).Cy(50).R(40)                 // geometry
            .Fill("red")                         // colour
            .ClipPath("url(#myClip)"));          // apply the clipPath

        // 5️⃣ Save the SVG file.
        doc.Save("ClipPathExample.svg");
    }
}
