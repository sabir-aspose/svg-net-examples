public static TBuilder FontSize<TBuilder>(
    this TBuilder builder,
    double value,
    LengthType type = LengthType.Px)
    where TBuilder : IAttributeSetter, IPresentationAttributeSetter
