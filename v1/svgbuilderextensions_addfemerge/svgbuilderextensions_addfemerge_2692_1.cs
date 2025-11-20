public static TBuilder AddFeMerge<TBuilder>(
    this TBuilder builder,
    Action<SVGFEMergeElementBuilder> configure)
    where TBuilder : ISVGElementBuilder, IFilterPrimitiveElementBuilder
