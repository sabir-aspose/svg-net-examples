public static TBuilder AddUse<TBuilder>(
    this TBuilder builder,
    Action<SVGUseElementBuilder> configure)
    where TBuilder : ISVGElementBuilder, IStructuralElementBuilder
