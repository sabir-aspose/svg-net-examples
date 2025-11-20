public static TBuilder Dur<TBuilder>(this TBuilder builder,
                                    TimeSpan duration)
    where TBuilder : ISVGElementBuilder,
                    IAnimationTimingAttributeSetter;
