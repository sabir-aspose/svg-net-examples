using System;
using Aspose.Svg;                 // Namespace that contains Configuration
using Aspose.Svg;                 // (other Aspose.Svg namespaces can be added as needed)

class Program
{
    static void Main()
    {
        // 1️⃣ Create a configuration instance.
        //    The overload with a builder lets us enable diagnostics (optional).
        using (Configuration cfg = Configuration.Create(builder =>
        {
            // Example of enabling diagnostics – the actual diagnostics API
            // is defined by Aspose.SVG; here we just show the builder usage.
            builder.AddDiagnostics(d => d.EnableConsoleLogging());
        }))
        {
            // 2️⃣ (Optional) Adjust sandbox/security settings.
            //    The Security property can be set to an object that defines
            //    restrictions such as blocking scripts.  The concrete type is
            //    not shown in the reference, so we leave it as the default.
            // cfg.Security = new SecuritySettings { BlockScripts = true };

            // 3️⃣ Use the configuration with other Aspose.SVG objects.
            //    For example, loading an SVG document under this configuration:
            // var doc = new SvgDocument();
            // doc.Load("input.svg", cfg);
            // doc.Save("output.svg");

            Console.WriteLine("Configuration created and ready for use.");
        }   // ← cfg.Dispose() is called automatically here.
    }
}
