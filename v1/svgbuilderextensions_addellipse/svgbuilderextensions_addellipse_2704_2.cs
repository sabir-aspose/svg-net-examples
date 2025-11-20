AddEllipse(
       this TBuilder,
       OneOf<double, (double, LengthType)> cx,
       OneOf<double, (double, LengthType)> cy,
       OneOf<double, (double, LengthType)> rx,
       OneOf<double, (double, LengthType)> ry,
       OneOf<Color, Paint, string> fill,
       OneOf<Color, Paint, string> stroke,
       string strokeWidth,
       Action<SVGEllipseElementBuilder> configure)
