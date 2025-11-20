[AttributeUsage(AttributeTargets.All)]
public sealed class DOMNullableAttribute : Attribute
{
    public DOMNullableAttribute();               // default ctor
    public virtual object TypeId { get; }        // inherited from Attribute
}
