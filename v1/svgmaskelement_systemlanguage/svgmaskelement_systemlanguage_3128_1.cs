using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Svg;   // contains SVGMaskElement

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <mask> element with a systemLanguage attribute.
        //    (e.g. <mask id="myMask" systemLanguage="en fr-CA"> … </mask>)
        var doc = new SvgDocument("sample.svg");

        // 2. Find the first <mask> element.
        //    The DOM API provides GetElementsByTagName – it returns a collection of nodes.
        var maskNode = doc.GetElementsByTagName("mask")[0] as SVGMaskElement;
        if (maskNode == null)
        {
            Console.WriteLine("No <mask> element found.");
            return;
        }

        // 3. Read the SystemLanguage property.
        SVGStringList languageList = maskNode.SystemLanguage;

        // 4. Enumerate the language tags.
        Console.WriteLine("systemLanguage values for mask '{0}':", maskNode.Id);
        foreach (string lang in languageList)
        {
            Console.WriteLine("  - " + lang);
        }
    }
}
