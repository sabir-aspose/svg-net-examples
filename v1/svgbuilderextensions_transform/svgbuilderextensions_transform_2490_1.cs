public static TBuilder Transform<TBuilder>(
    this TBuilder builder,
    Func<TransformBuilder, TransformBuilder> configure)
    where TBuilder : ISVGElementBuilder, ITransformAttributeSetter
