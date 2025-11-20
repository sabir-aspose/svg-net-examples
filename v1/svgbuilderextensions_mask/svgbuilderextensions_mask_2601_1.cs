using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Define a <mask> element with id="myMask".
        //    (AddMask is another extension that creates the <mask> element.)
        doc.RootElement.AddMask(mask =>
        {
            // The mask itself can contain any shapes – here we just set its ID.
            // The ID is set via the generic attribute setter (not shown in docs,
            // but all builders support .Attribute(name, value)).
            mask.Attribute("id", "myMask")
                .MaskContentUnits(CoordinateUnits.ObjectBoundingBox);
        });

        // 3. Add a rectangle and apply the mask we just defined.
        doc.RootElement.AddRect()
            .X(20).Y(20).Width(200).Height(100)   // geometry (methods exist on the rect builder)
            .Fill("steelblue")                    // presentation attribute
            // ---- the important part -------------------------------------------------
            .Mask(m => m
                .MaskSourceId("myMask")           // refer to the <mask id="myMask">
                .Position(0, LengthType.Px)       // optional – position of the mask
                .CompositingOperator(CompositingOperator.Add) // optional – blend mode
            );

        // 4. Save the SVG (optional – just to see the result).
        doc.Save("masked.svg");
    }
}
