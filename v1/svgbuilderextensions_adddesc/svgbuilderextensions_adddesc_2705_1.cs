public static TBuilder AddDesc<TBuilder>(
    this TBuilder builder,
    Action<SVGDescElementBuilder> configure)
    where TBuilder : ISVGElementBuilder, IDescriptiveElementBuilder
