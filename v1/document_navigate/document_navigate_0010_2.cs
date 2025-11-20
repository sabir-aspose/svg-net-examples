using (FileStream fs = File.OpenRead("sample.svg"))
{
    doc.Navigate(fs, new Url("file:///"), CancellationToken.None);
}
