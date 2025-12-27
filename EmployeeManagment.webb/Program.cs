using AutoMapper;
using EmployeeManagment.Webb.Services;
using EmployeeManagment.webb;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient for Employee Service
builder.Services.AddHttpClient<IEmployeeService, EmployeeService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5171/");
});

// Configure HttpClient for Department Service
builder.Services.AddHttpClient<IDepartmentService, DepartmentService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5171/");
});

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

await builder.Build().RunAsync();

