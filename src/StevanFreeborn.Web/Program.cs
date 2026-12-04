using JsxCore;
using JsxCore.Hosting;
using JsxCore.Mvc;

using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
  options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
  options.KnownIPNetworks.Clear();
  options.KnownProxies.Clear();
});

builder.AddJsxCore(options =>
{
  options.DefaultRenderMode = RenderMode.Server;
});

var app = builder.Build();

var embeddedFileProvider = new ManifestEmbeddedFileProvider(typeof(Program).Assembly, "wwwroot");

app.UseForwardedHeaders();

app.UseStaticFiles(new StaticFileOptions
{
  FileProvider = embeddedFileProvider,
});

app.UseJsxCore();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/", (HttpRequest request) =>
{
  var baseUrl = $"{request.Scheme}://{request.Host}";
  return Results.Extensions.Jsx("Home/Index", new
  {
    dotNetMajorVersion = Environment.Version.Major,
    baseUrl,
  });
});

app.MapFallback(async context =>
{
  context.Response.OnStarting(() =>
  {
    context.Response.StatusCode = StatusCodes.Status404NotFound;
    return Task.CompletedTask;
  });

  await Results.Extensions.Jsx("Error/NotFound").ExecuteAsync(context).ConfigureAwait(false);
});

await app.RunAsync().ConfigureAwait(false);