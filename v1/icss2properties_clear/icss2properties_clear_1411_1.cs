using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

// 1. Create a new SVG document
SvgDocument doc = new SvgDocument();

// 2. Add a rectangle that will be cleared
SvgRect rect = new SvgRect(doc);
rect.SetAttribute("x", "20");
rect.SetAttribute("y", "20");
rect.SetAttribute("width", "120");
rect.SetAttribute("height", "60");
rect.SetAttribute("fill", "lightblue");

// 3. Access the CSS2 properties of the rectangle via its Style object
ICSS2Properties css = rect.Style;

// 4. Set the CSS 'clear' property – the rectangle will start below any floats
css.Clear = "both";

// 5. Append the rectangle to the root <svg> element and save the file
doc.RootElement.AppendChild(rect);
doc.Save("ClearExample.svg");
