using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class CssValueTypeDemo
{
    static void Main()
    {
        // 1. Create a simple CSS primitive value – a length of 20px.
        //    (In real code you would usually obtain this from a style declaration.)
        CSSPrimitiveValue length = new CSSPrimitiveValue();
        length.SetFloatValue(CSSPrimitiveValue.CSS_PX, 20f);   // 20px

        // 2. Wrap it into a CSSValue (the primitive itself already implements CSSValue).
        CSSValue value = length;   // implicit up‑cast

        // 3. Inspect the type code.
        ushort typeCode = value.CSSValueType;

        // 4. React according to the type.
        if (typeCode == CSSValue.CSS_PRIMITIVE_VALUE)
        {
            // Safe to cast back to CSSPrimitiveValue.
            CSSPrimitiveValue primitive = (CSSPrimitiveValue)value;
            Console.WriteLine($"Primitive value: {primitive.CSSText}");
        }
        else if (typeCode == CSSValue.CSS_VALUE_LIST)
        {
            CSSValueList list = (CSSValueList)value;
            Console.WriteLine($"List contains {list.Count} items.");
        }
        else
        {
            Console.WriteLine($"Other CSS value type (code {typeCode}).");
        }
    }
}
