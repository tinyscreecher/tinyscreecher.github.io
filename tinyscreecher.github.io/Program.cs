using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using tinyscreecher.github.io;
using tinyscreecher.github.io.Configuration;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services
    .AddOptions<ApplicationOptions>()
    .Bind(builder.Configuration.GetSection(ApplicationOptions.SectionName))
    .Validate(options => !string.IsNullOrWhiteSpace(options.Title), "Application:Title is required.")
    .ValidateOnStart();

builder.Services
    .AddOptions<UrlOptions>()
    .Bind(builder.Configuration.GetSection(UrlOptions.SectionName))
    .Validate(options => !string.IsNullOrWhiteSpace(options.GitHub), "Url:GitHub is required.")
    .ValidateOnStart();

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

await builder.Build().RunAsync();