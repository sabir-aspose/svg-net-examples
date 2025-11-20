using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

// 1. Create a new empty SVG document
SvgDocument doc = new SvgDocument();

// 2. Add a simple rectangle that will be the target of the counter rule
SvgElement rect = doc.CreateElement("rect");
rect.SetAttribute("x", "10");
rect.SetAttribute("y", "10");
rect.SetAttribute("width", "80");
rect.SetAttribute("height", "80");
rect.SetAttribute("fill", "lightsteelblue");
doc.RootElement.AppendChild(rect);

// 3. Create a CSS style rule (the concrete class implements ICSS2Properties)
CssStyleRule style = new CssStyleRule();          // implements ICSS2Properties
style.SelectorText = "rect";                     // apply to the <rect> above
style.CounterIncrement = "section 1";            // ← the property we are demonstrating

// 4. Attach the rule to the document’s style sheet
doc.RootElement.AppendChild(style);

// 5. Save the SVG – the file now contains a `counter-increment: section 1;` rule
doc.Save("counter_increment.svg");
