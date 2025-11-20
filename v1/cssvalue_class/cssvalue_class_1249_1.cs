using System;
using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Dom.Css;             // CSS DOM classes

class CssValueDemo
{
    static void Main()
    {
        // 1. Create an empty CSSValueList (concrete implementation of CSSValue)
        CSSValueList cssValue = new CSSValueList();

        // 2. Assign a CSS value as you would write it in a style sheet
        //    Here we set a simple "stroke" definition.
        cssValue.CSSText = "stroke:#ff0000;stroke-width:2";

        // 3. Output the stored text
        Console.WriteLine("CSSText : " + cssValue.CSSText);

        // 4. Inspect the type code – it will be CSS_VALUE_LIST (value 2)
        //    The constant is defined in CSSValue, but we can read the numeric value.
        Console.WriteLine("CSSValueType (numeric) : " + cssValue.CSSValueType);
    }
}
