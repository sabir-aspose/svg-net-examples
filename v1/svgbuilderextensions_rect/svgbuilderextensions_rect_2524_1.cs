public static TBuilder Rect<TBuilder>(
    this TBuilder builder,
    double x,
    double y,
    double width,
    double height,
    LengthType type = LengthType.Px)
    where TBuilder : ISVGElementBuilder, IRectAttributeSetter
