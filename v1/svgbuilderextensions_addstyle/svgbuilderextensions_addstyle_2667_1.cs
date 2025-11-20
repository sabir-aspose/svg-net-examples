public static TBuilder AddStyle<TBuilder>(
    this TBuilder builder,
    Action<SVGStyleElementBuilder> configure)
where TBuilder : ISVGElementBuilder, IShapeContentElementBuilder;
