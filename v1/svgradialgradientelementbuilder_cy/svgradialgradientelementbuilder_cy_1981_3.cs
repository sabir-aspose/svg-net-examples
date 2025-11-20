var gradient = new SVGRadialGradientElementBuilder()
                   .Cx(50, LengthType.Px)
                   .Cy(30, LengthType.Px)   // <-- explicit call to Cy()
                   .R(40, LengthType.Px);
doc.Root.AppendChild(gradient.Build());
