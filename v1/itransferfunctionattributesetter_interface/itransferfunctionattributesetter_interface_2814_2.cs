using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builder‑related interfaces live here
using Aspose.Svg.Dom;               // SVG document model

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Obtain a builder for a filter primitive that supports transfer functions.
        //    In Aspose.SVG the concrete builder type implements ITransferFunctionAttributeSetter.
        //    Here we use the generic ElementBuilder as a placeholder – the real type would be
        //    something like FeFuncRBuilder, FeFuncGBuilder, etc.
        ITransferFunctionAttributeSetter transferSetter = 
            doc.CreateElementBuilder("feFuncR")   // creates a builder for <feFuncR>
               .As<ITransferFunctionAttributeSetter>(); // cast to the interface

        // 3. (If the interface had methods, you would call them here, e.g.)
        //    transferSetter.SetType("linear");
        //    transferSetter.SetSlope(0.5f);

        // 4. Add the built element to the document (the builder returns an SvgElement)
        SvgElement funcR = ((IElementBuilder)transferSetter).Build();
        doc.RootElement.AppendChild(funcR);

        // 5. Save the SVG (optional – just to prove the document is valid)
        doc.Save("transfer-function-example.svg");
        Console.WriteLine("SVG file created.");
    }
}
