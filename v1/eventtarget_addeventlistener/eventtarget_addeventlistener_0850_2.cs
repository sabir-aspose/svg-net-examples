rect.AddEventListener("click",
    (e) => Console.WriteLine("Clicked via delegate!"),
    useCapture: false);
