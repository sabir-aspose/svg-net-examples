public static TBuilder TextLength<TBuilder>(this TBuilder builder,
                                            double value,
                                            LengthType type = LengthType.Px)
    where TBuilder : ISVGElementBuilder, ITextContentPositioningAttributeSetter
