using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that already contains a processing‑instruction.
        //    (The file can be any SVG; here we use a simple string for brevity.)
        const string svgContent =
            @"<?xml version=""1.0""?>
              <?xml-stylesheet type=""text/css"" href=""old.css""?>
              <svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=\"100\"/>";

        // Parse the string into an SvgDocument.
        SvgDocument doc = new SvgDocument();
        doc.LoadSvg(svgContent);

        // 2. Find the processing‑instruction node.
        ProcessingInstruction pi = null;
        foreach (Node n in doc.ChildNodes)
        {
            if (n is ProcessingInstruction instr)
            {
                pi = instr;
                break;
            }
        }

        if (pi == null)
        {
            Console.WriteLine("No processing‑instruction found.");
            return;
        }

        // 3. Show the original target and value.
        Console.WriteLine($"Target   : {pi.Target}");
        Console.WriteLine($"NodeValue: {pi.NodeValue}");

        // 4. Change the instruction data (NodeValue).
        pi.NodeValue = "type=\"text/css\" href=\"new.css\"";

        // 5. Verify the change.
        Console.WriteLine("After modification:");
        Console.WriteLine($"NodeValue: {pi.NodeValue}");

        // 6. (Optional) Save the modified SVG.
        doc.Save("modified.svg");
    }
}
