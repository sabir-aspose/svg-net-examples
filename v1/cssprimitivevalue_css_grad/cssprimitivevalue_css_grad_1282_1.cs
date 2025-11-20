using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an element with a rotation expressed in grads.
        //    <rect id="r1" transform="rotate(200grad)" width="100" height="50" fill="orange"/>
        using (SvgDocument doc = new SvgDocument("example.svg"))
        {
            // 2. Find the element we are interested in.
            SvgElement rect = doc.GetElementById("r1");

            // 3. Get the computed style declaration for the element.
            CSSStyleDeclaration style = rect.GetComputedStyle();

            // 4. Obtain the CSS value for the “transform” property.
            CSSValue transformValue = style.GetPropertyCSSValue("transform");

            // 5. The transform property is a list; we need the first item (rotate(...)).
            //    For simplicity we assume the first item is a primitive value.
            CSSPrimitiveValue primitive = (CSSPrimitiveValue)transformValue;

            // 6. Verify that the primitive type is a grad angle.
            if (primitive.PrimitiveType == CSSPrimitiveValue.CSS_GRAD)
            {
                // 7. Read the numeric angle in grads.
                float angleInGrad = primitive.GetFloatValue(CSSPrimitiveValue.CSS_GRAD);
                Console.WriteLine($"Rotation angle = {angleInGrad} grad");
            }
            else
            {
                Console.WriteLine("The transform is not expressed in grads.");
            }
        }
    }
}
