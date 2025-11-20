using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Dom;

// 1. Load an SVG document
using (SvgDocument doc = new SvgDocument("input.svg"))
{
    // 2. Find an element to transform (first rectangle in this case)
    SvgElement rect = doc.GetElementsByTagName("rect")[0] as SvgElement;
    if (rect == null) throw new InvalidOperationException("No <rect> found.");

    // 3. Obtain (or create) its transformation matrix
    //    The Transform property returns an IMatrix instance.
    IMatrix matrix = rect.Transform ?? new Matrix();   // Matrix implements IMatrix

    // 4. Apply vertical shear by setting M21
    matrix.M21 = 0.5f;   // 0 = no shear, 0.5 = moderate shear

    // 5. Assign the modified matrix back to the element
    rect.Transform = matrix;

    // 6. Save the result
    doc.Save("output.svg");
    Console.WriteLine("Saved SVG with M21 = 0.5 (vertical shear).");
}
