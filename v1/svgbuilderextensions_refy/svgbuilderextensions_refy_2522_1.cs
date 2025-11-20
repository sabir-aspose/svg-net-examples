public static TBuilder RefY<TBuilder>(this TBuilder builder,
                                      double value,
                                      LengthType type = LengthType.Px)
    where TBuilder : ISVGElementBuilder, IRefCoordinatesAttributeSetter
