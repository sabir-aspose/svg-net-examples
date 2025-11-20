public static TBuilder TableValues<TBuilder>(this TBuilder builder,
                                            params double[] values)
    where TBuilder : ISVGElementBuilder, ITransferFunctionAttributeSetter
