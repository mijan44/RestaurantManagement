using Application.Interfaces;
using Application.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Presentation;
using Presentation.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IDepartmentService, DeptService>();
builder.Services.AddScoped<IWaiterService, ClientWaiterService>();
builder.Services.AddScoped<ITableService, ClientTableService>();
builder.Services.AddScoped<IItemCategoryService, ClientItemCategoryService>();
builder.Services.AddScoped<IItemService, ClientItemService>();






builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7287/") });

await builder.Build().RunAsync();
