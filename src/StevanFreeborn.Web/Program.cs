using System.Text.Json.Serialization;

using JsxCore;
using JsxCore.Hosting;
using JsxCore.Mvc;

using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.FileProviders;
using Microsoft.Net.Http.Headers;

using StevanFreeborn.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
  options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default)
);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
  options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
  options.KnownIPNetworks.Clear();
  options.KnownProxies.Clear();
});

builder.AddJsxCore(options =>
{
  options.DefaultRenderMode = RenderMode.Server;
  options.JsonSerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

var app = builder.Build();

var embeddedFileProvider = new ManifestEmbeddedFileProvider(typeof(Program).Assembly, "wwwroot");
var assetVersion = StaticAssetManifest.Create(typeof(Program).Assembly).Version;

app.UseForwardedHeaders();

// Anything that is not explicitly versioned (HTML, JSON, unversioned assets) must revalidate.
app.Use(async (context, next) =>
{
  context.Response.OnStarting(() =>
  {
    if (!context.Response.Headers.ContainsKey(HeaderNames.CacheControl))
    {
      context.Response.Headers[HeaderNames.CacheControl] = "no-cache";
    }

    return Task.CompletedTask;
  });

  await next(context).ConfigureAwait(false);
});

app.UseStaticFiles(new StaticFileOptions
{
  FileProvider = embeddedFileProvider,
  OnPrepareResponse = context =>
  {
    context.Context.Response.Headers[HeaderNames.CacheControl] =
      context.Context.Request.Query.ContainsKey("v")
        ? "public, max-age=31536000, immutable"
        : "no-cache";
  },
});

app.UseJsxCore();

app.MapGet("/health", () => Results.Ok(new HealthResponse("healthy")));

app.MapGet("/", (HttpRequest request) =>
{
  var baseUrl = $"{request.Scheme}://{request.Host}";
  return Results.Extensions.Jsx("Home/Index", new HomeViewModel(Environment.Version.Major, baseUrl, assetVersion));
});

app.MapFallback(async context =>
{
  context.Response.OnStarting(() =>
  {
    context.Response.StatusCode = StatusCodes.Status404NotFound;
    return Task.CompletedTask;
  });

  await Results.Extensions.Jsx("Error/NotFound", new NotFoundViewModel(assetVersion)).ExecuteAsync(context).ConfigureAwait(false);
});

await app.RunAsync().ConfigureAwait(false);

#pragma warning disable CA1515
public sealed partial class Program;
#pragma warning restore CA1515

internal sealed record HealthResponse(string Status);

internal sealed record HomeViewModel(int DotNetMajorVersion, string BaseUrl, string AssetVersion);

internal sealed record NotFoundViewModel(string AssetVersion);

[JsonSerializable(typeof(HealthResponse))]
[JsonSerializable(typeof(HomeViewModel))]
[JsonSerializable(typeof(NotFoundViewModel))]
internal sealed partial class AppJsonSerializerContext : JsonSerializerContext;