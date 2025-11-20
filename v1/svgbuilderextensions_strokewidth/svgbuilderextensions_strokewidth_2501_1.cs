public static TBuilder StrokeWidth<TBuilder>(
    this TBuilder builder,
    double value,
    LengthType type = LengthType.Px)
    where TBuilder : IAttributeSetter, IPresentationAttributeSetter;
