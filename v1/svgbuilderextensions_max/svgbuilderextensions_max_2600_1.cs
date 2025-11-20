// overloads
public static TBuilder Max<TBuilder>(this TBuilder builder, TimeSpan duration)
    where TBuilder : ISVGElementBuilder, IAnimationTimingAttributeSetter;

public static TBuilder Max<TBuilder>(this TBuilder builder, Media media)
    where TBuilder : ISVGElementBuilder, IAnimationTimingAttributeSetter;
