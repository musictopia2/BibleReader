using BibleContentLibrary;
using BibleDatabaseLibrary.ViewModels;
using BibleReader;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.RegisterBlazorBeginningClasses();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<MainBibleViewModel>();
builder.Services.RegisterNLTServices();

await builder.Build().RunAsync();
