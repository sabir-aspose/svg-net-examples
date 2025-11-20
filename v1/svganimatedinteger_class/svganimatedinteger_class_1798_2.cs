SvgDocument doc = new SvgDocument("sample.svg");
SvgElement rect = doc.GetElementById("myRect");

// Example: the "stroke-dashoffset" attribute is an integer‑type attribute.
SVGAnimatedInteger dashOffset = rect.GetAttribute<SVGAnimatedInteger>("stroke-dashoffset");

// Now you can read/write BaseVal, read AnimVal, etc.
