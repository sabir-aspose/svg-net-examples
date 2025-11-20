using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class CounterStyleDemo
{
    static void Main()
    {
        // 1️⃣ SVG source – a tiny document with an @counter-style rule
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
            <style type='text/css'>
                @counter-style my-counter {
                    system: numeric;
                    suffix: ' %';          /* <-- the suffix we will read */
                    prefix: '(';
                    fallback: decimal;
                }
                li { list-style: my-counter; }
            </style>
            <foreignObject x='0' y='0' width='200' height='100'>
                <ul xmlns='http://www.w3.org/1999/xhtml'>
                    <li>Item A</li>
                    <li>Item B</li>
                </ul>
            </foreignObject>
        </svg>";

        // 2️⃣ Load the SVG document from the string
        using (var document = new SVGDocument())
        {
            document.LoadSvg(svgContent);

            // 3️⃣ Access the CSS view of the document (IDocumentCSS is part of the API)
            var cssDocument = (IDocumentCSS)document;

            // 4️⃣ Iterate over all style sheets attached to the document
            foreach (var styleSheet in cssDocument.StyleSheets)
            {
                // 5️⃣ Each style sheet contains a list of CSS rules (ICSSRuleList)
                foreach (var rule in styleSheet.CssRules)
                {
                    // 6️⃣ Look for a rule that implements ICSSCounterStyleRule
                    if (rule is ICSSCounterStyleRule counterRule)
                    {
                        Console.WriteLine($"Counter‑style name : {counterRule.Name}");
                        Console.WriteLine($"Prefix            : {counterRule.Prefix}");
                        Console.WriteLine($"Suffix            : {counterRule.Suffix}");
                        Console.WriteLine($"Fallback          : {counterRule.Fallback}");
                        Console.WriteLine($"Counter type      : {counterRule.CounterType}");
                    }
                }
            }
        }
    }
}
