using Aspose.Svg;               // Core SVG types
using Aspose.Svg.Builder;       // Builder extensions

// Create an empty SVG document
var svgDoc = new SVGDocument();

// Build the root <svg> element and add a <switch> that contains a <use>
svgDoc.Root
    .AddSwitch(switchBuilder =>          // <-- adds <switch>
    {
        switchBuilder.AddUse(useBuilder =>   // <-- adds <use> inside the switch
        {
            // Here you would normally configure the <use> element,
            // e.g. useBuilder.SetAttribute("href", "#mySymbol");
            // The configuration lambda is optional; an empty lambda still adds the element.
        });
    });

// Save the resulting SVG file
svgDoc.Save("SwitchWithUse.svg");
