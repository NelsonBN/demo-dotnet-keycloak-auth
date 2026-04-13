using Demo.Api;
using Demo.Api.Infrastructure;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddSingleton<ProductsRepository>();
builder.Services.SetupSwagger(builder.Configuration);
builder.Services.SetupAuthentication(builder.Configuration);

var app = builder.Build();

app.SetupSwagger(builder.Configuration);
app.SetupAuthentication();

app.MapProductsEndpoints();
app.MapUsersEndpoints();

await app.RunAsync();
