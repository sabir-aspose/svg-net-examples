public static TBuilder AddG<TBuilder>(
        this TBuilder builder,
        Action<SVGGElementBuilder> configure)
    where TBuilder : ISVGElementBuilder, IStructuralElementBuilder
