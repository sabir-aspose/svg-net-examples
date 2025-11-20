public static TBuilder Width<TBuilder>(this TBuilder builder,
                                       double value,
                                       LengthType type = LengthType.Px)
    where TBuilder : ISVGElementBuilder, IWidthAttributeSetter
