using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        SvgDocument doc = new SvgDocument();

        // 2. Add a <style> element with a CSS class that uses the font shorthand
        SvgStyleElement style = (SvgStyleElement)doc.CreateElement("style");
        style.InnerText = ".title { font: italic bold 20px \"Arial\"; }";
        doc.RootElement.AppendChild(style);

        // 3. Add a <text> element that uses the class
        SvgTextElement txt = (SvgTextElement)doc.CreateElement("text");
        txt.SetAttribute("x", "10");
        txt.SetAttribute("y", "30");
        txt.SetAttribute("class", "title");
        txt.TextContent = "Hello Aspose.SVG";
        doc.RootElement.AppendChild(txt);

        // 4. Change the font shorthand via ICSS2Properties
        //    (the first rule in the style sheet is the one we just added)
        ICSSStyleRule rule = (ICSSStyleRule)style.Sheet.CssRules.Item(0);
        ICSS2Properties fontDecl = (ICSS2Properties)rule.Style;
        fontDecl.Font = "normal normal 24px \"Times New Roman\"";

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
