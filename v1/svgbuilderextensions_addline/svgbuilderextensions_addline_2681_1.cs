public static TBuilder AddLine<TBuilder>(
    this TBuilder builder,
    OneOf<double, (double, LengthType)> x1,
    OneOf<double, (double, LengthType)> y1,
    OneOf<double, (double, LengthType)> x2,
    OneOf<double, (double, LengthType)> y2,
    OneOf<Color, Paint, string> fill = null,
    OneOf<Color, Paint, string> stroke = null,
    string id = null,
    Action<SVGLineElementBuilder> extend = null)
    where TBuilder : ISVGElementBuilder, IShapeElementBuilder;
