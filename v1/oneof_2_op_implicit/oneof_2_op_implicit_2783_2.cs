// These are the implicit operators defined by the API
public static implicit operator OneOf<T1,T2>(T1 value) => new OneOf<T1,T2>(value);
public static implicit operator OneOf<T1,T2>(T2 value) => new OneOf<T1,T2>(value);
