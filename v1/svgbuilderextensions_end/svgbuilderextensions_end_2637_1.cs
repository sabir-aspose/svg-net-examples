public static TBuilder End<TBuilder>(
        this TBuilder builder,
        Action<TimingValueBuilder> configure)
    where TBuilder : ISVGElementBuilder,
                    IAnimationTimingAttributeSetter
