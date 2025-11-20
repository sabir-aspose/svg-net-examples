CSSStyleDeclaration style = svgDocument.RootElement.GetAttribute("style") as CSSStyleDeclaration;
CSSValue fillValue = style.GetPropertyCSSValue("fill");
