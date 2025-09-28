using Scalar.AspNetCore;
using TheSampleApi.Endpoints;
using TheSampleApi.Startup;

var builder = WebApplication.CreateBuilder(args);

builder.AddDependencies();

var app = builder.Build();

app.UserOpenApi();

app.UseHttpsRedirection();

app.AddRootEndpoints();

app.Run();
