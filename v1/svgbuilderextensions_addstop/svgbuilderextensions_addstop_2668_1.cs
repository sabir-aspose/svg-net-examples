// General shape (illustrative only – not specific to AddStop)
   var svg = new SVGDocument()
       .RootElement()
       .AddDefs(defs => defs
           .AddLinearGradient<SVGLinearGradientElementBuilder>(lg => lg
               .Id("grad1")
               .AddStop(stop => stop
                   .Offset("0%")
                   .StopColor("red"))
               .AddStop(stop => stop
                   .Offset("100%")
                   .StopColor("blue"))));
