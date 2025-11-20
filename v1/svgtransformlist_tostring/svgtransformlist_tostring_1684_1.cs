using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGTransformList, SVGTransform, etc.

class Program
{
    static void Main()
    {
        // Create an empty transform list
        SVGTransformList transformList = new SVGTransformList();

        // (Optional) add a simple translate transform so the output is not empty
        SVGTransform translate = new SVGTransform();
        translate.SetTranslate(30, 60);          // move 30 units right, 60 units down
        transformList.AppendItem(translate);    // add to the list

        // Get the textual representation of the whole list
        string svgTransformText = transformList.ToString();

        // Write it to the console – you will see something like "translate(30,60)"
        Console.WriteLine("Transform list as string: " + svgTransformText);
    }
}
