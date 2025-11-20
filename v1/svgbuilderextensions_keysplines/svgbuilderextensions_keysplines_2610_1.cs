public static TBuilder KeySplines<TBuilder>(
        this TBuilder builder,
        Action<AnimationSplineBuilder> buildSplines)
    where TBuilder : ISVGElementBuilder, IAnimationValueAttributeSetter
