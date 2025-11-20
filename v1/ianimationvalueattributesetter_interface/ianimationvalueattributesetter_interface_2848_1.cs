using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load or create an SVG document
        var doc = new SvgDocument();

        // -------------------------------------------------
        // 1. Create an animation element builder (the concrete
        //    type implements IAnimationValueAttributeSetter)
        // -------------------------------------------------
        IAnimationElementBuilder animBuilder = doc.CreateAnimationElementBuilder();

        // -------------------------------------------------
        // 2. Get the value‑attribute setter interface
        // -------------------------------------------------
        IAnimationValueAttributeSetter valueSetter = animBuilder;

        // -------------------------------------------------
        // 3. Set the animation’s value attributes.
        //    (The actual members – e.g. From, To, Values – are
        //    defined on the concrete builder class; the
        //    interface only guarantees that they are present.)
        // -------------------------------------------------
        // valueSetter.From = "0";      // start value
        // valueSetter.To   = "100";    // end value
        // valueSetter.Values = "0;50;100"; // key‑frame list

        // -------------------------------------------------
        // 4. Finish building the animation and attach it to the
        //    document (the Build method is part of the builder).
        // -------------------------------------------------
        animBuilder.Build();   // adds the <animate> element to the SVG

        // Save the result (optional)
        doc.Save("output.svg");
    }
}
