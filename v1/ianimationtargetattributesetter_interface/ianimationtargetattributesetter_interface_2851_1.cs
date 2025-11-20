using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty for the example)
        var document = new SvgDocument();

        // 2. Obtain an animation element builder – the concrete builder
        //    implements IAnimationTargetAttributeSetter (and other setter interfaces).
        IAnimationElementBuilder animBuilder = document.Root
            .CreateAnimationElement("animate")   // creates <animate> element
            .SetAttribute("attributeName", "fill"); // generic attribute setter

        // 3. Cast to the target‑attribute setter interface.
        //    Now you can call the members that set the *target* attributes.
        IAnimationTargetAttributeSetter targetSetter = (IAnimationTargetAttributeSetter)animBuilder;

        // 4. Set the target attribute(s) for the animation.
        //    (The actual method names are not listed in the supplied docs,
        //     so they are shown as placeholders.)
        // targetSetter.SetTargetAttribute("fill", "red");   // <-- example call
        // targetSetter.SetTargetAttribute("stroke", "blue"); // <-- example call

        // 5. Finish building the animation (e.g., set timing, add to document, etc.).
        //    animBuilder.SetDuration("5s").AddToParent();

        // The document can now be saved or further processed.
        // document.Save("output.svg");
    }
}
