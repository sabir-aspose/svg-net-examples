public static TBuilder AddSet<TBuilder>(
    this TBuilder builder,
    Action<SVGSetElementBuilder> configure)
    where TBuilder : ISVGElementBuilder, IBaseAnimationElementBuilder
