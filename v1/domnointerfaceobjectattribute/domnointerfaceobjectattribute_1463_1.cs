[AttributeUsage(AttributeTargets.All)]
public sealed class DOMNoInterfaceObjectAttribute : Attribute
{
    public DOMNoInterfaceObjectAttribute() { }          // default ctor
    public virtual Type TypeId { get; }                 // inherited from Attribute
}
