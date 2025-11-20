public static TBuilder ViewBox<TBuilder>(
    this TBuilder builder,
    double minX,
    double minY,
    double width,
    double height)
where TBuilder : ISVGElementBuilder, IViewBoxAttributeSetter
