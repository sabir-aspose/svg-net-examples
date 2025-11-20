public static TBuilder AddTitle<TBuilder>(
    this TBuilder builder,
    Action<SVGTitleElementBuilder> configure)
    where TBuilder : ISVGElementBuilder, IDescriptiveElementBuilder
