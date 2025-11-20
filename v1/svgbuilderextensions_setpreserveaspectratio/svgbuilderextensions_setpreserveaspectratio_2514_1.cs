public static TBuilder SetPreserveAspectRatio<TBuilder>(
    this TBuilder builder,
    AspectRatioAlign   align,
    AspectRatioScaling meetOrSlice = AspectRatioScaling.Meet)
    where TBuilder : ISVGElementBuilder, IPreserveAspectRatioAttributeSetter
