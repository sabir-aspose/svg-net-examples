using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var document = new SVGDocument();

        // 2. Build a filter that will be applied to a graphic.
        var filterBuilder = new SVGFilterElementBuilder()
                                .Id("myFilter");               // set filter id

        // 3. Add a component‑transfer primitive.
        //    The builder returned by AddFeComponentTransfer implements
        //    ITransferFunctionAttributeSetter, so we can call Offset on it.
        var funcBuilder = filterBuilder.AddFeComponentTransfer()
                                         .Type(TransferFunctionType.Linear); // optional

        // 4. Set the offset attribute of the transfer function.
        funcBuilder.Offset(0.4);   // => <feFuncR offset="0.4" …/>

        // 5. Finish the filter and attach it to the document.
        var filter = filterBuilder.Build(document);
        document.RootElement.AppendChild(filter);

        // (Optional) Save the SVG to a file.
        document.Save("output.svg");
    }
}
