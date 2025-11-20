public static TBuilder From<TBuilder>(
    this TBuilder builder,
    double value,
    LengthType type = LengthType.Px)
    where TBuilder : ISVGElementBuilder, IAnimationValueAttributeSetter
