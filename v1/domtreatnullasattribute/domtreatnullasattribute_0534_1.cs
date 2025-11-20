public sealed class DOMTreatNullAsAttribute : Attribute
{
    public DOMTreatNullAsAttribute(Type type, object value);
    public Type Type { get; set; }
    public object Value { get; set; }
}
