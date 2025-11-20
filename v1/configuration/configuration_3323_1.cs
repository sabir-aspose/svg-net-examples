using System;
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Services;       // for the Sandbox enum (if needed)

class Program
{
    static void Main()
    {
        // 1️⃣ Create a configuration object.
        //    You can use the parameter‑less Create() or the overload that receives a builder.
        using (Configuration cfg = Configuration.Create())
        {
            // 2️⃣ Apply sandbox restrictions – for example, block scripts and forms.
            cfg.Security = Sandbox.NoScripts | Sandbox.NoForms;

            // 3️⃣ The configuration can now be supplied to other Aspose.SVG objects,
            //    such as SvgDocument, SvgRenderer, etc. (shown here as a placeholder).
            // Example (actual API may vary):
            // var doc = new SvgDocument("sample.svg", cfg);
            // doc.Render(...);
        }   // cfg.Dispose() is called automatically here.
    }
}
