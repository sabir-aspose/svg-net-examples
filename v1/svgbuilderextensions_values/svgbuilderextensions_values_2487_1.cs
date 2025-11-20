public static TBuilder Values<TBuilder>(this TBuilder builder,
                                        params string[] values)
    where TBuilder : ISVGElementBuilder, IAnimationValueAttributeSetter
