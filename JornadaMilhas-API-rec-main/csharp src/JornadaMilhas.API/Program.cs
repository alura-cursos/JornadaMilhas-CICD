// ... código de bootstrap ...

var app = builder.Build();

if (!app.Environment.IsEnvironment("Test"))
{
    app.UseHttpsRedirection();
}

// restante do pipeline