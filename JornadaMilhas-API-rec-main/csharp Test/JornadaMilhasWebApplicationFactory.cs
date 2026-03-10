// Dentro de CreateHost/ConfigureWebHost: registrar auth fake para testes
builder.ConfigureTestServices(services =>
{
    services.AddAuthentication("Test")
        .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", options => { });
});