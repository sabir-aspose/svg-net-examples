public static TBuilder AddBuilder<TBuilder,TElementBuilder>(
    this TBuilder builder,
    TElementBuilder elementBuilder)
    where TBuilder      : ISVGElementBuilder
    where TElementBuilder : ISVGElementBuilder
