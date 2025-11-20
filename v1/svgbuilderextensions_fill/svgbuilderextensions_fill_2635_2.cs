rectBuilder.Fill(p => p.LinearGradient(g =>
{
    g.Start(0, 0).End(200, 0);
    g.Stop(0, Color.Blue);
    g.Stop(1, Color.Green);
}));
