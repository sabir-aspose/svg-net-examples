using Aspose.Svg;
   using Aspose.Svg.Builder;

   // Create a new SVG document
   var doc = new SVGDocument();

   // Build the root <svg> element
   doc.RootElement()
       .AddDefs(defs => defs
           .AddLinearGradient<SVGLinearGradientElementBuilder>(lg => lg
               .Id("myGrad")
               // <-- AddStop usage goes here
               .AddStop(stop => stop
                   .Offset("0%")
                   .StopColor("yellow"))
               .AddStop(stop => stop
                   .Offset("100%")
                   .StopColor("green"))));

   // Save the SVG
   doc.Save("gradient.svg");
