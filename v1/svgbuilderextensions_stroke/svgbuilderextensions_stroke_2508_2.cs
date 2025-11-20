// Gradient stroke using the Action<PaintBuilder> overload
rectBuilder.Stroke(p => p
    .LinearGradient()
    .AddStop(0.0, Color.Blue)
    .AddStop(1.0, Color.Green));
