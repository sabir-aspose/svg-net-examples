using System;
using Aspose.Svg.Filters;   // contains SVGFEBlendElement

class Program
{
    static void Main()
    {
        // The constant is a ushort – you can read its numeric value
        ushort colorDodgeMode = SVGFEBlendElement.SVG_FEBLEND_MODE_COLOR_DODGE;

        Console.WriteLine("SVGFEBlendElement mode for ‘color_dodge’: {0}", colorDodgeMode);
        // Output (the actual number may differ, but it is the value Aspose.SVG expects)
    }
}
