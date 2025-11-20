public static TBuilder MethodName<TBuilder>(this TBuilder builder, <parameter>)
    where TBuilder : ISVGElementBuilder, <SpecificAttributeSetterInterface>
{
    // sets an attribute on the underlying SVG element
    return builder;
}
