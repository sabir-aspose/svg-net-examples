public static TBuilder AddDefs<TBuilder>(this TBuilder builder,
                                         Action<SVGDefsElementBuilder> configure)
    where TBuilder : ISVGElementBuilder, IStructuralElementBuilder
