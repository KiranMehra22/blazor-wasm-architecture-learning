using BlazorArchitectureApp.Client;
using BlazorArchitectureApp.Client.Flows.ProductDetails;
using BlazorArchitectureApp.Client.Flows.ProductDetails.Pages.UpdateProductPage;
using BlazorArchitectureApp.Client.Services.APIs;
using BlazorArchitectureApp.States;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton<ApiClient>();

builder.Services.AddSingleton<EventBus>();

builder.Services.AddTransient<IProductAPI, ProductAPI>();
builder.Services.AddTransient<IProductDeleteAPI, ProductAPI>();
builder.Services.AddTransient<IProductUpdateAPI, ProductAPI>();


await builder.Build().RunAsync();
