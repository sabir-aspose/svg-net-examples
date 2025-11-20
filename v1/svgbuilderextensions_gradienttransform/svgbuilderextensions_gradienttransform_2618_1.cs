public static TBuilder GradientTransform<TBuilder>(
    this TBuilder builder,
    Func<TransformBuilder, TransformBuilder> configure)
    where TBuilder : ISVGElementBuilder, IGradientStopElementBuilder
