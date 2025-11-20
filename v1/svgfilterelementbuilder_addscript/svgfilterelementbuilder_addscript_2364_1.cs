using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the root (the exact AddFilter overload
        //    is part of the builder API – any overload that returns a
        //    SVGFilterElementBuilder works the same way).
        var filterBuilder = doc.RootElement
                               .AddFilter(filter => { })   // creates <filter>
                               .AddScript(script =>        // ← adds <script> inside <filter>
                               {
                                   // 3. Configure the <script> element
                                   script.Type("application/ecmascript");
                                   // (other script attributes such as Href can be set here
                                   //  if the corresponding methods are available)
                               });

        // 4. (Optional) Save the SVG to verify the result
        doc.Save("filter-with-script.svg");
    }
}
