// Entry point. AddOrchardCms registers the CMS services, UseOrchardCore plugs the tenant
// pipeline (modules, themes, admin) into the ASP.NET Core request pipeline.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOrchardCms();

var app = builder.Build();

app.UseStaticFiles();
app.UseOrchardCore();

app.Run();
