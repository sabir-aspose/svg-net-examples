using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;      // for the fluent builder (optional)

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new SVGDocument();

        // 2️⃣ Add a <filter> element that will contain the component‑transfer
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        doc.RootElement.AppendChild(filter);

        // 3️⃣ Add <feComponentTransfer> inside the filter
        var compTransfer = (SVGComponentTransferElement)doc.CreateElement("feComponentTransfer");
        filter.AppendChild(compTransfer);

        // 4️⃣ Create a function element (e.g., for the red channel)
        var funcR = (SVGComponentTransferFunctionElement)doc.CreateElement("feFuncR");

        // ---- set the type to "linear" using the constant ----
        funcR.Type.BaseVal = SVGComponentTransferFunctionElement.SVG_FECOMPONENTTRANSFER_TYPE_LINEAR;

        // ---- define the linear parameters (slope and intercept) ----
        funcR.Amplitude.BaseVal = 1.3f;   // slope
        funcR.Intercept.BaseVal = -0.2f; // intercept

        // 5️⃣ Attach the function to the component‑transfer element
        compTransfer.AppendChild(funcR);

        // 6️⃣ Save the SVG (you will see a filter with a linear transfer function)
        doc.Save("linearComponentTransfer.svg");
    }
}
